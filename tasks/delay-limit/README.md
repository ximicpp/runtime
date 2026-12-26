Purpose: some start values of the "delay" change were worse on 4 cores (run 51874324149). Idea: its limit of 10 delay periods (1 s) is used up before the first request arrives, so background compilation competes with the first requests.

Criteria, fixed before the run (change against main, median and range of the pairs):
- The idea is confirmed if these losses disappear both with "limit 50" and with "no limit": Windows, full load, first second; Linux, 1000 requests/s, 99% latency of the first 5 s; Windows, new endpoints, CPU in total. "Disappeared" = median no worse than 5% and the range includes zero.
- "limit 50" is a success only if in addition Linux, full load, first 5 s stays better: median at least +5% and the whole range above zero.
- "delay" itself must show the losses again, otherwise the run says nothing about the cause.
