"""huge.py > huge.cs: a method whose temporaries don't fit into the interpreter's stack if each has a slot of its own"""
import sys
lines = "".join(f"{'b = b + a' if n % 2 else 'a = a + b'} + {1 + (n - 1) % (31 if n % 2 else 97)};\n" for n in range(1, 150001))
sys.stdout.write("// a method whose temporaries don't fit into the interpreter's stack if each has a slot of its own\nusing System; using System.Runtime.CompilerServices; class P {\n[MethodImpl(MethodImplOptions.NoInlining)] static int F(int a, int b) {\n" + lines + "return a + b; }\nstatic int Main() { int r = F(3, 4); Console.WriteLine(r); return r == -1996378346 ? 100 : 1; } }")
