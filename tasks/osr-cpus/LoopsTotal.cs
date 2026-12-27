using System;
using System.Diagnostics;
struct Ent { public float X, Y, Z, Vx, Vy, Vz; public int State, Hp, Team; public int[] Inv; }
static class Sys {
 static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
 static float Len(in Ent e) => MathF.Sqrt(e.X * e.X + e.Y * e.Y + e.Z * e.Z);
 static int Mix(int a, int b) => (a * 31) ^ (b + (a >> 7));
 static int Pick(int[] inv, int i) => inv[i & 7];

 public static int L10_1(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
 return r; }
 public static int L10_2(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
 return r; }
 public static int L10_4(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
 return r; }
 public static int L10_10(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  }
 return r; }
 public static int L40_1(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
 return r; }
 public static int L40_2(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
 return r; }
 public static int L40_4(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
 return r; }
 public static int L40_10(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  }
 return r; }
 public static int L120_1(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
 return r; }
 public static int L120_2(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
 return r; }
 public static int L120_4(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
 return r; }
 public static int L120_10(Ent[] es, float dt) { int r = 0;
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.X = Clamp(e.X + e.Vx * dt, -10f, 10f);
  if (e.State > 1) r += Pick(e.Inv, r + 1); else e.State++;
  e.Hp = Mix(e.Hp, r + 2) & 1023;
  if (Len(e) > 8f) { e.Vx = -e.Vx; r ^= 3; }
  e.Vy += e.Team == 0 ? 4f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 5) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -16f, 16f);
  if (e.State > 7) r += Pick(e.Inv, r + 7); else e.State++;
  e.Hp = Mix(e.Hp, r + 8) & 1023;
  if (Len(e) > 14f) { e.Vx = -e.Vx; r ^= 9; }
  e.Vy += e.Team == 2 ? 10f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 11) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -22f, 22f);
  if (e.State > 4) r += Pick(e.Inv, r + 13); else e.State++;
  e.Hp = Mix(e.Hp, r + 14) & 1023;
  if (Len(e) > 20f) { e.Vx = -e.Vx; r ^= 15; }
  e.Vy += e.Team == 0 ? 16f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 17) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -28f, 28f);
  if (e.State > 1) r += Pick(e.Inv, r + 19); else e.State++;
  e.Hp = Mix(e.Hp, r + 20) & 1023;
  if (Len(e) > 26f) { e.Vx = -e.Vx; r ^= 21; }
  e.Vy += e.Team == 2 ? 22f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 23) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -34f, 34f);
  if (e.State > 7) r += Pick(e.Inv, r + 25); else e.State++;
  e.Hp = Mix(e.Hp, r + 26) & 1023;
  if (Len(e) > 32f) { e.Vx = -e.Vx; r ^= 27; }
  e.Vy += e.Team == 0 ? 28f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 29) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -40f, 40f);
  if (e.State > 4) r += Pick(e.Inv, r + 31); else e.State++;
  e.Hp = Mix(e.Hp, r + 32) & 1023;
  if (Len(e) > 38f) { e.Vx = -e.Vx; r ^= 33; }
  e.Vy += e.Team == 2 ? 34f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 35) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -46f, 46f);
  if (e.State > 1) r += Pick(e.Inv, r + 37); else e.State++;
  e.Hp = Mix(e.Hp, r + 38) & 1023;
  if (Len(e) > 44f) { e.Vx = -e.Vx; r ^= 39; }
  e.Vy += e.Team == 0 ? 40f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 41) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -52f, 52f);
  if (e.State > 7) r += Pick(e.Inv, r + 43); else e.State++;
  e.Hp = Mix(e.Hp, r + 44) & 1023;
  if (Len(e) > 50f) { e.Vx = -e.Vx; r ^= 45; }
  e.Vy += e.Team == 2 ? 46f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 47) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -58f, 58f);
  if (e.State > 4) r += Pick(e.Inv, r + 49); else e.State++;
  e.Hp = Mix(e.Hp, r + 50) & 1023;
  if (Len(e) > 56f) { e.Vx = -e.Vx; r ^= 51; }
  e.Vy += e.Team == 0 ? 52f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 53) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -64f, 64f);
  if (e.State > 1) r += Pick(e.Inv, r + 55); else e.State++;
  e.Hp = Mix(e.Hp, r + 56) & 1023;
  if (Len(e) > 62f) { e.Vx = -e.Vx; r ^= 57; }
  e.Vy += e.Team == 2 ? 58f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 59) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -70f, 70f);
  if (e.State > 7) r += Pick(e.Inv, r + 61); else e.State++;
  e.Hp = Mix(e.Hp, r + 62) & 1023;
  if (Len(e) > 68f) { e.Vx = -e.Vx; r ^= 63; }
  e.Vy += e.Team == 0 ? 64f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 65) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -76f, 76f);
  if (e.State > 4) r += Pick(e.Inv, r + 67); else e.State++;
  e.Hp = Mix(e.Hp, r + 68) & 1023;
  if (Len(e) > 74f) { e.Vx = -e.Vx; r ^= 69; }
  e.Vy += e.Team == 2 ? 70f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 71) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -82f, 82f);
  if (e.State > 1) r += Pick(e.Inv, r + 73); else e.State++;
  e.Hp = Mix(e.Hp, r + 74) & 1023;
  if (Len(e) > 80f) { e.Vx = -e.Vx; r ^= 75; }
  e.Vy += e.Team == 0 ? 76f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 77) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -88f, 88f);
  if (e.State > 7) r += Pick(e.Inv, r + 79); else e.State++;
  e.Hp = Mix(e.Hp, r + 80) & 1023;
  if (Len(e) > 86f) { e.Vx = -e.Vx; r ^= 81; }
  e.Vy += e.Team == 2 ? 82f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 83) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -94f, 94f);
  if (e.State > 4) r += Pick(e.Inv, r + 85); else e.State++;
  e.Hp = Mix(e.Hp, r + 86) & 1023;
  if (Len(e) > 92f) { e.Vx = -e.Vx; r ^= 87; }
  e.Vy += e.Team == 0 ? 88f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 89) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -100f, 100f);
  if (e.State > 1) r += Pick(e.Inv, r + 91); else e.State++;
  e.Hp = Mix(e.Hp, r + 92) & 1023;
  if (Len(e) > 98f) { e.Vx = -e.Vx; r ^= 93; }
  e.Vy += e.Team == 2 ? 94f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 95) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -106f, 106f);
  if (e.State > 7) r += Pick(e.Inv, r + 97); else e.State++;
  e.Hp = Mix(e.Hp, r + 98) & 1023;
  if (Len(e) > 104f) { e.Vx = -e.Vx; r ^= 99; }
  e.Vy += e.Team == 0 ? 100f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 101) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -112f, 112f);
  if (e.State > 4) r += Pick(e.Inv, r + 103); else e.State++;
  e.Hp = Mix(e.Hp, r + 104) & 1023;
  if (Len(e) > 110f) { e.Vx = -e.Vx; r ^= 105; }
  e.Vy += e.Team == 2 ? 106f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 107) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -118f, 118f);
  if (e.State > 1) r += Pick(e.Inv, r + 109); else e.State++;
  e.Hp = Mix(e.Hp, r + 110) & 1023;
  if (Len(e) > 116f) { e.Vx = -e.Vx; r ^= 111; }
  e.Vy += e.Team == 0 ? 112f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 113) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -124f, 124f);
  if (e.State > 7) r += Pick(e.Inv, r + 115); else e.State++;
  e.Hp = Mix(e.Hp, r + 116) & 1023;
  if (Len(e) > 122f) { e.Vx = -e.Vx; r ^= 117; }
  e.Vy += e.Team == 2 ? 118f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 119) & 7] = Mix(r, e.Hp);
  }
 return r; }
}
static class Program { static int sink0; static void Main(string[] a) { long mainStart = Stopwatch.GetTimestamp(); int n = int.Parse(a[1]), calls = int.Parse(a[2]); var es = new Ent[n]; for (int i = 0; i < n; i++) { es[i].Inv = new int[8]; es[i].Vx = i % 5; es[i].Team = i & 3; }
 var f = new System.Collections.Generic.Dictionary<string, Func<Ent[], float, int>> {["10x1"] = Sys.L10_1, ["10x2"] = Sys.L10_2, ["10x4"] = Sys.L10_4, ["10x10"] = Sys.L10_10, ["40x1"] = Sys.L40_1, ["40x2"] = Sys.L40_2, ["40x4"] = Sys.L40_4, ["40x10"] = Sys.L40_10, ["120x1"] = Sys.L120_1, ["120x2"] = Sys.L120_2, ["120x4"] = Sys.L120_4, ["120x10"] = Sys.L120_10}[a[0]];
 if (a.Length > 3 && a[3] == "init") { var big = new Ent[12000]; for (int i = 0; i < big.Length; i++) big[i].Inv = es[0].Inv; sink0 ^= Sys.L10_1(big, 0.016f); sink0 ^= Sys.L10_2(big, 0.016f); } if (a.Length > 3 && a[3] != "total") System.Threading.SpinWait.SpinUntil(() => false, 300); double ms = 1000.0 / Stopwatch.Frequency; int sink = sink0; var t = new double[calls]; long begin = Stopwatch.GetTimestamp();
 for (int i = 0; i < calls; i++) { long x = Stopwatch.GetTimestamp(); sink ^= f(es, 0.016f); t[i] = (Stopwatch.GetTimestamp() - x) * ms; if (calls > 1) while ((Stopwatch.GetTimestamp() - x) * ms < Math.Max(4, t[i] + 1)) ; }
 if (a.Length > 3 && a[3] == "total") t = new[] { (Stopwatch.GetTimestamp() - mainStart) * ms };
 Console.WriteLine(sink + " " + string.Join(" ", Array.ConvertAll(t, x => x.ToString("F3")))); } }