Purpose: when the tiering delay ends, the background thread installs all call counters under one hold of the code versioning lock, and other threads wait for that lock. The change installs 16 per lock hold. The test program runs a frame loop that calls thousands of methods.

Criteria, fixed before the run (change against main, 20 pairs, both delays, each system on its own):
- Success: the slowest frame without a compilation is at least 15% faster in the median, and faster in at least 15 of 20 pairs.
- No harm: median of "time of all frames", "steady after frame" and of all whole programs no worse than +3%, or the range includes zero.
- If main's slowest frame is not at least 1.5 times its fifth slowest frame, the program does not show the problem on that system and the run says nothing.
