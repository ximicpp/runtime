Checks of changes for dotnet/runtime on Windows and Linux. Each task builds CoreCLR (Checked) and the libraries (Release) without and with
the patches in `tasks/<task>`, and runs the same checks on both builds. `jobs.json` lists the tasks that a push to this branch runs.
A task with `release` in `tasks.json` has only one Release build of the runtime, on its own base, and its script does the rest.
