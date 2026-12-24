Checks of changes for dotnet/runtime on macOS with the Xcode version of the official build. The task here builds a Release runtime with native PGO data
(`native-pgo.patch`) and one without, checks the debug info, and compares the JIT time of both.
