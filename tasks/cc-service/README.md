Purpose: with 20 threads on 10 cores that all take the code versioning lock, the change makes the installation of call counters slower, and tier 1 is done 14% later. Does an ASP.NET service on 4 cores show that?

Criteria, fixed before the run (change against main, 14 pairs, each scenario and system on its own):
- Harm: requests in the first 2 s or in the first 5 s (both full load scenarios), or the 99% latency of the first 5 s (1000 requests/s), are worse by 3% or more in the median and worse in at least 11 of the 14 pairs.
- No harm: none of these is worse by 3% or more in the median.
- Anything else is open.

## Second run, Windows x64 only, criteria fixed 2026-12-26 before the run

First run 51911340711 (14 pairs): Linux no harm; Windows open, because with 64 connections the requests in the first 2 s were 3.2% fewer (10 of 14 pairs worse).
Repeat only this scenario (all endpoints, 64 connections), 30 pairs, new data only, not combined with the first run.
- Harm: requests in the first 2 s or in the first 5 s are worse by 2% or more in the median and worse in at least 21 of the 30 pairs.
- No harm: both are worse by less than 2% in the median, or better.
- Anything else is open and counts as a cost that the PR text has to name.
All other values are only reported.
