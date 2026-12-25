Checks of changes for dotnet/runtime on Windows and Linux. Each task builds CoreCLR (Checked) and the libraries (Release) without and with
the patches in `tasks/<task>`, and runs the same checks on both builds. `jobs.json` lists the tasks that a push to this branch runs.
A task with `release` in `tasks.json` has only one Release build of the runtime, on its own base, and its script does the rest.

To use few machines:
- Only a push that changes `jobs.json` starts a run. One run at a time, at most 4 machines, look for a running one before you push.
- List only what changed since its last result. A task that passed is not run again for the same sources.
- Put tests that need the same build into one task. First compile and test on your own machine.
