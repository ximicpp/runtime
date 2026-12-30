"""Evidence at the first failure of a test: its output, the native stacks of all threads of its whole process tree (twice), and a dump.
hang() has to be called before the processes are ended, crash() after a run that failed. Both print what they find and return a short line"""
import glob, json, os, pathlib, platform, re, shutil, subprocess, sys, threading, time

WINDOWS, MAC = os.name == "nt", sys.platform == "darwin"
SECRET = re.compile(r"TOKEN|SECRET|PASSWORD|CREDENTIAL|^(GITHUB|RUNNER|ACTIONS|ACT)_", re.I)


def without_secrets(environment):
    """A dump contains the variables of the process, and the results are public"""
    return {k: v for k, v in environment.items() if not SECRET.search(k)}


def call(*command, limit=300):
    try:
        done = subprocess.run([str(c) for c in command], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=limit)
        return done.stdout
    except (OSError, subprocess.TimeoutExpired) as error:
        return f"NO ANSWER: {error!r}"[:400]


class Evidence:
    def __init__(self, out, symbols=(), program="corerun", dumps=4, reports=60, pause=10):
        """reports: at most so many stacks. A test that fails in several modes gets the stacks of its first failure, and the output of each"""
        self.out = pathlib.Path(out).resolve() / "evidence"
        self.out.mkdir(parents=True, exist_ok=True)
        self.crashes = pathlib.Path(r"C:\crashes") if WINDOWS else pathlib.Path.home() / "Library/Logs/DiagnosticReports" if MAC else pathlib.Path("/tmp/crashes")
        self.crashes.mkdir(parents=True, exist_ok=True)
        self.symbols, self.program, self.pause = [pathlib.Path(s) for s in symbols], program, pause
        self.dumps, self.reports, self.number, self.lock, self.claimed, self.ready, self.seen, self.shown = dumps, reports, 0, threading.Lock(), set(), False, set(), 0
        machine = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
        self.cdb = next(iter(glob.glob(rf"C:\Program Files*\Windows Kits\10\Debuggers\{machine}\cdb.exe")), None) if WINDOWS else None
        self.path = ";".join([*map(str, self.symbols), r"srv*C:\symbols*https://msdl.microsoft.com/download/symbols"])
        if WINDOWS:
            import ctypes, winreg
            # The programs inherit the error mode. Without this no report and no dump is written
            ctypes.windll.kernel32.SetErrorMode(0)
            with winreg.CreateKeyEx(winreg.HKEY_LOCAL_MACHINE, r"SOFTWARE\Microsoft\Windows\Windows Error Reporting", 0, winreg.KEY_ALL_ACCESS | winreg.KEY_WOW64_64KEY) as key:
                winreg.SetValueEx(key, "DontShowUI", 0, winreg.REG_DWORD, 1)
                winreg.SetValueEx(key, "Disabled", 0, winreg.REG_DWORD, 0)
                with winreg.CreateKeyEx(key, rf"LocalDumps\{program}.exe", 0, winreg.KEY_ALL_ACCESS | winreg.KEY_WOW64_64KEY) as local:
                    winreg.SetValueEx(local, "DumpFolder", 0, winreg.REG_EXPAND_SZ, str(self.crashes))
                    winreg.SetValueEx(local, "DumpType", 0, winreg.REG_DWORD, 2)
                    winreg.SetValueEx(local, "DumpCount", 0, winreg.REG_DWORD, 12)
        elif not MAC:
            import resource
            os.chmod(self.crashes, 0o777)
            print(call("sudo", "sysctl", "-w", f"kernel.core_pattern={self.crashes}/core.%p.%t"), end="")
            resource.setrlimit(resource.RLIMIT_CORE, (resource.RLIM_INFINITY, resource.RLIM_INFINITY))
            threading.Thread(target=self.tidy, daemon=True).start()
        print("EVIDENCE:", self.out, "debugger:", self.cdb or ("sample and lldb" if MAC else "gdb"), flush=True)

    def tidy(self):
        """Some tests crash on purpose, their cores would fill the disk"""
        while True:
            time.sleep(60)
            old = [f for f in self.crashes.glob("core.*") if f not in self.claimed and time.time() - f.stat().st_mtime > 900]
            for f in old:
                call("sudo", "rm", "-f", f)

    def prepare(self):
        """Only when something failed: the debugger, and the symbols beside the libraries"""
        with self.lock:
            if self.ready:
                return
            self.ready = True
            if not WINDOWS and not MAC:
                if not shutil.which("gdb"):
                    call("sudo", "apt-get", "update", "-q")
                    call("sudo", "apt-get", "install", "-yq", "gdb")
                root = next((s for s in self.symbols if (s / "corerun").exists()), None)
                for folder in self.symbols:
                    for f in folder.glob("*.dbg"):
                        if root and not (root / f.name).exists():
                            shutil.copy2(f, root / f.name)

    def start(self, label):
        with self.lock:
            self.number += 1
            number = self.number
        self.prepare()
        return number, f"{number:03}-" + re.sub(r"[^\w.-]+", "-", label)[-90:]

    def enough(self, key):
        """The first crash of a test is the interesting one"""
        with self.lock:
            known = key is not None and key in self.seen
            self.seen.add(key)
            self.shown += not known
            return known or self.shown > self.reports

    def may_dump(self):
        with self.lock:
            self.dumps -= 1
            return self.dumps >= 0

    def tree(self, pid):
        """[(process, name)] with all children"""
        if WINDOWS:
            text = call("powershell", "-NoProfile", "-Command", "ConvertTo-Json -Compress @(Get-CimInstance Win32_Process | Select-Object ProcessId,ParentProcessId,Name)", limit=120)
            try:
                all_ = [(p["ProcessId"], p["ParentProcessId"], p["Name"]) for p in json.loads(text)]
            except (ValueError, TypeError):
                return [(pid, "unknown")]
        else:
            all_ = [(int(w[0]), int(w[1]), w[2]) for w in (l.split(None, 2) for l in call("ps", "-A", "-o", "pid=,ppid=,comm=").splitlines()) if len(w) == 3 and w[0].isdigit()]
        found = [pid]
        for x in found:
            found += [p for p, parent, _ in all_ if parent == x and p not in found]
        return [(p, name) for p, _, name in all_ if p in found]

    def look(self, pid, dump):
        """The stacks of one living process, it goes on afterwards"""
        if WINDOWS:
            return call(self.cdb, "-pv", "-p", pid, "-y", self.path, "-lines", "-c", f"!runaway 7; .time; ~*kn 80; {f'.dump /ma /o {dump}.dmp; ' if dump else ''}q", limit=600)
        if MAC:
            text = call("sudo", "sample", pid, "2", "-mayDie", limit=120)
            if dump:
                text += call("sudo", "lldb", "--batch", "-p", pid, "-o", f"process save-core --style=modified-memory {dump}.core", "-o", "detach", limit=300)[-600:]
            return text
        text = call("sudo", "gdb", "-batch", "-p", pid, "-ex", "set pagination off", "-ex", "info threads", "-ex", "thread apply all bt 80", limit=300)
        if dump:
            text += call("sudo", "timeout", "240", "gcore", "-o", f"{dump}.core", pid)[-300:]
        return text

    def pack(self, stem):
        """The dumps are large and mostly empty"""
        for f in self.out.glob(f"{stem}*.core*"):
            if f.suffix != ".gz":
                call("sudo", "chmod", "a+rw", f)
                call("gzip", "-1", f, limit=600)

    @staticmethod
    def short(text):
        return [l[:240] for l in text.splitlines() if l.strip() and not re.search(r"ModLoad|NatVis|Extension|Repositor|Deferred|^\[New LWP|warning: ", l)]

    def hang(self, pid, label, log=None, key=None):
        """Before the end of a run that takes too long"""
        if self.enough(key and ("hang", key)):
            return self.write(self.start(label)[1], [], log, quiet=True)
        number, stem = self.start(label)
        processes = self.tree(pid)
        # The shell of a script only waits for the test
        tested = [(p, n) for p, n in processes if not re.fullmatch(r"(cmd|conhost|bash|sh|timeout|sudo)(\.exe)?", n.rsplit("/", 1)[-1], re.I)] or processes
        lines = [f"=== HANG {number} {label}", f"processes: {processes}"]
        for turn in (1, 2):
            for p, name in tested[:6]:
                lines += [f"--- look {turn}, process {p} {name}", *self.short(self.look(p, self.out / f"{stem}-{p}" if turn == 1 and self.may_dump() else None))]
            if turn == 1:
                time.sleep(self.pause)
        self.pack(stem)
        return self.write(stem, lines, log)

    def remove(self, file):
        """Windows can still be writing the dump of another run. A file that stays in use is no reason to end the whole job"""
        if not WINDOWS:
            return call("sudo", "rm", "-f", file)
        for _ in range(20):
            try:
                return file.unlink(missing_ok=True)
            except PermissionError:
                time.sleep(1)
        print(f"{file.name} is still in use and stays", flush=True)

    def crash(self, label, started, log=None, wait=0, key=None):
        """After a failed run. Finds the dumps that were written since it started; other runs can have crashed too, so the command line is shown"""
        pattern = f"{self.program}*.dmp" if WINDOWS else f"{self.program}*.ips" if MAC else "core.*"
        until = time.time() + wait
        while True:
            with self.lock:
                new = [f for f in sorted(self.crashes.glob(pattern)) if f not in self.claimed and f.stat().st_mtime >= started - 1]
                self.claimed.update(new)
            if new or time.time() > until:
                break
            time.sleep(1)
        if not new:
            return self.write(self.start(label)[1], [f"=== NO CRASH REPORT {label}"], log, quiet=True) if log else ""
        if self.enough(key and ("crash", key)):
            if not MAC:
                for f in new:
                    self.remove(f)
            return self.write(self.start(label)[1], [], log, quiet=True)
        number, stem = self.start(label)
        lines = [f"=== CRASH {number} {label}, {len(new)} reports"]
        for i, f in enumerate(new[:3]):
            if WINDOWS:
                text = call(self.cdb, "-z", f, "-y", self.path, "-lines", "-c", ".lastevent; .exr -1; .ecxr; r; kn 80; !peb; .echo === ALL THREADS; ~*kn 60; q", limit=600)
                # Without the variables of the process
                shown = [l for l in self.short(text) if not re.match(r"\s+[A-Za-z_()0-9.]+=\S", l) or "Command" in l]
            elif MAC:
                shown = self.report(f)
            else:
                call("sudo", "chmod", "a+rw", f)
                program = next((s / self.program for s in self.symbols if (s / self.program).exists()), shutil.which(self.program) or self.program)
                shown = self.short(call("sudo", "gdb", "-batch", "-ex", "set pagination off", "-ex", "bt 80", "-ex", "info registers", "-ex", "x/16i $pc-32", "-ex", "thread apply all bt 60", program, f, limit=600))
            lines += [f"--- report {i + 1}: {f.name}", *shown]
            if MAC or self.may_dump():
                try:
                    shutil.copy2(f, self.out / f"{stem}-{i}{'.ips' if MAC else '.dmp' if WINDOWS else '.core'}")
                except OSError as e:  # the dump of another test that ran beside this one can be gone already
                    print("not copied:", f, e, flush=True)
        self.pack(stem)
        if not MAC:
            for f in new:
                self.remove(f)
        return self.write(stem, lines, log)

    @staticmethod
    def report(file):
        """A crash report of macOS: the stacks of all threads"""
        try:
            data = json.loads(file.read_text().split("\n", 1)[1])
            images = [i.get("name", "?") for i in data["usedImages"]]
            lines = [f"exception {data.get('exception')} {data.get('termination')} process {data.get('pid')}"]
            for i, thread in enumerate(data["threads"]):
                lines.append(f"thread {i}{' CRASHED' if thread.get('triggered') else ''} {thread.get('name', '')}")
                lines += [f"    {images[f['imageIndex']]} {f.get('symbol', hex(f['imageOffset']))} + {f.get('symbolLocation', 0)}" for f in thread["frames"][:60]]
            return lines
        except (ValueError, KeyError, IndexError) as error:
            return [f"unreadable: {error!r}"]

    def write(self, stem, lines, log, quiet=False):
        """The output of the first failure stays, a later run writes another file"""
        if log and pathlib.Path(log).exists():
            shutil.copy2(log, self.out / f"{stem}.output.txt")
        if not quiet:
            (self.out / f"{stem}.stacks.txt").write_text("\n".join(lines), encoding="utf-8")
            print(*lines[:1200], "=== END OF THE EVIDENCE", sep="\n", flush=True)
        return f"evidence: {stem}"
