Purpose: with 20 threads on 10 cores that all take the code versioning lock, the change makes the installation of call counters slower, and tier 1 is done 14% later. Does an ASP.NET service on 4 cores show that?

Criteria, fixed before the run (change against main, 14 pairs, each scenario and system on its own):
- Harm: requests in the first 2 s or in the first 5 s (both full load scenarios), or the 99% latency of the first 5 s (1000 requests/s), are worse by 3% or more in the median and worse in at least 11 of the 14 pairs.
- No harm: none of these is worse by 3% or more in the median.
- Anything else is open.
