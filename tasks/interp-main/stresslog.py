# -*- coding: utf-8 -*-
"""Reads the runtime's memory-mapped stress log and prints the messages of the background optimizer that failed.

Works with an unchanged build, Checked or Release. Set these before the run ({pid} is replaced by the runtime):
  DOTNET_StressLog=1  DOTNET_LogFacility=400000  DOTNET_LogLevel=3
  DOTNET_StressLogSize=100000  DOTNET_TotalStressLogSize=8000000  DOTNET_StressLogFilename=<folder>/sl-{pid}.log
usage: stresslog.py [-a] FILE...    -a prints all messages, not only the failed optimizations
hr=0x80004003 is an access violation that the runtime caught, others are ordinary exceptions."""
import re, struct, sys
CHUNK = 32 * 1024
MODULE_AREA = 64 * 1024 * 1024


def messages(path):
    data = open(path, 'rb').read()
    size, magic, version = struct.unpack_from('<QII', data, 0)
    if magic != 0x5354524C and data[8:12] not in (b'LRTS', b'STRL'):
        raise SystemExit('%s: not a stress log' % path)
    base, cur, limit, logs = struct.unpack_from('<4Q', data, 16)
    image = size - MODULE_AREA
    image -= image % 8 and 0
    thread = logs
    seen = set()
    while thread and thread not in seen:
        seen.add(thread)
        t = thread - base
        words = struct.unpack_from('<12Q', data, t)
        nxt, tid = words[0], words[1]
        # The chunk list head is the first pointer in the log area behind which a valid chunk starts
        for w in words[2:]:
            c = w - base
            if size <= c < len(data) - CHUNK - 24:
                sig = struct.unpack_from('<II', data, c + 16 + CHUNK)
                if sig == (0xCFCFCFCF, 0xCFCFCFCF):
                    break
        else:
            thread = nxt
            continue
        head = w
        chunks = set()
        while w not in chunks:
            chunks.add(w)
            c = w - base
            pos, end = c + 16, c + 16 + CHUNK
            while pos < end and data[pos:pos + 8] == b'\0' * 8:
                pos += 8
            while pos + 16 <= end:
                a, b = struct.unpack_from('<2Q', data, pos)
                n = (a >> 32) & 63
                offset = (a >> 38) | ((b & 0x1FFF) << 26)
                args = struct.unpack_from('<%dQ' % n, data, pos + 16) if pos + 16 + 8 * n <= end else ()
                p = image + offset
                yield tid, b >> 13, data[p:data.find(b'\0', p)].decode('latin1'), args
                pos += 16 + 8 * n
            w = struct.unpack_from('<Q', data, c + 8)[0]
        thread = nxt


def main():
    everything = '-a' in sys.argv
    total = {}
    for path in [a for a in sys.argv[1:] if a != '-a']:
        count = 0
        for tid, time, text, args in messages(path):
            count += 1
            if 'InterpreterTieringManager: optimizing' in text:
                key = 'hr=0x%08x' % (args[1] & 0xFFFFFFFF)
                total[key] = total.get(key, 0) + 1
                print('%s: thread %d, method 0x%x, %s' % (path, tid, args[0], key))
            elif everything:
                print('%d %d %s %s' % (tid, time, text.strip()[:150], ' '.join('%x' % a for a in args)))
        if everything:
            print('%s: %d messages' % (path, count))
    print('failed optimizations: %s' % (total or 'none'))


main()
