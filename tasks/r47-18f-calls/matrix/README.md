# 585 operations with matrices, quaternions, planes and vectors
Compile `matrix-operations.cs` and `util.cs` together (C#, unsafe, language version preview) to `matrix-operations.dll`, then:

    python run.py CORERUN matrix-operations.dll        (Arm64: add --arm64)

10 seconds. It runs every operation with the JIT, in the first version of a method and optimized, on x64 also without AVX2 and without FMA, and compares the results bit by bit. It ends with PASSED (exit code 0) or FAILED (exit code 1) and names each operation that is wrong.
- Allowed differences: only the bits of a NaN (NaN op NaN may return either operand); the upper elements of CreateScalarUnsafe (undefined). run.py knows both, so nobody has to judge anything. A plain diff of the outputs shows 9 to 18 such operations.
- `expected-linux-x64.txt`: the output on Linux. The number of operations that differ only in NaN bits can be another one on Windows.
- What it is for: on Windows x64 a matrix operation of the interpreter rounded in another way than the library in versions of r4.7-18 before 263a2925b.
