namespace LibC; public static class C { public static int First() => 1; public static int Second() => 2; public static int UseB(int x) => LibB.B.Get(x); public static int Last() => 3; }
