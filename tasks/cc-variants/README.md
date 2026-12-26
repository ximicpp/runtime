Purpose: releasing the code versioning lock for waiting threads while call counters are installed shortens a slow frame, but a fully loaded ASP.NET service on Windows with 4 CPUs made 7.3% fewer requests in its first 2 s (run 51940756890). Guess: the background thread gives up its CPU with Sleep(0) and gets it back late. This run tests the guess and two other forms.

One experimental build (exp.diff on 8259517f7e7), chosen by DOTNET_TC_LockMode:
- main (0): keeps the lock
- current (1): releases it when a thread waits, then Sleep(0)
- budget (2): the same, but keeps the lock after 10 ms without it in total
- spin (3): releases it and spins for up to 50 us until the waiting thread has it, no Sleep(0), same limit of 10 ms

The build prints one LOCKSTAT line per installation. Neither the build nor the script has been run yet.

Run on Windows x64 first, then Linux x64: `python verify.py --repo <repo> --phase after --out <dir>` after a normal Release build, like cc-service. About 45 minutes of measuring: 30 rounds of the service with 64 connections and 20 rounds of the frame test, 4 modes each.

Criteria, fixed before the run (each mode against main):
- The run is valid if "current" shows the harm again on Windows (requests in the first 2 s fewer in at least 21 of 30 rounds). Otherwise it says nothing about the harm.
- Guess confirmed: "us without the lock" of "current" is several times that of "spin", with single gaps of 10 ms or more.
- A mode is a candidate if its requests in the first 2 s and first 5 s are both less than 2% below main in the median, and its slowest frame without a compilation is at least 15% faster than main in the median and faster in at least 15 of 20 rounds.
- If both are candidates, the one with the faster slowest frame wins; within 5% of each other, "budget" wins, because it is simpler.
- If none is a candidate, the change is dropped in this form.
A candidate is measured once more as a clean version before it goes into a PR.

Addition, 2026-12-26, written before any result of this run was seen (the Linux result of cc-batch was known: main's slowest frame is only 3.4 ms there):
- The frame part is valid on a system only if main's slowest frame is at least 1.5 times its fifth slowest frame (median). This is the rule that cc-batch already had. If it is not valid, the frame criterion is not used on that system: it says neither success nor failure.
- In that case the run only decides about harm, and the frame gain of the modes without harm is measured on the Mac, with the same limits (15% in the median, 15 of 20 rounds).
