using System;
using System.Diagnostics;
struct Ent { public float X, Y, Z, Vx, Vy, Vz; public int State, Hp, Team; public int[] Inv; }
static class Sys {
 static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
 static float Len(in Ent e) => MathF.Sqrt(e.X * e.X + e.Y * e.Y + e.Z * e.Z);
 static int Mix(int a, int b) => (a * 31) ^ (b + (a >> 7));
 static int Pick(int[] inv, int i) => inv[i & 7];
 public static int S10_0(Ent[] es, float dt) { int r = 0; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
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
  } return r; }
 public static int S10_1(Ent[] es, float dt) { int r = 1; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (e.State > 0) r += Pick(e.Inv, r + 0); else e.State++;
  e.Hp = Mix(e.Hp, r + 1) & 1023;
  if (Len(e) > 7f) { e.Vx = -e.Vx; r ^= 2; }
  e.Vy += e.Team == 3 ? 3f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 4) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -15f, 15f);
  if (e.State > 6) r += Pick(e.Inv, r + 6); else e.State++;
  e.Hp = Mix(e.Hp, r + 7) & 1023;
  if (Len(e) > 13f) { e.Vx = -e.Vx; r ^= 8; }
  e.Vy += e.Team == 1 ? 9f * dt : -dt; e.Y += e.Vy * dt;
  } return r; }
 public static int S10_2(Ent[] es, float dt) { int r = 2; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.Hp = Mix(e.Hp, r + 0) & 1023;
  if (Len(e) > 6f) { e.Vx = -e.Vx; r ^= 1; }
  e.Vy += e.Team == 2 ? 2f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 3) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -14f, 14f);
  if (e.State > 5) r += Pick(e.Inv, r + 5); else e.State++;
  e.Hp = Mix(e.Hp, r + 6) & 1023;
  if (Len(e) > 12f) { e.Vx = -e.Vx; r ^= 7; }
  e.Vy += e.Team == 0 ? 8f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 9) & 7] = Mix(r, e.Hp);
  } return r; }
 public static int S10_3(Ent[] es, float dt) { int r = 3; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (Len(e) > 5f) { e.Vx = -e.Vx; r ^= 0; }
  e.Vy += e.Team == 1 ? 1f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 2) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -13f, 13f);
  if (e.State > 4) r += Pick(e.Inv, r + 4); else e.State++;
  e.Hp = Mix(e.Hp, r + 5) & 1023;
  if (Len(e) > 11f) { e.Vx = -e.Vx; r ^= 6; }
  e.Vy += e.Team == 3 ? 7f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 8) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -19f, 19f);
  } return r; }
 public static int S40_0(Ent[] es, float dt) { int r = 0; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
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
  } return r; }
 public static int S40_1(Ent[] es, float dt) { int r = 1; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (e.State > 0) r += Pick(e.Inv, r + 0); else e.State++;
  e.Hp = Mix(e.Hp, r + 1) & 1023;
  if (Len(e) > 7f) { e.Vx = -e.Vx; r ^= 2; }
  e.Vy += e.Team == 3 ? 3f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 4) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -15f, 15f);
  if (e.State > 6) r += Pick(e.Inv, r + 6); else e.State++;
  e.Hp = Mix(e.Hp, r + 7) & 1023;
  if (Len(e) > 13f) { e.Vx = -e.Vx; r ^= 8; }
  e.Vy += e.Team == 1 ? 9f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 10) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -21f, 21f);
  if (e.State > 3) r += Pick(e.Inv, r + 12); else e.State++;
  e.Hp = Mix(e.Hp, r + 13) & 1023;
  if (Len(e) > 19f) { e.Vx = -e.Vx; r ^= 14; }
  e.Vy += e.Team == 3 ? 15f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 16) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -27f, 27f);
  if (e.State > 0) r += Pick(e.Inv, r + 18); else e.State++;
  e.Hp = Mix(e.Hp, r + 19) & 1023;
  if (Len(e) > 25f) { e.Vx = -e.Vx; r ^= 20; }
  e.Vy += e.Team == 1 ? 21f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 22) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -33f, 33f);
  if (e.State > 6) r += Pick(e.Inv, r + 24); else e.State++;
  e.Hp = Mix(e.Hp, r + 25) & 1023;
  if (Len(e) > 31f) { e.Vx = -e.Vx; r ^= 26; }
  e.Vy += e.Team == 3 ? 27f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 28) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -39f, 39f);
  if (e.State > 3) r += Pick(e.Inv, r + 30); else e.State++;
  e.Hp = Mix(e.Hp, r + 31) & 1023;
  if (Len(e) > 37f) { e.Vx = -e.Vx; r ^= 32; }
  e.Vy += e.Team == 1 ? 33f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 34) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -45f, 45f);
  if (e.State > 0) r += Pick(e.Inv, r + 36); else e.State++;
  e.Hp = Mix(e.Hp, r + 37) & 1023;
  if (Len(e) > 43f) { e.Vx = -e.Vx; r ^= 38; }
  e.Vy += e.Team == 3 ? 39f * dt : -dt; e.Y += e.Vy * dt;
  } return r; }
 public static int S40_2(Ent[] es, float dt) { int r = 2; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.Hp = Mix(e.Hp, r + 0) & 1023;
  if (Len(e) > 6f) { e.Vx = -e.Vx; r ^= 1; }
  e.Vy += e.Team == 2 ? 2f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 3) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -14f, 14f);
  if (e.State > 5) r += Pick(e.Inv, r + 5); else e.State++;
  e.Hp = Mix(e.Hp, r + 6) & 1023;
  if (Len(e) > 12f) { e.Vx = -e.Vx; r ^= 7; }
  e.Vy += e.Team == 0 ? 8f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 9) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -20f, 20f);
  if (e.State > 2) r += Pick(e.Inv, r + 11); else e.State++;
  e.Hp = Mix(e.Hp, r + 12) & 1023;
  if (Len(e) > 18f) { e.Vx = -e.Vx; r ^= 13; }
  e.Vy += e.Team == 2 ? 14f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 15) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -26f, 26f);
  if (e.State > 8) r += Pick(e.Inv, r + 17); else e.State++;
  e.Hp = Mix(e.Hp, r + 18) & 1023;
  if (Len(e) > 24f) { e.Vx = -e.Vx; r ^= 19; }
  e.Vy += e.Team == 0 ? 20f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 21) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -32f, 32f);
  if (e.State > 5) r += Pick(e.Inv, r + 23); else e.State++;
  e.Hp = Mix(e.Hp, r + 24) & 1023;
  if (Len(e) > 30f) { e.Vx = -e.Vx; r ^= 25; }
  e.Vy += e.Team == 2 ? 26f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 27) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -38f, 38f);
  if (e.State > 2) r += Pick(e.Inv, r + 29); else e.State++;
  e.Hp = Mix(e.Hp, r + 30) & 1023;
  if (Len(e) > 36f) { e.Vx = -e.Vx; r ^= 31; }
  e.Vy += e.Team == 0 ? 32f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 33) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -44f, 44f);
  if (e.State > 8) r += Pick(e.Inv, r + 35); else e.State++;
  e.Hp = Mix(e.Hp, r + 36) & 1023;
  if (Len(e) > 42f) { e.Vx = -e.Vx; r ^= 37; }
  e.Vy += e.Team == 2 ? 38f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 39) & 7] = Mix(r, e.Hp);
  } return r; }
 public static int S40_3(Ent[] es, float dt) { int r = 3; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (Len(e) > 5f) { e.Vx = -e.Vx; r ^= 0; }
  e.Vy += e.Team == 1 ? 1f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 2) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -13f, 13f);
  if (e.State > 4) r += Pick(e.Inv, r + 4); else e.State++;
  e.Hp = Mix(e.Hp, r + 5) & 1023;
  if (Len(e) > 11f) { e.Vx = -e.Vx; r ^= 6; }
  e.Vy += e.Team == 3 ? 7f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 8) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -19f, 19f);
  if (e.State > 1) r += Pick(e.Inv, r + 10); else e.State++;
  e.Hp = Mix(e.Hp, r + 11) & 1023;
  if (Len(e) > 17f) { e.Vx = -e.Vx; r ^= 12; }
  e.Vy += e.Team == 1 ? 13f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 14) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -25f, 25f);
  if (e.State > 7) r += Pick(e.Inv, r + 16); else e.State++;
  e.Hp = Mix(e.Hp, r + 17) & 1023;
  if (Len(e) > 23f) { e.Vx = -e.Vx; r ^= 18; }
  e.Vy += e.Team == 3 ? 19f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 20) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -31f, 31f);
  if (e.State > 4) r += Pick(e.Inv, r + 22); else e.State++;
  e.Hp = Mix(e.Hp, r + 23) & 1023;
  if (Len(e) > 29f) { e.Vx = -e.Vx; r ^= 24; }
  e.Vy += e.Team == 1 ? 25f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 26) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -37f, 37f);
  if (e.State > 1) r += Pick(e.Inv, r + 28); else e.State++;
  e.Hp = Mix(e.Hp, r + 29) & 1023;
  if (Len(e) > 35f) { e.Vx = -e.Vx; r ^= 30; }
  e.Vy += e.Team == 3 ? 31f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 32) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -43f, 43f);
  if (e.State > 7) r += Pick(e.Inv, r + 34); else e.State++;
  e.Hp = Mix(e.Hp, r + 35) & 1023;
  if (Len(e) > 41f) { e.Vx = -e.Vx; r ^= 36; }
  e.Vy += e.Team == 1 ? 37f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 38) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -49f, 49f);
  } return r; }
 public static int S120_0(Ent[] es, float dt) { int r = 0; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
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
  } return r; }
 public static int S120_1(Ent[] es, float dt) { int r = 1; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (e.State > 0) r += Pick(e.Inv, r + 0); else e.State++;
  e.Hp = Mix(e.Hp, r + 1) & 1023;
  if (Len(e) > 7f) { e.Vx = -e.Vx; r ^= 2; }
  e.Vy += e.Team == 3 ? 3f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 4) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -15f, 15f);
  if (e.State > 6) r += Pick(e.Inv, r + 6); else e.State++;
  e.Hp = Mix(e.Hp, r + 7) & 1023;
  if (Len(e) > 13f) { e.Vx = -e.Vx; r ^= 8; }
  e.Vy += e.Team == 1 ? 9f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 10) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -21f, 21f);
  if (e.State > 3) r += Pick(e.Inv, r + 12); else e.State++;
  e.Hp = Mix(e.Hp, r + 13) & 1023;
  if (Len(e) > 19f) { e.Vx = -e.Vx; r ^= 14; }
  e.Vy += e.Team == 3 ? 15f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 16) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -27f, 27f);
  if (e.State > 0) r += Pick(e.Inv, r + 18); else e.State++;
  e.Hp = Mix(e.Hp, r + 19) & 1023;
  if (Len(e) > 25f) { e.Vx = -e.Vx; r ^= 20; }
  e.Vy += e.Team == 1 ? 21f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 22) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -33f, 33f);
  if (e.State > 6) r += Pick(e.Inv, r + 24); else e.State++;
  e.Hp = Mix(e.Hp, r + 25) & 1023;
  if (Len(e) > 31f) { e.Vx = -e.Vx; r ^= 26; }
  e.Vy += e.Team == 3 ? 27f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 28) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -39f, 39f);
  if (e.State > 3) r += Pick(e.Inv, r + 30); else e.State++;
  e.Hp = Mix(e.Hp, r + 31) & 1023;
  if (Len(e) > 37f) { e.Vx = -e.Vx; r ^= 32; }
  e.Vy += e.Team == 1 ? 33f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 34) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -45f, 45f);
  if (e.State > 0) r += Pick(e.Inv, r + 36); else e.State++;
  e.Hp = Mix(e.Hp, r + 37) & 1023;
  if (Len(e) > 43f) { e.Vx = -e.Vx; r ^= 38; }
  e.Vy += e.Team == 3 ? 39f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 40) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -51f, 51f);
  if (e.State > 6) r += Pick(e.Inv, r + 42); else e.State++;
  e.Hp = Mix(e.Hp, r + 43) & 1023;
  if (Len(e) > 49f) { e.Vx = -e.Vx; r ^= 44; }
  e.Vy += e.Team == 1 ? 45f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 46) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -57f, 57f);
  if (e.State > 3) r += Pick(e.Inv, r + 48); else e.State++;
  e.Hp = Mix(e.Hp, r + 49) & 1023;
  if (Len(e) > 55f) { e.Vx = -e.Vx; r ^= 50; }
  e.Vy += e.Team == 3 ? 51f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 52) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -63f, 63f);
  if (e.State > 0) r += Pick(e.Inv, r + 54); else e.State++;
  e.Hp = Mix(e.Hp, r + 55) & 1023;
  if (Len(e) > 61f) { e.Vx = -e.Vx; r ^= 56; }
  e.Vy += e.Team == 1 ? 57f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 58) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -69f, 69f);
  if (e.State > 6) r += Pick(e.Inv, r + 60); else e.State++;
  e.Hp = Mix(e.Hp, r + 61) & 1023;
  if (Len(e) > 67f) { e.Vx = -e.Vx; r ^= 62; }
  e.Vy += e.Team == 3 ? 63f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 64) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -75f, 75f);
  if (e.State > 3) r += Pick(e.Inv, r + 66); else e.State++;
  e.Hp = Mix(e.Hp, r + 67) & 1023;
  if (Len(e) > 73f) { e.Vx = -e.Vx; r ^= 68; }
  e.Vy += e.Team == 1 ? 69f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 70) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -81f, 81f);
  if (e.State > 0) r += Pick(e.Inv, r + 72); else e.State++;
  e.Hp = Mix(e.Hp, r + 73) & 1023;
  if (Len(e) > 79f) { e.Vx = -e.Vx; r ^= 74; }
  e.Vy += e.Team == 3 ? 75f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 76) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -87f, 87f);
  if (e.State > 6) r += Pick(e.Inv, r + 78); else e.State++;
  e.Hp = Mix(e.Hp, r + 79) & 1023;
  if (Len(e) > 85f) { e.Vx = -e.Vx; r ^= 80; }
  e.Vy += e.Team == 1 ? 81f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 82) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -93f, 93f);
  if (e.State > 3) r += Pick(e.Inv, r + 84); else e.State++;
  e.Hp = Mix(e.Hp, r + 85) & 1023;
  if (Len(e) > 91f) { e.Vx = -e.Vx; r ^= 86; }
  e.Vy += e.Team == 3 ? 87f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 88) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -99f, 99f);
  if (e.State > 0) r += Pick(e.Inv, r + 90); else e.State++;
  e.Hp = Mix(e.Hp, r + 91) & 1023;
  if (Len(e) > 97f) { e.Vx = -e.Vx; r ^= 92; }
  e.Vy += e.Team == 1 ? 93f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 94) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -105f, 105f);
  if (e.State > 6) r += Pick(e.Inv, r + 96); else e.State++;
  e.Hp = Mix(e.Hp, r + 97) & 1023;
  if (Len(e) > 103f) { e.Vx = -e.Vx; r ^= 98; }
  e.Vy += e.Team == 3 ? 99f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 100) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -111f, 111f);
  if (e.State > 3) r += Pick(e.Inv, r + 102); else e.State++;
  e.Hp = Mix(e.Hp, r + 103) & 1023;
  if (Len(e) > 109f) { e.Vx = -e.Vx; r ^= 104; }
  e.Vy += e.Team == 1 ? 105f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 106) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -117f, 117f);
  if (e.State > 0) r += Pick(e.Inv, r + 108); else e.State++;
  e.Hp = Mix(e.Hp, r + 109) & 1023;
  if (Len(e) > 115f) { e.Vx = -e.Vx; r ^= 110; }
  e.Vy += e.Team == 3 ? 111f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 112) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -123f, 123f);
  if (e.State > 6) r += Pick(e.Inv, r + 114); else e.State++;
  e.Hp = Mix(e.Hp, r + 115) & 1023;
  if (Len(e) > 121f) { e.Vx = -e.Vx; r ^= 116; }
  e.Vy += e.Team == 1 ? 117f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 118) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -129f, 129f);
  } return r; }
 public static int S120_2(Ent[] es, float dt) { int r = 2; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.Hp = Mix(e.Hp, r + 0) & 1023;
  if (Len(e) > 6f) { e.Vx = -e.Vx; r ^= 1; }
  e.Vy += e.Team == 2 ? 2f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 3) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -14f, 14f);
  if (e.State > 5) r += Pick(e.Inv, r + 5); else e.State++;
  e.Hp = Mix(e.Hp, r + 6) & 1023;
  if (Len(e) > 12f) { e.Vx = -e.Vx; r ^= 7; }
  e.Vy += e.Team == 0 ? 8f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 9) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -20f, 20f);
  if (e.State > 2) r += Pick(e.Inv, r + 11); else e.State++;
  e.Hp = Mix(e.Hp, r + 12) & 1023;
  if (Len(e) > 18f) { e.Vx = -e.Vx; r ^= 13; }
  e.Vy += e.Team == 2 ? 14f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 15) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -26f, 26f);
  if (e.State > 8) r += Pick(e.Inv, r + 17); else e.State++;
  e.Hp = Mix(e.Hp, r + 18) & 1023;
  if (Len(e) > 24f) { e.Vx = -e.Vx; r ^= 19; }
  e.Vy += e.Team == 0 ? 20f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 21) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -32f, 32f);
  if (e.State > 5) r += Pick(e.Inv, r + 23); else e.State++;
  e.Hp = Mix(e.Hp, r + 24) & 1023;
  if (Len(e) > 30f) { e.Vx = -e.Vx; r ^= 25; }
  e.Vy += e.Team == 2 ? 26f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 27) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -38f, 38f);
  if (e.State > 2) r += Pick(e.Inv, r + 29); else e.State++;
  e.Hp = Mix(e.Hp, r + 30) & 1023;
  if (Len(e) > 36f) { e.Vx = -e.Vx; r ^= 31; }
  e.Vy += e.Team == 0 ? 32f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 33) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -44f, 44f);
  if (e.State > 8) r += Pick(e.Inv, r + 35); else e.State++;
  e.Hp = Mix(e.Hp, r + 36) & 1023;
  if (Len(e) > 42f) { e.Vx = -e.Vx; r ^= 37; }
  e.Vy += e.Team == 2 ? 38f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 39) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -50f, 50f);
  if (e.State > 5) r += Pick(e.Inv, r + 41); else e.State++;
  e.Hp = Mix(e.Hp, r + 42) & 1023;
  if (Len(e) > 48f) { e.Vx = -e.Vx; r ^= 43; }
  e.Vy += e.Team == 0 ? 44f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 45) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -56f, 56f);
  if (e.State > 2) r += Pick(e.Inv, r + 47); else e.State++;
  e.Hp = Mix(e.Hp, r + 48) & 1023;
  if (Len(e) > 54f) { e.Vx = -e.Vx; r ^= 49; }
  e.Vy += e.Team == 2 ? 50f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 51) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -62f, 62f);
  if (e.State > 8) r += Pick(e.Inv, r + 53); else e.State++;
  e.Hp = Mix(e.Hp, r + 54) & 1023;
  if (Len(e) > 60f) { e.Vx = -e.Vx; r ^= 55; }
  e.Vy += e.Team == 0 ? 56f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 57) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -68f, 68f);
  if (e.State > 5) r += Pick(e.Inv, r + 59); else e.State++;
  e.Hp = Mix(e.Hp, r + 60) & 1023;
  if (Len(e) > 66f) { e.Vx = -e.Vx; r ^= 61; }
  e.Vy += e.Team == 2 ? 62f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 63) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -74f, 74f);
  if (e.State > 2) r += Pick(e.Inv, r + 65); else e.State++;
  e.Hp = Mix(e.Hp, r + 66) & 1023;
  if (Len(e) > 72f) { e.Vx = -e.Vx; r ^= 67; }
  e.Vy += e.Team == 0 ? 68f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 69) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -80f, 80f);
  if (e.State > 8) r += Pick(e.Inv, r + 71); else e.State++;
  e.Hp = Mix(e.Hp, r + 72) & 1023;
  if (Len(e) > 78f) { e.Vx = -e.Vx; r ^= 73; }
  e.Vy += e.Team == 2 ? 74f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 75) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -86f, 86f);
  if (e.State > 5) r += Pick(e.Inv, r + 77); else e.State++;
  e.Hp = Mix(e.Hp, r + 78) & 1023;
  if (Len(e) > 84f) { e.Vx = -e.Vx; r ^= 79; }
  e.Vy += e.Team == 0 ? 80f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 81) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -92f, 92f);
  if (e.State > 2) r += Pick(e.Inv, r + 83); else e.State++;
  e.Hp = Mix(e.Hp, r + 84) & 1023;
  if (Len(e) > 90f) { e.Vx = -e.Vx; r ^= 85; }
  e.Vy += e.Team == 2 ? 86f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 87) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -98f, 98f);
  if (e.State > 8) r += Pick(e.Inv, r + 89); else e.State++;
  e.Hp = Mix(e.Hp, r + 90) & 1023;
  if (Len(e) > 96f) { e.Vx = -e.Vx; r ^= 91; }
  e.Vy += e.Team == 0 ? 92f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 93) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -104f, 104f);
  if (e.State > 5) r += Pick(e.Inv, r + 95); else e.State++;
  e.Hp = Mix(e.Hp, r + 96) & 1023;
  if (Len(e) > 102f) { e.Vx = -e.Vx; r ^= 97; }
  e.Vy += e.Team == 2 ? 98f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 99) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -110f, 110f);
  if (e.State > 2) r += Pick(e.Inv, r + 101); else e.State++;
  e.Hp = Mix(e.Hp, r + 102) & 1023;
  if (Len(e) > 108f) { e.Vx = -e.Vx; r ^= 103; }
  e.Vy += e.Team == 0 ? 104f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 105) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -116f, 116f);
  if (e.State > 8) r += Pick(e.Inv, r + 107); else e.State++;
  e.Hp = Mix(e.Hp, r + 108) & 1023;
  if (Len(e) > 114f) { e.Vx = -e.Vx; r ^= 109; }
  e.Vy += e.Team == 2 ? 110f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 111) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -122f, 122f);
  if (e.State > 5) r += Pick(e.Inv, r + 113); else e.State++;
  e.Hp = Mix(e.Hp, r + 114) & 1023;
  if (Len(e) > 120f) { e.Vx = -e.Vx; r ^= 115; }
  e.Vy += e.Team == 0 ? 116f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 117) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -128f, 128f);
  if (e.State > 2) r += Pick(e.Inv, r + 119); else e.State++;
  } return r; }
 public static int S120_3(Ent[] es, float dt) { int r = 3; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (Len(e) > 5f) { e.Vx = -e.Vx; r ^= 0; }
  e.Vy += e.Team == 1 ? 1f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 2) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -13f, 13f);
  if (e.State > 4) r += Pick(e.Inv, r + 4); else e.State++;
  e.Hp = Mix(e.Hp, r + 5) & 1023;
  if (Len(e) > 11f) { e.Vx = -e.Vx; r ^= 6; }
  e.Vy += e.Team == 3 ? 7f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 8) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -19f, 19f);
  if (e.State > 1) r += Pick(e.Inv, r + 10); else e.State++;
  e.Hp = Mix(e.Hp, r + 11) & 1023;
  if (Len(e) > 17f) { e.Vx = -e.Vx; r ^= 12; }
  e.Vy += e.Team == 1 ? 13f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 14) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -25f, 25f);
  if (e.State > 7) r += Pick(e.Inv, r + 16); else e.State++;
  e.Hp = Mix(e.Hp, r + 17) & 1023;
  if (Len(e) > 23f) { e.Vx = -e.Vx; r ^= 18; }
  e.Vy += e.Team == 3 ? 19f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 20) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -31f, 31f);
  if (e.State > 4) r += Pick(e.Inv, r + 22); else e.State++;
  e.Hp = Mix(e.Hp, r + 23) & 1023;
  if (Len(e) > 29f) { e.Vx = -e.Vx; r ^= 24; }
  e.Vy += e.Team == 1 ? 25f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 26) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -37f, 37f);
  if (e.State > 1) r += Pick(e.Inv, r + 28); else e.State++;
  e.Hp = Mix(e.Hp, r + 29) & 1023;
  if (Len(e) > 35f) { e.Vx = -e.Vx; r ^= 30; }
  e.Vy += e.Team == 3 ? 31f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 32) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -43f, 43f);
  if (e.State > 7) r += Pick(e.Inv, r + 34); else e.State++;
  e.Hp = Mix(e.Hp, r + 35) & 1023;
  if (Len(e) > 41f) { e.Vx = -e.Vx; r ^= 36; }
  e.Vy += e.Team == 1 ? 37f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 38) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -49f, 49f);
  if (e.State > 4) r += Pick(e.Inv, r + 40); else e.State++;
  e.Hp = Mix(e.Hp, r + 41) & 1023;
  if (Len(e) > 47f) { e.Vx = -e.Vx; r ^= 42; }
  e.Vy += e.Team == 3 ? 43f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 44) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -55f, 55f);
  if (e.State > 1) r += Pick(e.Inv, r + 46); else e.State++;
  e.Hp = Mix(e.Hp, r + 47) & 1023;
  if (Len(e) > 53f) { e.Vx = -e.Vx; r ^= 48; }
  e.Vy += e.Team == 1 ? 49f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 50) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -61f, 61f);
  if (e.State > 7) r += Pick(e.Inv, r + 52); else e.State++;
  e.Hp = Mix(e.Hp, r + 53) & 1023;
  if (Len(e) > 59f) { e.Vx = -e.Vx; r ^= 54; }
  e.Vy += e.Team == 3 ? 55f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 56) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -67f, 67f);
  if (e.State > 4) r += Pick(e.Inv, r + 58); else e.State++;
  e.Hp = Mix(e.Hp, r + 59) & 1023;
  if (Len(e) > 65f) { e.Vx = -e.Vx; r ^= 60; }
  e.Vy += e.Team == 1 ? 61f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 62) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -73f, 73f);
  if (e.State > 1) r += Pick(e.Inv, r + 64); else e.State++;
  e.Hp = Mix(e.Hp, r + 65) & 1023;
  if (Len(e) > 71f) { e.Vx = -e.Vx; r ^= 66; }
  e.Vy += e.Team == 3 ? 67f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 68) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -79f, 79f);
  if (e.State > 7) r += Pick(e.Inv, r + 70); else e.State++;
  e.Hp = Mix(e.Hp, r + 71) & 1023;
  if (Len(e) > 77f) { e.Vx = -e.Vx; r ^= 72; }
  e.Vy += e.Team == 1 ? 73f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 74) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -85f, 85f);
  if (e.State > 4) r += Pick(e.Inv, r + 76); else e.State++;
  e.Hp = Mix(e.Hp, r + 77) & 1023;
  if (Len(e) > 83f) { e.Vx = -e.Vx; r ^= 78; }
  e.Vy += e.Team == 3 ? 79f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 80) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -91f, 91f);
  if (e.State > 1) r += Pick(e.Inv, r + 82); else e.State++;
  e.Hp = Mix(e.Hp, r + 83) & 1023;
  if (Len(e) > 89f) { e.Vx = -e.Vx; r ^= 84; }
  e.Vy += e.Team == 1 ? 85f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 86) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -97f, 97f);
  if (e.State > 7) r += Pick(e.Inv, r + 88); else e.State++;
  e.Hp = Mix(e.Hp, r + 89) & 1023;
  if (Len(e) > 95f) { e.Vx = -e.Vx; r ^= 90; }
  e.Vy += e.Team == 3 ? 91f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 92) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -103f, 103f);
  if (e.State > 4) r += Pick(e.Inv, r + 94); else e.State++;
  e.Hp = Mix(e.Hp, r + 95) & 1023;
  if (Len(e) > 101f) { e.Vx = -e.Vx; r ^= 96; }
  e.Vy += e.Team == 1 ? 97f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 98) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -109f, 109f);
  if (e.State > 1) r += Pick(e.Inv, r + 100); else e.State++;
  e.Hp = Mix(e.Hp, r + 101) & 1023;
  if (Len(e) > 107f) { e.Vx = -e.Vx; r ^= 102; }
  e.Vy += e.Team == 3 ? 103f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 104) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -115f, 115f);
  if (e.State > 7) r += Pick(e.Inv, r + 106); else e.State++;
  e.Hp = Mix(e.Hp, r + 107) & 1023;
  if (Len(e) > 113f) { e.Vx = -e.Vx; r ^= 108; }
  e.Vy += e.Team == 1 ? 109f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 110) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -121f, 121f);
  if (e.State > 4) r += Pick(e.Inv, r + 112); else e.State++;
  e.Hp = Mix(e.Hp, r + 113) & 1023;
  if (Len(e) > 119f) { e.Vx = -e.Vx; r ^= 114; }
  e.Vy += e.Team == 3 ? 115f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 116) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -127f, 127f);
  if (e.State > 1) r += Pick(e.Inv, r + 118); else e.State++;
  e.Hp = Mix(e.Hp, r + 119) & 1023;
  } return r; }
 public static int S300_0(Ent[] es, float dt) { int r = 0; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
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
  e.X = Clamp(e.X + e.Vx * dt, -130f, 130f);
  if (e.State > 4) r += Pick(e.Inv, r + 121); else e.State++;
  e.Hp = Mix(e.Hp, r + 122) & 1023;
  if (Len(e) > 128f) { e.Vx = -e.Vx; r ^= 123; }
  e.Vy += e.Team == 0 ? 124f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 125) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -136f, 136f);
  if (e.State > 1) r += Pick(e.Inv, r + 127); else e.State++;
  e.Hp = Mix(e.Hp, r + 128) & 1023;
  if (Len(e) > 134f) { e.Vx = -e.Vx; r ^= 129; }
  e.Vy += e.Team == 2 ? 130f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 131) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -142f, 142f);
  if (e.State > 7) r += Pick(e.Inv, r + 133); else e.State++;
  e.Hp = Mix(e.Hp, r + 134) & 1023;
  if (Len(e) > 140f) { e.Vx = -e.Vx; r ^= 135; }
  e.Vy += e.Team == 0 ? 136f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 137) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -148f, 148f);
  if (e.State > 4) r += Pick(e.Inv, r + 139); else e.State++;
  e.Hp = Mix(e.Hp, r + 140) & 1023;
  if (Len(e) > 146f) { e.Vx = -e.Vx; r ^= 141; }
  e.Vy += e.Team == 2 ? 142f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 143) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -154f, 154f);
  if (e.State > 1) r += Pick(e.Inv, r + 145); else e.State++;
  e.Hp = Mix(e.Hp, r + 146) & 1023;
  if (Len(e) > 152f) { e.Vx = -e.Vx; r ^= 147; }
  e.Vy += e.Team == 0 ? 148f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 149) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -160f, 160f);
  if (e.State > 7) r += Pick(e.Inv, r + 151); else e.State++;
  e.Hp = Mix(e.Hp, r + 152) & 1023;
  if (Len(e) > 158f) { e.Vx = -e.Vx; r ^= 153; }
  e.Vy += e.Team == 2 ? 154f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 155) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -166f, 166f);
  if (e.State > 4) r += Pick(e.Inv, r + 157); else e.State++;
  e.Hp = Mix(e.Hp, r + 158) & 1023;
  if (Len(e) > 164f) { e.Vx = -e.Vx; r ^= 159; }
  e.Vy += e.Team == 0 ? 160f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 161) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -172f, 172f);
  if (e.State > 1) r += Pick(e.Inv, r + 163); else e.State++;
  e.Hp = Mix(e.Hp, r + 164) & 1023;
  if (Len(e) > 170f) { e.Vx = -e.Vx; r ^= 165; }
  e.Vy += e.Team == 2 ? 166f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 167) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -178f, 178f);
  if (e.State > 7) r += Pick(e.Inv, r + 169); else e.State++;
  e.Hp = Mix(e.Hp, r + 170) & 1023;
  if (Len(e) > 176f) { e.Vx = -e.Vx; r ^= 171; }
  e.Vy += e.Team == 0 ? 172f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 173) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -184f, 184f);
  if (e.State > 4) r += Pick(e.Inv, r + 175); else e.State++;
  e.Hp = Mix(e.Hp, r + 176) & 1023;
  if (Len(e) > 182f) { e.Vx = -e.Vx; r ^= 177; }
  e.Vy += e.Team == 2 ? 178f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 179) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -190f, 190f);
  if (e.State > 1) r += Pick(e.Inv, r + 181); else e.State++;
  e.Hp = Mix(e.Hp, r + 182) & 1023;
  if (Len(e) > 188f) { e.Vx = -e.Vx; r ^= 183; }
  e.Vy += e.Team == 0 ? 184f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 185) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -196f, 196f);
  if (e.State > 7) r += Pick(e.Inv, r + 187); else e.State++;
  e.Hp = Mix(e.Hp, r + 188) & 1023;
  if (Len(e) > 194f) { e.Vx = -e.Vx; r ^= 189; }
  e.Vy += e.Team == 2 ? 190f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 191) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -202f, 202f);
  if (e.State > 4) r += Pick(e.Inv, r + 193); else e.State++;
  e.Hp = Mix(e.Hp, r + 194) & 1023;
  if (Len(e) > 200f) { e.Vx = -e.Vx; r ^= 195; }
  e.Vy += e.Team == 0 ? 196f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 197) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -208f, 208f);
  if (e.State > 1) r += Pick(e.Inv, r + 199); else e.State++;
  e.Hp = Mix(e.Hp, r + 200) & 1023;
  if (Len(e) > 206f) { e.Vx = -e.Vx; r ^= 201; }
  e.Vy += e.Team == 2 ? 202f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 203) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -214f, 214f);
  if (e.State > 7) r += Pick(e.Inv, r + 205); else e.State++;
  e.Hp = Mix(e.Hp, r + 206) & 1023;
  if (Len(e) > 212f) { e.Vx = -e.Vx; r ^= 207; }
  e.Vy += e.Team == 0 ? 208f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 209) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -220f, 220f);
  if (e.State > 4) r += Pick(e.Inv, r + 211); else e.State++;
  e.Hp = Mix(e.Hp, r + 212) & 1023;
  if (Len(e) > 218f) { e.Vx = -e.Vx; r ^= 213; }
  e.Vy += e.Team == 2 ? 214f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 215) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -226f, 226f);
  if (e.State > 1) r += Pick(e.Inv, r + 217); else e.State++;
  e.Hp = Mix(e.Hp, r + 218) & 1023;
  if (Len(e) > 224f) { e.Vx = -e.Vx; r ^= 219; }
  e.Vy += e.Team == 0 ? 220f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 221) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -232f, 232f);
  if (e.State > 7) r += Pick(e.Inv, r + 223); else e.State++;
  e.Hp = Mix(e.Hp, r + 224) & 1023;
  if (Len(e) > 230f) { e.Vx = -e.Vx; r ^= 225; }
  e.Vy += e.Team == 2 ? 226f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 227) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -238f, 238f);
  if (e.State > 4) r += Pick(e.Inv, r + 229); else e.State++;
  e.Hp = Mix(e.Hp, r + 230) & 1023;
  if (Len(e) > 236f) { e.Vx = -e.Vx; r ^= 231; }
  e.Vy += e.Team == 0 ? 232f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 233) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -244f, 244f);
  if (e.State > 1) r += Pick(e.Inv, r + 235); else e.State++;
  e.Hp = Mix(e.Hp, r + 236) & 1023;
  if (Len(e) > 242f) { e.Vx = -e.Vx; r ^= 237; }
  e.Vy += e.Team == 2 ? 238f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 239) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -250f, 250f);
  if (e.State > 7) r += Pick(e.Inv, r + 241); else e.State++;
  e.Hp = Mix(e.Hp, r + 242) & 1023;
  if (Len(e) > 248f) { e.Vx = -e.Vx; r ^= 243; }
  e.Vy += e.Team == 0 ? 244f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 245) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -256f, 256f);
  if (e.State > 4) r += Pick(e.Inv, r + 247); else e.State++;
  e.Hp = Mix(e.Hp, r + 248) & 1023;
  if (Len(e) > 254f) { e.Vx = -e.Vx; r ^= 249; }
  e.Vy += e.Team == 2 ? 250f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 251) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -262f, 262f);
  if (e.State > 1) r += Pick(e.Inv, r + 253); else e.State++;
  e.Hp = Mix(e.Hp, r + 254) & 1023;
  if (Len(e) > 260f) { e.Vx = -e.Vx; r ^= 255; }
  e.Vy += e.Team == 0 ? 256f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 257) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -268f, 268f);
  if (e.State > 7) r += Pick(e.Inv, r + 259); else e.State++;
  e.Hp = Mix(e.Hp, r + 260) & 1023;
  if (Len(e) > 266f) { e.Vx = -e.Vx; r ^= 261; }
  e.Vy += e.Team == 2 ? 262f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 263) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -274f, 274f);
  if (e.State > 4) r += Pick(e.Inv, r + 265); else e.State++;
  e.Hp = Mix(e.Hp, r + 266) & 1023;
  if (Len(e) > 272f) { e.Vx = -e.Vx; r ^= 267; }
  e.Vy += e.Team == 0 ? 268f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 269) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -280f, 280f);
  if (e.State > 1) r += Pick(e.Inv, r + 271); else e.State++;
  e.Hp = Mix(e.Hp, r + 272) & 1023;
  if (Len(e) > 278f) { e.Vx = -e.Vx; r ^= 273; }
  e.Vy += e.Team == 2 ? 274f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 275) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -286f, 286f);
  if (e.State > 7) r += Pick(e.Inv, r + 277); else e.State++;
  e.Hp = Mix(e.Hp, r + 278) & 1023;
  if (Len(e) > 284f) { e.Vx = -e.Vx; r ^= 279; }
  e.Vy += e.Team == 0 ? 280f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 281) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -292f, 292f);
  if (e.State > 4) r += Pick(e.Inv, r + 283); else e.State++;
  e.Hp = Mix(e.Hp, r + 284) & 1023;
  if (Len(e) > 290f) { e.Vx = -e.Vx; r ^= 285; }
  e.Vy += e.Team == 2 ? 286f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 287) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -298f, 298f);
  if (e.State > 1) r += Pick(e.Inv, r + 289); else e.State++;
  e.Hp = Mix(e.Hp, r + 290) & 1023;
  if (Len(e) > 296f) { e.Vx = -e.Vx; r ^= 291; }
  e.Vy += e.Team == 0 ? 292f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 293) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -304f, 304f);
  if (e.State > 7) r += Pick(e.Inv, r + 295); else e.State++;
  e.Hp = Mix(e.Hp, r + 296) & 1023;
  if (Len(e) > 302f) { e.Vx = -e.Vx; r ^= 297; }
  e.Vy += e.Team == 2 ? 298f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 299) & 7] = Mix(r, e.Hp);
  } return r; }
 public static int S300_1(Ent[] es, float dt) { int r = 1; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (e.State > 0) r += Pick(e.Inv, r + 0); else e.State++;
  e.Hp = Mix(e.Hp, r + 1) & 1023;
  if (Len(e) > 7f) { e.Vx = -e.Vx; r ^= 2; }
  e.Vy += e.Team == 3 ? 3f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 4) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -15f, 15f);
  if (e.State > 6) r += Pick(e.Inv, r + 6); else e.State++;
  e.Hp = Mix(e.Hp, r + 7) & 1023;
  if (Len(e) > 13f) { e.Vx = -e.Vx; r ^= 8; }
  e.Vy += e.Team == 1 ? 9f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 10) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -21f, 21f);
  if (e.State > 3) r += Pick(e.Inv, r + 12); else e.State++;
  e.Hp = Mix(e.Hp, r + 13) & 1023;
  if (Len(e) > 19f) { e.Vx = -e.Vx; r ^= 14; }
  e.Vy += e.Team == 3 ? 15f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 16) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -27f, 27f);
  if (e.State > 0) r += Pick(e.Inv, r + 18); else e.State++;
  e.Hp = Mix(e.Hp, r + 19) & 1023;
  if (Len(e) > 25f) { e.Vx = -e.Vx; r ^= 20; }
  e.Vy += e.Team == 1 ? 21f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 22) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -33f, 33f);
  if (e.State > 6) r += Pick(e.Inv, r + 24); else e.State++;
  e.Hp = Mix(e.Hp, r + 25) & 1023;
  if (Len(e) > 31f) { e.Vx = -e.Vx; r ^= 26; }
  e.Vy += e.Team == 3 ? 27f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 28) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -39f, 39f);
  if (e.State > 3) r += Pick(e.Inv, r + 30); else e.State++;
  e.Hp = Mix(e.Hp, r + 31) & 1023;
  if (Len(e) > 37f) { e.Vx = -e.Vx; r ^= 32; }
  e.Vy += e.Team == 1 ? 33f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 34) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -45f, 45f);
  if (e.State > 0) r += Pick(e.Inv, r + 36); else e.State++;
  e.Hp = Mix(e.Hp, r + 37) & 1023;
  if (Len(e) > 43f) { e.Vx = -e.Vx; r ^= 38; }
  e.Vy += e.Team == 3 ? 39f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 40) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -51f, 51f);
  if (e.State > 6) r += Pick(e.Inv, r + 42); else e.State++;
  e.Hp = Mix(e.Hp, r + 43) & 1023;
  if (Len(e) > 49f) { e.Vx = -e.Vx; r ^= 44; }
  e.Vy += e.Team == 1 ? 45f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 46) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -57f, 57f);
  if (e.State > 3) r += Pick(e.Inv, r + 48); else e.State++;
  e.Hp = Mix(e.Hp, r + 49) & 1023;
  if (Len(e) > 55f) { e.Vx = -e.Vx; r ^= 50; }
  e.Vy += e.Team == 3 ? 51f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 52) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -63f, 63f);
  if (e.State > 0) r += Pick(e.Inv, r + 54); else e.State++;
  e.Hp = Mix(e.Hp, r + 55) & 1023;
  if (Len(e) > 61f) { e.Vx = -e.Vx; r ^= 56; }
  e.Vy += e.Team == 1 ? 57f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 58) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -69f, 69f);
  if (e.State > 6) r += Pick(e.Inv, r + 60); else e.State++;
  e.Hp = Mix(e.Hp, r + 61) & 1023;
  if (Len(e) > 67f) { e.Vx = -e.Vx; r ^= 62; }
  e.Vy += e.Team == 3 ? 63f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 64) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -75f, 75f);
  if (e.State > 3) r += Pick(e.Inv, r + 66); else e.State++;
  e.Hp = Mix(e.Hp, r + 67) & 1023;
  if (Len(e) > 73f) { e.Vx = -e.Vx; r ^= 68; }
  e.Vy += e.Team == 1 ? 69f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 70) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -81f, 81f);
  if (e.State > 0) r += Pick(e.Inv, r + 72); else e.State++;
  e.Hp = Mix(e.Hp, r + 73) & 1023;
  if (Len(e) > 79f) { e.Vx = -e.Vx; r ^= 74; }
  e.Vy += e.Team == 3 ? 75f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 76) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -87f, 87f);
  if (e.State > 6) r += Pick(e.Inv, r + 78); else e.State++;
  e.Hp = Mix(e.Hp, r + 79) & 1023;
  if (Len(e) > 85f) { e.Vx = -e.Vx; r ^= 80; }
  e.Vy += e.Team == 1 ? 81f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 82) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -93f, 93f);
  if (e.State > 3) r += Pick(e.Inv, r + 84); else e.State++;
  e.Hp = Mix(e.Hp, r + 85) & 1023;
  if (Len(e) > 91f) { e.Vx = -e.Vx; r ^= 86; }
  e.Vy += e.Team == 3 ? 87f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 88) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -99f, 99f);
  if (e.State > 0) r += Pick(e.Inv, r + 90); else e.State++;
  e.Hp = Mix(e.Hp, r + 91) & 1023;
  if (Len(e) > 97f) { e.Vx = -e.Vx; r ^= 92; }
  e.Vy += e.Team == 1 ? 93f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 94) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -105f, 105f);
  if (e.State > 6) r += Pick(e.Inv, r + 96); else e.State++;
  e.Hp = Mix(e.Hp, r + 97) & 1023;
  if (Len(e) > 103f) { e.Vx = -e.Vx; r ^= 98; }
  e.Vy += e.Team == 3 ? 99f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 100) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -111f, 111f);
  if (e.State > 3) r += Pick(e.Inv, r + 102); else e.State++;
  e.Hp = Mix(e.Hp, r + 103) & 1023;
  if (Len(e) > 109f) { e.Vx = -e.Vx; r ^= 104; }
  e.Vy += e.Team == 1 ? 105f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 106) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -117f, 117f);
  if (e.State > 0) r += Pick(e.Inv, r + 108); else e.State++;
  e.Hp = Mix(e.Hp, r + 109) & 1023;
  if (Len(e) > 115f) { e.Vx = -e.Vx; r ^= 110; }
  e.Vy += e.Team == 3 ? 111f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 112) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -123f, 123f);
  if (e.State > 6) r += Pick(e.Inv, r + 114); else e.State++;
  e.Hp = Mix(e.Hp, r + 115) & 1023;
  if (Len(e) > 121f) { e.Vx = -e.Vx; r ^= 116; }
  e.Vy += e.Team == 1 ? 117f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 118) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -129f, 129f);
  if (e.State > 3) r += Pick(e.Inv, r + 120); else e.State++;
  e.Hp = Mix(e.Hp, r + 121) & 1023;
  if (Len(e) > 127f) { e.Vx = -e.Vx; r ^= 122; }
  e.Vy += e.Team == 3 ? 123f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 124) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -135f, 135f);
  if (e.State > 0) r += Pick(e.Inv, r + 126); else e.State++;
  e.Hp = Mix(e.Hp, r + 127) & 1023;
  if (Len(e) > 133f) { e.Vx = -e.Vx; r ^= 128; }
  e.Vy += e.Team == 1 ? 129f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 130) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -141f, 141f);
  if (e.State > 6) r += Pick(e.Inv, r + 132); else e.State++;
  e.Hp = Mix(e.Hp, r + 133) & 1023;
  if (Len(e) > 139f) { e.Vx = -e.Vx; r ^= 134; }
  e.Vy += e.Team == 3 ? 135f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 136) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -147f, 147f);
  if (e.State > 3) r += Pick(e.Inv, r + 138); else e.State++;
  e.Hp = Mix(e.Hp, r + 139) & 1023;
  if (Len(e) > 145f) { e.Vx = -e.Vx; r ^= 140; }
  e.Vy += e.Team == 1 ? 141f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 142) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -153f, 153f);
  if (e.State > 0) r += Pick(e.Inv, r + 144); else e.State++;
  e.Hp = Mix(e.Hp, r + 145) & 1023;
  if (Len(e) > 151f) { e.Vx = -e.Vx; r ^= 146; }
  e.Vy += e.Team == 3 ? 147f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 148) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -159f, 159f);
  if (e.State > 6) r += Pick(e.Inv, r + 150); else e.State++;
  e.Hp = Mix(e.Hp, r + 151) & 1023;
  if (Len(e) > 157f) { e.Vx = -e.Vx; r ^= 152; }
  e.Vy += e.Team == 1 ? 153f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 154) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -165f, 165f);
  if (e.State > 3) r += Pick(e.Inv, r + 156); else e.State++;
  e.Hp = Mix(e.Hp, r + 157) & 1023;
  if (Len(e) > 163f) { e.Vx = -e.Vx; r ^= 158; }
  e.Vy += e.Team == 3 ? 159f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 160) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -171f, 171f);
  if (e.State > 0) r += Pick(e.Inv, r + 162); else e.State++;
  e.Hp = Mix(e.Hp, r + 163) & 1023;
  if (Len(e) > 169f) { e.Vx = -e.Vx; r ^= 164; }
  e.Vy += e.Team == 1 ? 165f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 166) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -177f, 177f);
  if (e.State > 6) r += Pick(e.Inv, r + 168); else e.State++;
  e.Hp = Mix(e.Hp, r + 169) & 1023;
  if (Len(e) > 175f) { e.Vx = -e.Vx; r ^= 170; }
  e.Vy += e.Team == 3 ? 171f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 172) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -183f, 183f);
  if (e.State > 3) r += Pick(e.Inv, r + 174); else e.State++;
  e.Hp = Mix(e.Hp, r + 175) & 1023;
  if (Len(e) > 181f) { e.Vx = -e.Vx; r ^= 176; }
  e.Vy += e.Team == 1 ? 177f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 178) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -189f, 189f);
  if (e.State > 0) r += Pick(e.Inv, r + 180); else e.State++;
  e.Hp = Mix(e.Hp, r + 181) & 1023;
  if (Len(e) > 187f) { e.Vx = -e.Vx; r ^= 182; }
  e.Vy += e.Team == 3 ? 183f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 184) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -195f, 195f);
  if (e.State > 6) r += Pick(e.Inv, r + 186); else e.State++;
  e.Hp = Mix(e.Hp, r + 187) & 1023;
  if (Len(e) > 193f) { e.Vx = -e.Vx; r ^= 188; }
  e.Vy += e.Team == 1 ? 189f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 190) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -201f, 201f);
  if (e.State > 3) r += Pick(e.Inv, r + 192); else e.State++;
  e.Hp = Mix(e.Hp, r + 193) & 1023;
  if (Len(e) > 199f) { e.Vx = -e.Vx; r ^= 194; }
  e.Vy += e.Team == 3 ? 195f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 196) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -207f, 207f);
  if (e.State > 0) r += Pick(e.Inv, r + 198); else e.State++;
  e.Hp = Mix(e.Hp, r + 199) & 1023;
  if (Len(e) > 205f) { e.Vx = -e.Vx; r ^= 200; }
  e.Vy += e.Team == 1 ? 201f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 202) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -213f, 213f);
  if (e.State > 6) r += Pick(e.Inv, r + 204); else e.State++;
  e.Hp = Mix(e.Hp, r + 205) & 1023;
  if (Len(e) > 211f) { e.Vx = -e.Vx; r ^= 206; }
  e.Vy += e.Team == 3 ? 207f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 208) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -219f, 219f);
  if (e.State > 3) r += Pick(e.Inv, r + 210); else e.State++;
  e.Hp = Mix(e.Hp, r + 211) & 1023;
  if (Len(e) > 217f) { e.Vx = -e.Vx; r ^= 212; }
  e.Vy += e.Team == 1 ? 213f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 214) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -225f, 225f);
  if (e.State > 0) r += Pick(e.Inv, r + 216); else e.State++;
  e.Hp = Mix(e.Hp, r + 217) & 1023;
  if (Len(e) > 223f) { e.Vx = -e.Vx; r ^= 218; }
  e.Vy += e.Team == 3 ? 219f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 220) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -231f, 231f);
  if (e.State > 6) r += Pick(e.Inv, r + 222); else e.State++;
  e.Hp = Mix(e.Hp, r + 223) & 1023;
  if (Len(e) > 229f) { e.Vx = -e.Vx; r ^= 224; }
  e.Vy += e.Team == 1 ? 225f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 226) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -237f, 237f);
  if (e.State > 3) r += Pick(e.Inv, r + 228); else e.State++;
  e.Hp = Mix(e.Hp, r + 229) & 1023;
  if (Len(e) > 235f) { e.Vx = -e.Vx; r ^= 230; }
  e.Vy += e.Team == 3 ? 231f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 232) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -243f, 243f);
  if (e.State > 0) r += Pick(e.Inv, r + 234); else e.State++;
  e.Hp = Mix(e.Hp, r + 235) & 1023;
  if (Len(e) > 241f) { e.Vx = -e.Vx; r ^= 236; }
  e.Vy += e.Team == 1 ? 237f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 238) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -249f, 249f);
  if (e.State > 6) r += Pick(e.Inv, r + 240); else e.State++;
  e.Hp = Mix(e.Hp, r + 241) & 1023;
  if (Len(e) > 247f) { e.Vx = -e.Vx; r ^= 242; }
  e.Vy += e.Team == 3 ? 243f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 244) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -255f, 255f);
  if (e.State > 3) r += Pick(e.Inv, r + 246); else e.State++;
  e.Hp = Mix(e.Hp, r + 247) & 1023;
  if (Len(e) > 253f) { e.Vx = -e.Vx; r ^= 248; }
  e.Vy += e.Team == 1 ? 249f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 250) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -261f, 261f);
  if (e.State > 0) r += Pick(e.Inv, r + 252); else e.State++;
  e.Hp = Mix(e.Hp, r + 253) & 1023;
  if (Len(e) > 259f) { e.Vx = -e.Vx; r ^= 254; }
  e.Vy += e.Team == 3 ? 255f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 256) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -267f, 267f);
  if (e.State > 6) r += Pick(e.Inv, r + 258); else e.State++;
  e.Hp = Mix(e.Hp, r + 259) & 1023;
  if (Len(e) > 265f) { e.Vx = -e.Vx; r ^= 260; }
  e.Vy += e.Team == 1 ? 261f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 262) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -273f, 273f);
  if (e.State > 3) r += Pick(e.Inv, r + 264); else e.State++;
  e.Hp = Mix(e.Hp, r + 265) & 1023;
  if (Len(e) > 271f) { e.Vx = -e.Vx; r ^= 266; }
  e.Vy += e.Team == 3 ? 267f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 268) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -279f, 279f);
  if (e.State > 0) r += Pick(e.Inv, r + 270); else e.State++;
  e.Hp = Mix(e.Hp, r + 271) & 1023;
  if (Len(e) > 277f) { e.Vx = -e.Vx; r ^= 272; }
  e.Vy += e.Team == 1 ? 273f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 274) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -285f, 285f);
  if (e.State > 6) r += Pick(e.Inv, r + 276); else e.State++;
  e.Hp = Mix(e.Hp, r + 277) & 1023;
  if (Len(e) > 283f) { e.Vx = -e.Vx; r ^= 278; }
  e.Vy += e.Team == 3 ? 279f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 280) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -291f, 291f);
  if (e.State > 3) r += Pick(e.Inv, r + 282); else e.State++;
  e.Hp = Mix(e.Hp, r + 283) & 1023;
  if (Len(e) > 289f) { e.Vx = -e.Vx; r ^= 284; }
  e.Vy += e.Team == 1 ? 285f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 286) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -297f, 297f);
  if (e.State > 0) r += Pick(e.Inv, r + 288); else e.State++;
  e.Hp = Mix(e.Hp, r + 289) & 1023;
  if (Len(e) > 295f) { e.Vx = -e.Vx; r ^= 290; }
  e.Vy += e.Team == 3 ? 291f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 292) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -303f, 303f);
  if (e.State > 6) r += Pick(e.Inv, r + 294); else e.State++;
  e.Hp = Mix(e.Hp, r + 295) & 1023;
  if (Len(e) > 301f) { e.Vx = -e.Vx; r ^= 296; }
  e.Vy += e.Team == 1 ? 297f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 298) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -309f, 309f);
  } return r; }
 public static int S300_2(Ent[] es, float dt) { int r = 2; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  e.Hp = Mix(e.Hp, r + 0) & 1023;
  if (Len(e) > 6f) { e.Vx = -e.Vx; r ^= 1; }
  e.Vy += e.Team == 2 ? 2f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 3) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -14f, 14f);
  if (e.State > 5) r += Pick(e.Inv, r + 5); else e.State++;
  e.Hp = Mix(e.Hp, r + 6) & 1023;
  if (Len(e) > 12f) { e.Vx = -e.Vx; r ^= 7; }
  e.Vy += e.Team == 0 ? 8f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 9) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -20f, 20f);
  if (e.State > 2) r += Pick(e.Inv, r + 11); else e.State++;
  e.Hp = Mix(e.Hp, r + 12) & 1023;
  if (Len(e) > 18f) { e.Vx = -e.Vx; r ^= 13; }
  e.Vy += e.Team == 2 ? 14f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 15) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -26f, 26f);
  if (e.State > 8) r += Pick(e.Inv, r + 17); else e.State++;
  e.Hp = Mix(e.Hp, r + 18) & 1023;
  if (Len(e) > 24f) { e.Vx = -e.Vx; r ^= 19; }
  e.Vy += e.Team == 0 ? 20f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 21) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -32f, 32f);
  if (e.State > 5) r += Pick(e.Inv, r + 23); else e.State++;
  e.Hp = Mix(e.Hp, r + 24) & 1023;
  if (Len(e) > 30f) { e.Vx = -e.Vx; r ^= 25; }
  e.Vy += e.Team == 2 ? 26f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 27) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -38f, 38f);
  if (e.State > 2) r += Pick(e.Inv, r + 29); else e.State++;
  e.Hp = Mix(e.Hp, r + 30) & 1023;
  if (Len(e) > 36f) { e.Vx = -e.Vx; r ^= 31; }
  e.Vy += e.Team == 0 ? 32f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 33) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -44f, 44f);
  if (e.State > 8) r += Pick(e.Inv, r + 35); else e.State++;
  e.Hp = Mix(e.Hp, r + 36) & 1023;
  if (Len(e) > 42f) { e.Vx = -e.Vx; r ^= 37; }
  e.Vy += e.Team == 2 ? 38f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 39) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -50f, 50f);
  if (e.State > 5) r += Pick(e.Inv, r + 41); else e.State++;
  e.Hp = Mix(e.Hp, r + 42) & 1023;
  if (Len(e) > 48f) { e.Vx = -e.Vx; r ^= 43; }
  e.Vy += e.Team == 0 ? 44f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 45) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -56f, 56f);
  if (e.State > 2) r += Pick(e.Inv, r + 47); else e.State++;
  e.Hp = Mix(e.Hp, r + 48) & 1023;
  if (Len(e) > 54f) { e.Vx = -e.Vx; r ^= 49; }
  e.Vy += e.Team == 2 ? 50f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 51) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -62f, 62f);
  if (e.State > 8) r += Pick(e.Inv, r + 53); else e.State++;
  e.Hp = Mix(e.Hp, r + 54) & 1023;
  if (Len(e) > 60f) { e.Vx = -e.Vx; r ^= 55; }
  e.Vy += e.Team == 0 ? 56f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 57) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -68f, 68f);
  if (e.State > 5) r += Pick(e.Inv, r + 59); else e.State++;
  e.Hp = Mix(e.Hp, r + 60) & 1023;
  if (Len(e) > 66f) { e.Vx = -e.Vx; r ^= 61; }
  e.Vy += e.Team == 2 ? 62f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 63) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -74f, 74f);
  if (e.State > 2) r += Pick(e.Inv, r + 65); else e.State++;
  e.Hp = Mix(e.Hp, r + 66) & 1023;
  if (Len(e) > 72f) { e.Vx = -e.Vx; r ^= 67; }
  e.Vy += e.Team == 0 ? 68f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 69) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -80f, 80f);
  if (e.State > 8) r += Pick(e.Inv, r + 71); else e.State++;
  e.Hp = Mix(e.Hp, r + 72) & 1023;
  if (Len(e) > 78f) { e.Vx = -e.Vx; r ^= 73; }
  e.Vy += e.Team == 2 ? 74f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 75) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -86f, 86f);
  if (e.State > 5) r += Pick(e.Inv, r + 77); else e.State++;
  e.Hp = Mix(e.Hp, r + 78) & 1023;
  if (Len(e) > 84f) { e.Vx = -e.Vx; r ^= 79; }
  e.Vy += e.Team == 0 ? 80f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 81) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -92f, 92f);
  if (e.State > 2) r += Pick(e.Inv, r + 83); else e.State++;
  e.Hp = Mix(e.Hp, r + 84) & 1023;
  if (Len(e) > 90f) { e.Vx = -e.Vx; r ^= 85; }
  e.Vy += e.Team == 2 ? 86f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 87) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -98f, 98f);
  if (e.State > 8) r += Pick(e.Inv, r + 89); else e.State++;
  e.Hp = Mix(e.Hp, r + 90) & 1023;
  if (Len(e) > 96f) { e.Vx = -e.Vx; r ^= 91; }
  e.Vy += e.Team == 0 ? 92f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 93) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -104f, 104f);
  if (e.State > 5) r += Pick(e.Inv, r + 95); else e.State++;
  e.Hp = Mix(e.Hp, r + 96) & 1023;
  if (Len(e) > 102f) { e.Vx = -e.Vx; r ^= 97; }
  e.Vy += e.Team == 2 ? 98f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 99) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -110f, 110f);
  if (e.State > 2) r += Pick(e.Inv, r + 101); else e.State++;
  e.Hp = Mix(e.Hp, r + 102) & 1023;
  if (Len(e) > 108f) { e.Vx = -e.Vx; r ^= 103; }
  e.Vy += e.Team == 0 ? 104f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 105) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -116f, 116f);
  if (e.State > 8) r += Pick(e.Inv, r + 107); else e.State++;
  e.Hp = Mix(e.Hp, r + 108) & 1023;
  if (Len(e) > 114f) { e.Vx = -e.Vx; r ^= 109; }
  e.Vy += e.Team == 2 ? 110f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 111) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -122f, 122f);
  if (e.State > 5) r += Pick(e.Inv, r + 113); else e.State++;
  e.Hp = Mix(e.Hp, r + 114) & 1023;
  if (Len(e) > 120f) { e.Vx = -e.Vx; r ^= 115; }
  e.Vy += e.Team == 0 ? 116f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 117) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -128f, 128f);
  if (e.State > 2) r += Pick(e.Inv, r + 119); else e.State++;
  e.Hp = Mix(e.Hp, r + 120) & 1023;
  if (Len(e) > 126f) { e.Vx = -e.Vx; r ^= 121; }
  e.Vy += e.Team == 2 ? 122f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 123) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -134f, 134f);
  if (e.State > 8) r += Pick(e.Inv, r + 125); else e.State++;
  e.Hp = Mix(e.Hp, r + 126) & 1023;
  if (Len(e) > 132f) { e.Vx = -e.Vx; r ^= 127; }
  e.Vy += e.Team == 0 ? 128f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 129) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -140f, 140f);
  if (e.State > 5) r += Pick(e.Inv, r + 131); else e.State++;
  e.Hp = Mix(e.Hp, r + 132) & 1023;
  if (Len(e) > 138f) { e.Vx = -e.Vx; r ^= 133; }
  e.Vy += e.Team == 2 ? 134f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 135) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -146f, 146f);
  if (e.State > 2) r += Pick(e.Inv, r + 137); else e.State++;
  e.Hp = Mix(e.Hp, r + 138) & 1023;
  if (Len(e) > 144f) { e.Vx = -e.Vx; r ^= 139; }
  e.Vy += e.Team == 0 ? 140f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 141) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -152f, 152f);
  if (e.State > 8) r += Pick(e.Inv, r + 143); else e.State++;
  e.Hp = Mix(e.Hp, r + 144) & 1023;
  if (Len(e) > 150f) { e.Vx = -e.Vx; r ^= 145; }
  e.Vy += e.Team == 2 ? 146f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 147) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -158f, 158f);
  if (e.State > 5) r += Pick(e.Inv, r + 149); else e.State++;
  e.Hp = Mix(e.Hp, r + 150) & 1023;
  if (Len(e) > 156f) { e.Vx = -e.Vx; r ^= 151; }
  e.Vy += e.Team == 0 ? 152f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 153) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -164f, 164f);
  if (e.State > 2) r += Pick(e.Inv, r + 155); else e.State++;
  e.Hp = Mix(e.Hp, r + 156) & 1023;
  if (Len(e) > 162f) { e.Vx = -e.Vx; r ^= 157; }
  e.Vy += e.Team == 2 ? 158f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 159) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -170f, 170f);
  if (e.State > 8) r += Pick(e.Inv, r + 161); else e.State++;
  e.Hp = Mix(e.Hp, r + 162) & 1023;
  if (Len(e) > 168f) { e.Vx = -e.Vx; r ^= 163; }
  e.Vy += e.Team == 0 ? 164f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 165) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -176f, 176f);
  if (e.State > 5) r += Pick(e.Inv, r + 167); else e.State++;
  e.Hp = Mix(e.Hp, r + 168) & 1023;
  if (Len(e) > 174f) { e.Vx = -e.Vx; r ^= 169; }
  e.Vy += e.Team == 2 ? 170f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 171) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -182f, 182f);
  if (e.State > 2) r += Pick(e.Inv, r + 173); else e.State++;
  e.Hp = Mix(e.Hp, r + 174) & 1023;
  if (Len(e) > 180f) { e.Vx = -e.Vx; r ^= 175; }
  e.Vy += e.Team == 0 ? 176f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 177) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -188f, 188f);
  if (e.State > 8) r += Pick(e.Inv, r + 179); else e.State++;
  e.Hp = Mix(e.Hp, r + 180) & 1023;
  if (Len(e) > 186f) { e.Vx = -e.Vx; r ^= 181; }
  e.Vy += e.Team == 2 ? 182f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 183) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -194f, 194f);
  if (e.State > 5) r += Pick(e.Inv, r + 185); else e.State++;
  e.Hp = Mix(e.Hp, r + 186) & 1023;
  if (Len(e) > 192f) { e.Vx = -e.Vx; r ^= 187; }
  e.Vy += e.Team == 0 ? 188f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 189) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -200f, 200f);
  if (e.State > 2) r += Pick(e.Inv, r + 191); else e.State++;
  e.Hp = Mix(e.Hp, r + 192) & 1023;
  if (Len(e) > 198f) { e.Vx = -e.Vx; r ^= 193; }
  e.Vy += e.Team == 2 ? 194f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 195) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -206f, 206f);
  if (e.State > 8) r += Pick(e.Inv, r + 197); else e.State++;
  e.Hp = Mix(e.Hp, r + 198) & 1023;
  if (Len(e) > 204f) { e.Vx = -e.Vx; r ^= 199; }
  e.Vy += e.Team == 0 ? 200f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 201) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -212f, 212f);
  if (e.State > 5) r += Pick(e.Inv, r + 203); else e.State++;
  e.Hp = Mix(e.Hp, r + 204) & 1023;
  if (Len(e) > 210f) { e.Vx = -e.Vx; r ^= 205; }
  e.Vy += e.Team == 2 ? 206f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 207) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -218f, 218f);
  if (e.State > 2) r += Pick(e.Inv, r + 209); else e.State++;
  e.Hp = Mix(e.Hp, r + 210) & 1023;
  if (Len(e) > 216f) { e.Vx = -e.Vx; r ^= 211; }
  e.Vy += e.Team == 0 ? 212f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 213) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -224f, 224f);
  if (e.State > 8) r += Pick(e.Inv, r + 215); else e.State++;
  e.Hp = Mix(e.Hp, r + 216) & 1023;
  if (Len(e) > 222f) { e.Vx = -e.Vx; r ^= 217; }
  e.Vy += e.Team == 2 ? 218f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 219) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -230f, 230f);
  if (e.State > 5) r += Pick(e.Inv, r + 221); else e.State++;
  e.Hp = Mix(e.Hp, r + 222) & 1023;
  if (Len(e) > 228f) { e.Vx = -e.Vx; r ^= 223; }
  e.Vy += e.Team == 0 ? 224f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 225) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -236f, 236f);
  if (e.State > 2) r += Pick(e.Inv, r + 227); else e.State++;
  e.Hp = Mix(e.Hp, r + 228) & 1023;
  if (Len(e) > 234f) { e.Vx = -e.Vx; r ^= 229; }
  e.Vy += e.Team == 2 ? 230f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 231) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -242f, 242f);
  if (e.State > 8) r += Pick(e.Inv, r + 233); else e.State++;
  e.Hp = Mix(e.Hp, r + 234) & 1023;
  if (Len(e) > 240f) { e.Vx = -e.Vx; r ^= 235; }
  e.Vy += e.Team == 0 ? 236f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 237) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -248f, 248f);
  if (e.State > 5) r += Pick(e.Inv, r + 239); else e.State++;
  e.Hp = Mix(e.Hp, r + 240) & 1023;
  if (Len(e) > 246f) { e.Vx = -e.Vx; r ^= 241; }
  e.Vy += e.Team == 2 ? 242f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 243) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -254f, 254f);
  if (e.State > 2) r += Pick(e.Inv, r + 245); else e.State++;
  e.Hp = Mix(e.Hp, r + 246) & 1023;
  if (Len(e) > 252f) { e.Vx = -e.Vx; r ^= 247; }
  e.Vy += e.Team == 0 ? 248f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 249) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -260f, 260f);
  if (e.State > 8) r += Pick(e.Inv, r + 251); else e.State++;
  e.Hp = Mix(e.Hp, r + 252) & 1023;
  if (Len(e) > 258f) { e.Vx = -e.Vx; r ^= 253; }
  e.Vy += e.Team == 2 ? 254f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 255) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -266f, 266f);
  if (e.State > 5) r += Pick(e.Inv, r + 257); else e.State++;
  e.Hp = Mix(e.Hp, r + 258) & 1023;
  if (Len(e) > 264f) { e.Vx = -e.Vx; r ^= 259; }
  e.Vy += e.Team == 0 ? 260f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 261) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -272f, 272f);
  if (e.State > 2) r += Pick(e.Inv, r + 263); else e.State++;
  e.Hp = Mix(e.Hp, r + 264) & 1023;
  if (Len(e) > 270f) { e.Vx = -e.Vx; r ^= 265; }
  e.Vy += e.Team == 2 ? 266f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 267) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -278f, 278f);
  if (e.State > 8) r += Pick(e.Inv, r + 269); else e.State++;
  e.Hp = Mix(e.Hp, r + 270) & 1023;
  if (Len(e) > 276f) { e.Vx = -e.Vx; r ^= 271; }
  e.Vy += e.Team == 0 ? 272f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 273) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -284f, 284f);
  if (e.State > 5) r += Pick(e.Inv, r + 275); else e.State++;
  e.Hp = Mix(e.Hp, r + 276) & 1023;
  if (Len(e) > 282f) { e.Vx = -e.Vx; r ^= 277; }
  e.Vy += e.Team == 2 ? 278f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 279) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -290f, 290f);
  if (e.State > 2) r += Pick(e.Inv, r + 281); else e.State++;
  e.Hp = Mix(e.Hp, r + 282) & 1023;
  if (Len(e) > 288f) { e.Vx = -e.Vx; r ^= 283; }
  e.Vy += e.Team == 0 ? 284f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 285) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -296f, 296f);
  if (e.State > 8) r += Pick(e.Inv, r + 287); else e.State++;
  e.Hp = Mix(e.Hp, r + 288) & 1023;
  if (Len(e) > 294f) { e.Vx = -e.Vx; r ^= 289; }
  e.Vy += e.Team == 2 ? 290f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 291) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -302f, 302f);
  if (e.State > 5) r += Pick(e.Inv, r + 293); else e.State++;
  e.Hp = Mix(e.Hp, r + 294) & 1023;
  if (Len(e) > 300f) { e.Vx = -e.Vx; r ^= 295; }
  e.Vy += e.Team == 0 ? 296f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 297) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -308f, 308f);
  if (e.State > 2) r += Pick(e.Inv, r + 299); else e.State++;
  } return r; }
 public static int S300_3(Ent[] es, float dt) { int r = 3; for (int i = 0; i < es.Length; i++) { ref Ent e = ref es[i];
  if (Len(e) > 5f) { e.Vx = -e.Vx; r ^= 0; }
  e.Vy += e.Team == 1 ? 1f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 2) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -13f, 13f);
  if (e.State > 4) r += Pick(e.Inv, r + 4); else e.State++;
  e.Hp = Mix(e.Hp, r + 5) & 1023;
  if (Len(e) > 11f) { e.Vx = -e.Vx; r ^= 6; }
  e.Vy += e.Team == 3 ? 7f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 8) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -19f, 19f);
  if (e.State > 1) r += Pick(e.Inv, r + 10); else e.State++;
  e.Hp = Mix(e.Hp, r + 11) & 1023;
  if (Len(e) > 17f) { e.Vx = -e.Vx; r ^= 12; }
  e.Vy += e.Team == 1 ? 13f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 14) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -25f, 25f);
  if (e.State > 7) r += Pick(e.Inv, r + 16); else e.State++;
  e.Hp = Mix(e.Hp, r + 17) & 1023;
  if (Len(e) > 23f) { e.Vx = -e.Vx; r ^= 18; }
  e.Vy += e.Team == 3 ? 19f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 20) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -31f, 31f);
  if (e.State > 4) r += Pick(e.Inv, r + 22); else e.State++;
  e.Hp = Mix(e.Hp, r + 23) & 1023;
  if (Len(e) > 29f) { e.Vx = -e.Vx; r ^= 24; }
  e.Vy += e.Team == 1 ? 25f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 26) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -37f, 37f);
  if (e.State > 1) r += Pick(e.Inv, r + 28); else e.State++;
  e.Hp = Mix(e.Hp, r + 29) & 1023;
  if (Len(e) > 35f) { e.Vx = -e.Vx; r ^= 30; }
  e.Vy += e.Team == 3 ? 31f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 32) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -43f, 43f);
  if (e.State > 7) r += Pick(e.Inv, r + 34); else e.State++;
  e.Hp = Mix(e.Hp, r + 35) & 1023;
  if (Len(e) > 41f) { e.Vx = -e.Vx; r ^= 36; }
  e.Vy += e.Team == 1 ? 37f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 38) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -49f, 49f);
  if (e.State > 4) r += Pick(e.Inv, r + 40); else e.State++;
  e.Hp = Mix(e.Hp, r + 41) & 1023;
  if (Len(e) > 47f) { e.Vx = -e.Vx; r ^= 42; }
  e.Vy += e.Team == 3 ? 43f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 44) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -55f, 55f);
  if (e.State > 1) r += Pick(e.Inv, r + 46); else e.State++;
  e.Hp = Mix(e.Hp, r + 47) & 1023;
  if (Len(e) > 53f) { e.Vx = -e.Vx; r ^= 48; }
  e.Vy += e.Team == 1 ? 49f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 50) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -61f, 61f);
  if (e.State > 7) r += Pick(e.Inv, r + 52); else e.State++;
  e.Hp = Mix(e.Hp, r + 53) & 1023;
  if (Len(e) > 59f) { e.Vx = -e.Vx; r ^= 54; }
  e.Vy += e.Team == 3 ? 55f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 56) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -67f, 67f);
  if (e.State > 4) r += Pick(e.Inv, r + 58); else e.State++;
  e.Hp = Mix(e.Hp, r + 59) & 1023;
  if (Len(e) > 65f) { e.Vx = -e.Vx; r ^= 60; }
  e.Vy += e.Team == 1 ? 61f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 62) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -73f, 73f);
  if (e.State > 1) r += Pick(e.Inv, r + 64); else e.State++;
  e.Hp = Mix(e.Hp, r + 65) & 1023;
  if (Len(e) > 71f) { e.Vx = -e.Vx; r ^= 66; }
  e.Vy += e.Team == 3 ? 67f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 68) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -79f, 79f);
  if (e.State > 7) r += Pick(e.Inv, r + 70); else e.State++;
  e.Hp = Mix(e.Hp, r + 71) & 1023;
  if (Len(e) > 77f) { e.Vx = -e.Vx; r ^= 72; }
  e.Vy += e.Team == 1 ? 73f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 74) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -85f, 85f);
  if (e.State > 4) r += Pick(e.Inv, r + 76); else e.State++;
  e.Hp = Mix(e.Hp, r + 77) & 1023;
  if (Len(e) > 83f) { e.Vx = -e.Vx; r ^= 78; }
  e.Vy += e.Team == 3 ? 79f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 80) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -91f, 91f);
  if (e.State > 1) r += Pick(e.Inv, r + 82); else e.State++;
  e.Hp = Mix(e.Hp, r + 83) & 1023;
  if (Len(e) > 89f) { e.Vx = -e.Vx; r ^= 84; }
  e.Vy += e.Team == 1 ? 85f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 86) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -97f, 97f);
  if (e.State > 7) r += Pick(e.Inv, r + 88); else e.State++;
  e.Hp = Mix(e.Hp, r + 89) & 1023;
  if (Len(e) > 95f) { e.Vx = -e.Vx; r ^= 90; }
  e.Vy += e.Team == 3 ? 91f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 92) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -103f, 103f);
  if (e.State > 4) r += Pick(e.Inv, r + 94); else e.State++;
  e.Hp = Mix(e.Hp, r + 95) & 1023;
  if (Len(e) > 101f) { e.Vx = -e.Vx; r ^= 96; }
  e.Vy += e.Team == 1 ? 97f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 98) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -109f, 109f);
  if (e.State > 1) r += Pick(e.Inv, r + 100); else e.State++;
  e.Hp = Mix(e.Hp, r + 101) & 1023;
  if (Len(e) > 107f) { e.Vx = -e.Vx; r ^= 102; }
  e.Vy += e.Team == 3 ? 103f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 104) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -115f, 115f);
  if (e.State > 7) r += Pick(e.Inv, r + 106); else e.State++;
  e.Hp = Mix(e.Hp, r + 107) & 1023;
  if (Len(e) > 113f) { e.Vx = -e.Vx; r ^= 108; }
  e.Vy += e.Team == 1 ? 109f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 110) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -121f, 121f);
  if (e.State > 4) r += Pick(e.Inv, r + 112); else e.State++;
  e.Hp = Mix(e.Hp, r + 113) & 1023;
  if (Len(e) > 119f) { e.Vx = -e.Vx; r ^= 114; }
  e.Vy += e.Team == 3 ? 115f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 116) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -127f, 127f);
  if (e.State > 1) r += Pick(e.Inv, r + 118); else e.State++;
  e.Hp = Mix(e.Hp, r + 119) & 1023;
  if (Len(e) > 125f) { e.Vx = -e.Vx; r ^= 120; }
  e.Vy += e.Team == 1 ? 121f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 122) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -133f, 133f);
  if (e.State > 7) r += Pick(e.Inv, r + 124); else e.State++;
  e.Hp = Mix(e.Hp, r + 125) & 1023;
  if (Len(e) > 131f) { e.Vx = -e.Vx; r ^= 126; }
  e.Vy += e.Team == 3 ? 127f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 128) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -139f, 139f);
  if (e.State > 4) r += Pick(e.Inv, r + 130); else e.State++;
  e.Hp = Mix(e.Hp, r + 131) & 1023;
  if (Len(e) > 137f) { e.Vx = -e.Vx; r ^= 132; }
  e.Vy += e.Team == 1 ? 133f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 134) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -145f, 145f);
  if (e.State > 1) r += Pick(e.Inv, r + 136); else e.State++;
  e.Hp = Mix(e.Hp, r + 137) & 1023;
  if (Len(e) > 143f) { e.Vx = -e.Vx; r ^= 138; }
  e.Vy += e.Team == 3 ? 139f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 140) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -151f, 151f);
  if (e.State > 7) r += Pick(e.Inv, r + 142); else e.State++;
  e.Hp = Mix(e.Hp, r + 143) & 1023;
  if (Len(e) > 149f) { e.Vx = -e.Vx; r ^= 144; }
  e.Vy += e.Team == 1 ? 145f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 146) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -157f, 157f);
  if (e.State > 4) r += Pick(e.Inv, r + 148); else e.State++;
  e.Hp = Mix(e.Hp, r + 149) & 1023;
  if (Len(e) > 155f) { e.Vx = -e.Vx; r ^= 150; }
  e.Vy += e.Team == 3 ? 151f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 152) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -163f, 163f);
  if (e.State > 1) r += Pick(e.Inv, r + 154); else e.State++;
  e.Hp = Mix(e.Hp, r + 155) & 1023;
  if (Len(e) > 161f) { e.Vx = -e.Vx; r ^= 156; }
  e.Vy += e.Team == 1 ? 157f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 158) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -169f, 169f);
  if (e.State > 7) r += Pick(e.Inv, r + 160); else e.State++;
  e.Hp = Mix(e.Hp, r + 161) & 1023;
  if (Len(e) > 167f) { e.Vx = -e.Vx; r ^= 162; }
  e.Vy += e.Team == 3 ? 163f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 164) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -175f, 175f);
  if (e.State > 4) r += Pick(e.Inv, r + 166); else e.State++;
  e.Hp = Mix(e.Hp, r + 167) & 1023;
  if (Len(e) > 173f) { e.Vx = -e.Vx; r ^= 168; }
  e.Vy += e.Team == 1 ? 169f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 170) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -181f, 181f);
  if (e.State > 1) r += Pick(e.Inv, r + 172); else e.State++;
  e.Hp = Mix(e.Hp, r + 173) & 1023;
  if (Len(e) > 179f) { e.Vx = -e.Vx; r ^= 174; }
  e.Vy += e.Team == 3 ? 175f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 176) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -187f, 187f);
  if (e.State > 7) r += Pick(e.Inv, r + 178); else e.State++;
  e.Hp = Mix(e.Hp, r + 179) & 1023;
  if (Len(e) > 185f) { e.Vx = -e.Vx; r ^= 180; }
  e.Vy += e.Team == 1 ? 181f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 182) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -193f, 193f);
  if (e.State > 4) r += Pick(e.Inv, r + 184); else e.State++;
  e.Hp = Mix(e.Hp, r + 185) & 1023;
  if (Len(e) > 191f) { e.Vx = -e.Vx; r ^= 186; }
  e.Vy += e.Team == 3 ? 187f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 188) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -199f, 199f);
  if (e.State > 1) r += Pick(e.Inv, r + 190); else e.State++;
  e.Hp = Mix(e.Hp, r + 191) & 1023;
  if (Len(e) > 197f) { e.Vx = -e.Vx; r ^= 192; }
  e.Vy += e.Team == 1 ? 193f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 194) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -205f, 205f);
  if (e.State > 7) r += Pick(e.Inv, r + 196); else e.State++;
  e.Hp = Mix(e.Hp, r + 197) & 1023;
  if (Len(e) > 203f) { e.Vx = -e.Vx; r ^= 198; }
  e.Vy += e.Team == 3 ? 199f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 200) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -211f, 211f);
  if (e.State > 4) r += Pick(e.Inv, r + 202); else e.State++;
  e.Hp = Mix(e.Hp, r + 203) & 1023;
  if (Len(e) > 209f) { e.Vx = -e.Vx; r ^= 204; }
  e.Vy += e.Team == 1 ? 205f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 206) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -217f, 217f);
  if (e.State > 1) r += Pick(e.Inv, r + 208); else e.State++;
  e.Hp = Mix(e.Hp, r + 209) & 1023;
  if (Len(e) > 215f) { e.Vx = -e.Vx; r ^= 210; }
  e.Vy += e.Team == 3 ? 211f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 212) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -223f, 223f);
  if (e.State > 7) r += Pick(e.Inv, r + 214); else e.State++;
  e.Hp = Mix(e.Hp, r + 215) & 1023;
  if (Len(e) > 221f) { e.Vx = -e.Vx; r ^= 216; }
  e.Vy += e.Team == 1 ? 217f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 218) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -229f, 229f);
  if (e.State > 4) r += Pick(e.Inv, r + 220); else e.State++;
  e.Hp = Mix(e.Hp, r + 221) & 1023;
  if (Len(e) > 227f) { e.Vx = -e.Vx; r ^= 222; }
  e.Vy += e.Team == 3 ? 223f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 224) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -235f, 235f);
  if (e.State > 1) r += Pick(e.Inv, r + 226); else e.State++;
  e.Hp = Mix(e.Hp, r + 227) & 1023;
  if (Len(e) > 233f) { e.Vx = -e.Vx; r ^= 228; }
  e.Vy += e.Team == 1 ? 229f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 230) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -241f, 241f);
  if (e.State > 7) r += Pick(e.Inv, r + 232); else e.State++;
  e.Hp = Mix(e.Hp, r + 233) & 1023;
  if (Len(e) > 239f) { e.Vx = -e.Vx; r ^= 234; }
  e.Vy += e.Team == 3 ? 235f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 236) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -247f, 247f);
  if (e.State > 4) r += Pick(e.Inv, r + 238); else e.State++;
  e.Hp = Mix(e.Hp, r + 239) & 1023;
  if (Len(e) > 245f) { e.Vx = -e.Vx; r ^= 240; }
  e.Vy += e.Team == 1 ? 241f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 242) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -253f, 253f);
  if (e.State > 1) r += Pick(e.Inv, r + 244); else e.State++;
  e.Hp = Mix(e.Hp, r + 245) & 1023;
  if (Len(e) > 251f) { e.Vx = -e.Vx; r ^= 246; }
  e.Vy += e.Team == 3 ? 247f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 248) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -259f, 259f);
  if (e.State > 7) r += Pick(e.Inv, r + 250); else e.State++;
  e.Hp = Mix(e.Hp, r + 251) & 1023;
  if (Len(e) > 257f) { e.Vx = -e.Vx; r ^= 252; }
  e.Vy += e.Team == 1 ? 253f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 254) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -265f, 265f);
  if (e.State > 4) r += Pick(e.Inv, r + 256); else e.State++;
  e.Hp = Mix(e.Hp, r + 257) & 1023;
  if (Len(e) > 263f) { e.Vx = -e.Vx; r ^= 258; }
  e.Vy += e.Team == 3 ? 259f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 260) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -271f, 271f);
  if (e.State > 1) r += Pick(e.Inv, r + 262); else e.State++;
  e.Hp = Mix(e.Hp, r + 263) & 1023;
  if (Len(e) > 269f) { e.Vx = -e.Vx; r ^= 264; }
  e.Vy += e.Team == 1 ? 265f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 266) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -277f, 277f);
  if (e.State > 7) r += Pick(e.Inv, r + 268); else e.State++;
  e.Hp = Mix(e.Hp, r + 269) & 1023;
  if (Len(e) > 275f) { e.Vx = -e.Vx; r ^= 270; }
  e.Vy += e.Team == 3 ? 271f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 272) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -283f, 283f);
  if (e.State > 4) r += Pick(e.Inv, r + 274); else e.State++;
  e.Hp = Mix(e.Hp, r + 275) & 1023;
  if (Len(e) > 281f) { e.Vx = -e.Vx; r ^= 276; }
  e.Vy += e.Team == 1 ? 277f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 278) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -289f, 289f);
  if (e.State > 1) r += Pick(e.Inv, r + 280); else e.State++;
  e.Hp = Mix(e.Hp, r + 281) & 1023;
  if (Len(e) > 287f) { e.Vx = -e.Vx; r ^= 282; }
  e.Vy += e.Team == 3 ? 283f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 284) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -295f, 295f);
  if (e.State > 7) r += Pick(e.Inv, r + 286); else e.State++;
  e.Hp = Mix(e.Hp, r + 287) & 1023;
  if (Len(e) > 293f) { e.Vx = -e.Vx; r ^= 288; }
  e.Vy += e.Team == 1 ? 289f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 290) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -301f, 301f);
  if (e.State > 4) r += Pick(e.Inv, r + 292); else e.State++;
  e.Hp = Mix(e.Hp, r + 293) & 1023;
  if (Len(e) > 299f) { e.Vx = -e.Vx; r ^= 294; }
  e.Vy += e.Team == 3 ? 295f * dt : -dt; e.Y += e.Vy * dt;
  e.Inv[(i + 296) & 7] = Mix(r, e.Hp);
  e.X = Clamp(e.X + e.Vx * dt, -307f, 307f);
  if (e.State > 1) r += Pick(e.Inv, r + 298); else e.State++;
  e.Hp = Mix(e.Hp, r + 299) & 1023;
  } return r; }
}
static class Program {
 // usage: Frames threads frames [frame ms]: every frame, the threads run their share of the 16 loops. Prints the time of each frame's work
 static void Main(string[] args) {
  int threads = int.Parse(args[0]), frames = int.Parse(args[1]); double period = args.Length > 2 ? double.Parse(args[2]) : 16, ms = 1000.0 / Stopwatch.Frequency;
  var sys = new Func<Ent[], float, int>[] { Sys.S300_0, Sys.S120_0, Sys.S40_0, Sys.S10_0, Sys.S300_1, Sys.S120_1, Sys.S40_1, Sys.S10_1, Sys.S300_2, Sys.S120_2, Sys.S40_2, Sys.S10_2, Sys.S300_3, Sys.S120_3, Sys.S40_3, Sys.S10_3 };
  var data = new Ent[threads][]; for (int t = 0; t < threads; t++) { var es = data[t] = new Ent[2000]; for (int i = 0; i < es.Length; i++) { es[i].Inv = new int[8]; es[i].Vx = i % 5; es[i].Team = i & 3; } }
  var start = new System.Threading.Barrier(threads); var end = new System.Threading.Barrier(threads); int sink = 0;
  void Share(int t) { for (int k = t; k < sys.Length; k += threads) sink ^= sys[k](data[t], 0.016f); }
  for (int t = 1; t < threads; t++) { int id = t; var th = new System.Threading.Thread(() => { for (int f = 0; f < frames; f++) { start.SignalAndWait(); Share(id); end.SignalAndWait(); } }); th.IsBackground = true; th.Start(); }
  var time = new double[frames];
  for (int f = 0; f < frames; f++) { long s = Stopwatch.GetTimestamp(); start.SignalAndWait(); Share(0); end.SignalAndWait(); time[f] = (Stopwatch.GetTimestamp() - s) * ms; while ((Stopwatch.GetTimestamp() - s) * ms < period) System.Threading.Thread.SpinWait(20); }
  Console.WriteLine(string.Join(" ", Array.ConvertAll(time, x => x.ToString("F2")))); if (sink == 1) Console.WriteLine();
 } }
