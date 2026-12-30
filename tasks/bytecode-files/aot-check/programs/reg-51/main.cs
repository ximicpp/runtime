using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
[StructLayout(LayoutKind.Explicit)] struct U { [FieldOffset(0)] public float f; [FieldOffset(0)] public int i; [FieldOffset(0)] public int lo; [FieldOffset(4)] public int hi; [FieldOffset(4)] public float g; [FieldOffset(0)] public double d; [FieldOffset(0)] public long l; }
class H { public int[] a = { 3, 1, 4, 1, 5 }; public int i = 7, r; public long l = 8; public float f = 1.25f; public double d = 2.5; }
static unsafe class P { const MethodImplOptions NI = MethodImplOptions.NoInlining;
  static string S(float f) => float.IsNaN(f) ? "NaN" : BitConverter.SingleToInt32Bits(f).ToString("x"); static string S(double f) => double.IsNaN(f) ? "NaN" : BitConverter.DoubleToInt64Bits(f).ToString("x"); static string S(int i) => i.ToString("x"); static string S(long i) => i.ToString("x");
  [MethodImpl(NI)] static float M0(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    long w0 = l0;
    float w1 = (((double)i1 - (d0 + d0)) >= (4.25 + (double)f0) ? ((d0 <= d0 ? f1 : f1) - (f0 - f0)) : ((d0 <= d0 ? f1 : f1) - f1));
    ia[30 & 7] = ia[i1 & 7];
    if (da[i1 & 7] >= da[unchecked((short)i1) & 7]) {
      fa[i1 & 7] += 6.5f;
      fa[(i0 - i0) & 7] = w1;
    } else {
      for (int k0 = 0; k0 < 6; k0++) {
        if (i1 < ((i1 * k0) | (i1 + k0))) continue;
        if (i1 < (26 * (i1 + i0))) {
          if ((ia.Length * unchecked((short)i0)) >= (k0 + i0)) {
            if (h.l >= 94L) {
              if (h.d > d0) {
                Span<int> v2 = ia;
                h.i = v2.Length;
                if (v2.Length > 3) i1 = v2[0];
              }
            }
          }
          f1 = f0;
          float v3 = w1;
        } else {
          if (w1 >= 8.5f) {
            double v4 = 7.25;
          }
          if (((w0 - w0) ^ la[i0 & 7]) >= (w0 * (w0 - l0))) {
            float v5 = (float)(double)(f0 - f1);
          }
          if (l0 >= ((l0 | w0) ^ l0)) {
            double v6 = d0;
            long v7 = h.l;
            long v8 = la[i1 & 7];
          }
        }
        for (int k8 = 0; k8 < 7; k8++) {
          if ((da[i0 & 7] - (d0 * d0)) >= (d0 + da[k0 & 7])) continue;
          if ((w1 <= w1 ? ia[k0 & 7] : k0) >= ia[(k8 + i1) & 7]) {
            f1 += h.f;
            if ((la[k8 & 7] | l0) < ((w0 ^ l0) | w0)) {
              float v10 = 4.5f;
              Span<int> v11 = n1;
              h.i = v11.Length;
              if (v11.Length > 3) ia[(k0 <= i0 ? i1 : i0) & 7] = v11[1];
            }
            if (da[(f1 >= f0 ? i1 : k0) & 7] == d0) {
              if (((w1 < f1 ? d0 : d0) > (d0 + d0) ? h.l : w0) <= la[i1 & 7]) {
                if (BitConverter.DoubleToInt64Bits((double)f0) >= h.l) {
                  if (i1 > unchecked((short)i0)) {
                    int v12 = ((k0 ^ (i1 - i0)) + 96);
                  }
                  l0 = w0;
                  l0 += la[k0 & 7];
                }
                double v13 = da[i0 & 7];
              }
              double v14 = d0;
            }
          }
          long v15 = unchecked((uint)i1);
          w1 += f0;
          float v16 = w1;
          if (BitConverter.Int64BitsToDouble((v15 <= v15 ? w0 : w0)) >= (d0 - da[k8 & 7])) {
            if ((BitConverter.Int64BitsToDouble(v15) * (d0 + d0)) != d0) {
              long v17 = v15;
            }
          }
        }
        if (l0 > ((l0 - l0) | l0)) {
          if (d0 == da[i0 & 7]) {
            ReadOnlySpan<int> v18 = h.a;
            i0 = v18.Length;
            if (v18.Length > 3) h.i = v18[3];
            if (d0 < BitConverter.Int64BitsToDouble((w0 + w0))) {
              double v19 = ((d0 * (f1 >= f0 ? d0 : d0)) - d0);
              w1 = w1;
            }
            w1 += 6.5f;
          }
        }
        w0 += (l0 * l0);
      }
      for (int k19 = 0; k19 < 5 && f0 > (f0 + f1); k19++) {
        if (k19 <= 35) break;
        long v21 = la[31 & 7];
        int v22 = i1;
        for (int k22 = 6; k22 > 0; k22--) {
          d0 = d0;
          float v24 = 8.5f;
          d0 += ((d0 - da[v22 & 7]) - 1.25);
          i1 = ia.Length;
          if (((v22 | v22) + unchecked((short)k19)) > i1) break;
          double v25 = d0;
        }
      }
    }
    da[14 & 7] = da[ia.Length & 7];
    ia[BitConverter.SingleToInt32Bits(f1) & 7] += i0;
    switch (unchecked((short)i1) & 3) { case 0: ia[(i0 ^ i1) & 7] = (i0 >> 8); break; case 1: f1 = w1; goto case 0; case 2: w0 = (l0 >> 2); break; }
    if (h.d > 8.25) {
      for (int k25 = 6; k25 > 0; k25--) {
        for (int k26 = 0; k26 < 6; k26++) {
          double v28 = d0;
          if ((ia[k25 & 7] - (k25 * k26)) <= ia[(i1 << 1) & 7]) continue;
          int v29 = ia[unchecked((int)l0) & 7];
          w1 += f0;
          float v30 = w1;
        }
        if (((w0 & l0) - w0) != unchecked((uint)unchecked((short)k25))) {
          da[ia.Length & 7] = da[(ia.Length ^ unchecked((byte)i0)) & 7];
        } else {
          h.d += d0;
        }
        w0 += la[((i1 ^ i0) << 5) & 7];
      }
    }
    for (int k30 = 0; k30 < 7; k30++) {
      if (f1 == (float)(d0 * d0)) continue;
      if (k30 == k30) {
        w0 = 69L;
        Span<int> v32 = ia;
        i0 = v32.Length;
        if (v32.Length > 3) i1 = v32[2];
      } else {
        switch (i1 & 3) { case 0: h.i = (i0 >> 8); break; case 1: f0 = f1; goto case 0; case 2: l0 = BitConverter.DoubleToInt64Bits(d0); break; }
      }
      if (ia.Length != 99) {
        long v33 = h.l;
        if (d0 == d0) {
          f1 = fa[unchecked((byte)BitConverter.SingleToInt32Bits(f1)) & 7];
        }
      } else {
        Span<int> v34 = ia;
        i1 = v34.Length;
        if (v34.Length > 3) h.i = v34[2];
        if ((h.d - 7.25) >= (d0 - (d0 * d0))) {
          ReadOnlySpan<int> v35 = n1;
          i1 = v35.Length;
          if (v35.Length > 3) ia[(k30 & i1) & 7] = v35[3];
          if (w0 < h.l) {
            int v36 = ia[i0 & 7];
            long v37 = l0;
          }
        }
      }
      i1 += (((w0 >= l0 ? k30 : i1) + (w1 == f0 ? k30 : i0)) << 4);
    }
    h.r = i0; return w1;
  }
  [MethodImpl(NI)] static float M1(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    float w0 = 9.5f;
    double w1 = (BitConverter.Int64BitsToDouble((l0 ^ u0.l)) - ((u0.d - u0.d) + (d0 < u0.d ? d0 : u0.d)));
    ReadOnlySpan<int> v1 = ia;
    u0.lo = v1.Length;
    if (v1.Length > 3) i1 = v1[0];
    double v2 = (ia[48 & 7] >= i0 ? 8.25 : d0);
    for (int k2 = 2; k2 > 0; k2--) {
      if (((d0 * v2) * u0.d) < ((u0.d + u0.d) * u0.d)) break;
      try {
        if (u0.l >= 99L) {
          if ((u0.l >> 5) > (u0.l ^ (u0.l ^ u0.l))) {
            int v4 = u0.i;
            long v5 = unchecked((uint)(i0 << 9));
          }
          int v6 = (((u0.g > f1 ? u0.hi : u0.lo) & (k2 & u0.hi)) | (u0.i * u0.i));
        }
        if (u0.hi <= (u0.lo | u0.i)) {
          l0 += ((l0 >> 4) * u0.l);
          if (u0.hi > 26) {
            ReadOnlySpan<int> v7 = h.a;
            i1 = v7.Length;
            if (v7.Length > 3) i1 = v7[1];
            h.d = w1;
          }
          long v8 = u0.l;
        }
        if (la[(u0.hi | u0.hi) & 7] != l0) throw new Exception();
      } catch (Exception) {
        try {
          long v9 = ((u0.l + 83L) & la[(u0.hi | k2) & 7]);
          Span<int> v10 = n1;
          u0.i = v10.Length;
          if (v10.Length > 3) i0 = v10[2];
          if (la[k2 & 7] != u0.l) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          int v11 = unchecked((short)u0.i);
          if (fa[i0 & 7] != u0.f) {
            Span<int> v12 = h.a;
            u0.i = v12.Length;
            if (v12.Length > 3) u0.lo = v12[1];
            d0 = (da[unchecked((short)i1) & 7] + (d0 * h.d));
            if (((u0.l - u0.l) >= u0.l ? k2 : (u0.hi * u0.hi)) == (ia.Length << 7)) {
              float v13 = u0.g;
              u0.l = u0.l;
              ReadOnlySpan<int> v14 = n1;
              ia[(v11 & u0.lo) & 7] = v14.Length;
              if (v14.Length > 3) ia[u0.lo & 7] = v14[2];
            }
          }
        }
        if (((d0 < w1 ? w1 : u0.d) + (double)u0.i) == u0.d) {
          Span<int> v15 = n1;
          i0 = v15.Length;
          if (v15.Length > 3) i0 = v15[0];
        }
      }
      try {
        if ((u0.g - h.f) != h.f) {
          float v16 = BitConverter.Int32BitsToSingle(i1);
          double v17 = (double)((u0.g + u0.f) - (f0 * u0.g));
          l0 += (l0 + ((l0 & u0.l) != l0 ? (u0.l ^ u0.l) : la[u0.hi & 7]));
        } else {
          double v18 = w1;
          la[81 & 7] = u0.l;
          u0.f += f1;
        }
        ReadOnlySpan<int> v19 = h.a;
        u0.hi = v19.Length;
        if (v19.Length > 3) h.i = v19[1];
        if (i0 >= u0.i) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        if (((u0.lo * u0.lo) <= ia[i1 & 7] ? w0 : (u0.f - u0.g)) < h.f) {
          int v20 = ((u0.lo * (u0.lo | u0.hi)) ^ i1);
          Span<int> v21 = n1;
          u0.hi = v21.Length;
          if (v21.Length > 3) i0 = v21[0];
        } else {
          if (l0 == l0) {
            fa[96 & 7] = 9.5f;
          }
          float v22 = fa[44 & 7];
        }
        long v23 = (u0.l + u0.l);
      } finally {
        for (int k23 = 0; k23 < 6; k23++) {
          if (u0.f > 2.5f) continue;
          if (ia.Length == k2) {
            float v25 = f1;
          }
          da[u0.i & 7] = u0.d;
        }
      }
      if (w0 > u0.f) {
        for (int k25 = 0; k25 < 7; k25++) {
          if (3.25 != da[BitConverter.SingleToInt32Bits(f0) & 7]) continue;
          if ((h.l >> 2) != ((u0.l | l0) + u0.l)) {
            if (((w1 + d0) * (d0 + u0.d)) < d0) {
              if (w1 > u0.d) {
                d0 = ((w1 - (u0.d - w1)) + w1);
              }
              if (BitConverter.Int32BitsToSingle((k25 ^ u0.hi)) <= (u0.g - w0)) {
                double v27 = (u0.hi <= u0.lo ? u0.d : h.d);
              }
            }
            if ((ia[u0.hi & 7] | u0.lo) != ((i0 + k25) & ia[u0.lo & 7])) {
              if (la[unchecked((byte)u0.hi) & 7] > la[unchecked((int)l0) & 7]) {
                if (BitConverter.Int32BitsToSingle(92) <= u0.f) {
                  if (da[unchecked((short)u0.hi) & 7] != ((v2 + w1) - da[k2 & 7])) {
                    if (fa[unchecked((short)u0.i) & 7] == (u0.g + fa[u0.hi & 7])) {
                      l0 = (u0.l + u0.l);
                      i1 = ((unchecked((byte)u0.i) >> 1) + BitConverter.SingleToInt32Bits((u0.f - u0.f)));
                      if ((u0.f + u0.g) >= (f1 * (w0 * u0.f))) {
                        if ((d0 + (v2 * u0.d)) == u0.d) {
                          u0.l += u0.l;
                          float v28 = u0.f;
                        }
                        ReadOnlySpan<int> v29 = n1;
                        ia[ia.Length & 7] = v29.Length;
                        if (v29.Length > 3) i1 = v29[2];
                        double v30 = d0;
                      }
                    }
                  }
                  if (((u0.hi & u0.hi) - (i0 + u0.lo)) != u0.lo) {
                    h.i = (u0.hi - u0.hi);
                  }
                  if ((u0.g + (u0.f * u0.g)) == ((f0 * u0.f) - (float)u0.lo)) {
                    if (u0.hi > k2) {
                      long v31 = (la[(i0 & u0.hi) & 7] * (u0.l + (u0.l & u0.l)));
                      u0.d += (double)w0;
                      int v32 = ((u0.lo >> 3) + (18 | (i1 >> 1)));
                    }
                  }
                }
                if ((h.d * w1) <= ((u0.d < u0.d ? v2 : d0) + da[u0.i & 7])) {
                  ReadOnlySpan<int> v33 = h.a;
                  i0 = v33.Length;
                  if (v33.Length > 3) i0 = v33[3];
                  int v34 = i0;
                }
              }
              if (((u0.g != u0.f ? u0.g : u0.f) == u0.g ? (long)k2 : la[u0.lo & 7]) <= (d0 == BitConverter.Int64BitsToDouble(l0) ? (l0 * u0.l) : u0.l)) {
                int v35 = ia[k25 & 7];
                u0.lo += ((ia.Length - ia[k25 & 7]) << 6);
                double v36 = w1;
              }
              l0 = 78L;
            }
          }
          ReadOnlySpan<int> v37 = n1;
          u0.i = v37.Length;
          if (v37.Length > 3) u0.lo = v37[3];
          if ((ia[u0.lo & 7] - u0.i) <= u0.lo) {
            double v38 = d0;
            Span<int> v39 = ia;
            i0 = v39.Length;
            if (v39.Length > 3) u0.i = v39[1];
            if (38 <= ((v2 >= v38 ? w1 : u0.d) == v38 ? ia[k2 & 7] : k2)) {
              float v40 = (float)((d0 * w1) + BitConverter.Int64BitsToDouble(l0));
              if (BitConverter.Int64BitsToDouble(u0.l) < u0.d) {
                if ((u0.d - (w1 * v38)) == v38) {
                  d0 = d0;
                  long v41 = (la[(k25 - u0.hi) & 7] ^ l0);
                  float v42 = f1;
                }
                if ((i0 * i0) > k2) {
                  if (6.25 < ((w1 + d0) - h.d)) {
                    float v43 = (((float)w1 - (u0.l <= u0.l ? u0.f : u0.g)) + (u0.f + (u0.l <= l0 ? f0 : u0.f)));
                    long v44 = l0;
                    w1 += d0;
                  }
                  long v45 = u0.l;
                }
              }
              double v46 = ((7.25 - u0.d) - (d0 * u0.d));
            }
          }
        }
        try {
          h.l += h.l;
          int v47 = 23;
          float v48 = u0.f;
          if (52L <= (unchecked((uint)u0.lo) | (u0.l ^ u0.l))) throw new Exception();
        } catch (Exception) {
          double v49 = u0.d;
          if (fa[(u0.lo > i0 ? i1 : u0.hi) & 7] > u0.f) {
            ReadOnlySpan<int> v50 = h.a;
            i0 = v50.Length;
            if (v50.Length > 3) u0.lo = v50[3];
            if (ia[u0.lo & 7] != ia.Length) {
              ReadOnlySpan<int> v51 = h.a;
              i0 = v51.Length;
              if (v51.Length > 3) i1 = v51[1];
              float v52 = (fa[(u0.i * u0.hi) & 7] + u0.g);
              if (w1 == d0) {
                u0.d = d0;
              }
            }
          }
        }
        switch (54 & 3) { case 0: i0 = unchecked((byte)k2); break; case 1: f1 = u0.g; goto case 0; case 2: l0 = (w1 < u0.d ? u0.l : u0.l); break; }
      } else {
        int v53 = ((u0.lo - u0.hi) + ia[(u0.l < u0.l ? u0.i : i0) & 7]);
        long v54 = l0;
        for (int k54 = 0; k54 < 4; k54++) {
          l0 = 17L;
          if ((2.5f * (u0.g * f1)) != u0.f) {
            ReadOnlySpan<int> v56 = h.a;
            u0.hi = v56.Length;
            if (v56.Length > 3) i1 = v56[0];
          }
          if (h.l <= v54) {
            if (((l0 + u0.l) + v54) >= u0.l) {
              u0.l = h.l;
              v2 = (d0 + BitConverter.Int64BitsToDouble((u0.l * l0)));
              if (u0.f < h.f) {
                double v57 = (u0.d * BitConverter.Int64BitsToDouble(u0.l));
                double v58 = da[(ia.Length * (u0.hi & u0.i)) & 7];
                if (ia[u0.i & 7] <= 52) {
                  if ((63 << 8) != v53) {
                    if (u0.l <= (l0 - (l0 & u0.l))) {
                      long v59 = l0;
                    }
                    if (((u0.i ^ k2) & (k2 - u0.hi)) == ia[u0.hi & 7]) {
                      if (la[(k54 & u0.hi) & 7] > (la[u0.hi & 7] * v54)) {
                        f0 = u0.f;
                        if (((u0.lo | k54) | (u0.i - u0.hi)) <= u0.lo) {
                          if (((float)u0.i * (u0.f >= u0.f ? w0 : u0.g)) > u0.f) {
                            f1 += u0.f;
                          }
                          if (ia[41 & 7] <= unchecked((byte)i0)) {
                            double v60 = h.d;
                            Span<int> v61 = h.a;
                            i0 = v61.Length;
                            if (v61.Length > 3) ia[k2 & 7] = v61[1];
                            h.d = (9.25 - v57);
                          }
                        }
                        if ((u0.g + u0.f) < fa[(k54 ^ u0.hi) & 7]) {
                          double v62 = da[(v53 + i1) & 7];
                          float v63 = ((u0.f + (l0 > l0 ? f0 : u0.g)) * (fa[u0.hi & 7] * (u0.g + f0)));
                        }
                      }
                    }
                    Span<int> v64 = h.a;
                    ia[(u0.lo & u0.i) & 7] = v64.Length;
                    if (v64.Length > 3) i0 = v64[3];
                  }
                  f1 += u0.f;
                }
              }
            }
            if (unchecked((uint)(u0.l <= v54 ? u0.hi : u0.lo)) != la[(u0.i << 6) & 7]) {
              int v65 = (((u0.l + u0.l) | (v54 >> 1)) == v54 ? ia[ia[u0.hi & 7] & 7] : (k54 & u0.hi));
              if (u0.g >= BitConverter.Int32BitsToSingle(ia[u0.lo & 7])) {
                ReadOnlySpan<int> v66 = ia;
                v65 = v66.Length;
                if (v66.Length > 3) v65 = v66[3];
                if (da[u0.hi & 7] >= w1) {
                  w1 = (double)u0.hi;
                }
              }
              float v67 = fa[(i0 << 1) & 7];
            }
            long v68 = v54;
          }
          float v69 = (w0 + ((u0.g * w0) - f1));
        }
      }
    }
    float v70 = (float)ia[(u0.lo ^ u0.hi) & 7];
    long v71 = ((u0.i <= (u0.lo * u0.hi) ? (u0.f != u0.f ? u0.l : u0.l) : u0.l) * -1L);
    v70 += 9.5f;
    double v72 = ((u0.d - (d0 - v2)) * v2);
    l0 = (v71 - (v71 << 5));
    h.r = u0.i; return f1;
  }
  [MethodImpl(NI)] static float M2(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    double w0 = ((double)i1 + ((l0 > l0 ? d0 : d0) * (double)f1));
    double v1 = w0;
    w0 += da[i0 & 7];
    ia[i1 & 7] = ia[ia[20 & 7] & 7];
    for (int k1 = 0; k1 < 6 && (v1 + d0) != (l0 == l0 ? d0 : v1); k1++) {
      if (l0 > (BitConverter.Int32BitsToSingle(k1) > f1 ? (v1 < w0 ? l0 : l0) : (l0 & l0))) continue;
      if ((f0 + fa[i0 & 7]) == f0) {
        try {
          double v3 = (da[(k1 * i0) & 7] - da[unchecked((byte)i1) & 7]);
          if (((l0 << 9) >= h.l ? (v1 * v1) : da[i0 & 7]) <= v1) {
            if (l0 > ((k1 ^ i1) != (i1 ^ k1) ? la[k1 & 7] : la[i0 & 7])) {
              f0 += (float)(i0 & (i0 & k1));
              h.l = 17L;
            }
            if (f0 != (f0 - (float)v3)) {
              if ((unchecked((byte)k1) << 9) != i1) {
                f1 += f1;
                if ((fa[i0 & 7] + (f1 * f0)) < (f1 + (l0 == l0 ? f1 : f0))) {
                  long v4 = ((l0 + l0) | l0);
                }
                i1 = ia[ia[ia[i0 & 7] & 7] & 7];
              }
              h.f = f0;
              if (d0 >= ((v1 * d0) * (d0 - d0))) {
                int v5 = ((ia[i1 & 7] & i0) - ia.Length);
                ReadOnlySpan<int> v6 = n1;
                i0 = v6.Length;
                if (v6.Length > 3) i0 = v6[2];
                if (v3 >= da[(i1 * v5) & 7]) {
                  if ((v5 - ia[i0 & 7]) == ia.Length) {
                    if (74L <= l0) {
                      f1 = h.f;
                      if (((l0 < l0 ? w0 : v1) * h.d) != v3) {
                        d0 += da[((f0 + f0) < fa[i0 & 7] ? (v5 + i0) : unchecked((short)i1)) & 7];
                        ReadOnlySpan<int> v7 = n1;
                        i0 = v7.Length;
                        if (v7.Length > 3) i1 = v7[3];
                        long v8 = BitConverter.DoubleToInt64Bits(d0);
                      }
                    }
                    i0 += (unchecked((short)ia[i0 & 7]) != (i1 | unchecked((int)l0)) ? i1 : ((i1 ^ i0) + v5));
                    double v9 = d0;
                  }
                  Span<int> v10 = n1;
                  ia[(k1 & i0) & 7] = v10.Length;
                  if (v10.Length > 3) v5 = v10[2];
                }
              }
            }
            long v11 = l0;
          }
          l0 += (((l0 * l0) >> 5) - (l0 ^ (long)k1));
          if (la[41 & 7] <= la[unchecked((int)l0) & 7]) throw new Exception();
        } catch (Exception) {
          long v12 = (l0 | (l0 + 4L));
        }
      }
      if ((l0 >= la[i1 & 7] ? la[i0 & 7] : (l0 >> 9)) != la[i0 & 7]) {
        da[61 & 7] = (w0 + v1);
        f0 += f1;
        long v13 = ((l0 ^ l0) & ((l0 << 8) & l0));
      }
      la[(i1 - i1) & 7] = la[(ia[i0 & 7] | 46) & 7];
    }
    h.r = i1; return (((float)w0 + h.f) - f0);
  }
  [MethodImpl(NI)] static long M3(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    long w0 = u1.l;
    float w1 = fa[ia[(i1 << 1) & 7] & 7];
    h.d = ((1.25 + (u1.d + u1.d)) + u1.d);
    i0 = (u1.l <= (64L + (w0 >> 9)) ? u1.lo : (u0.lo ^ ia[i0 & 7]));
    int v1 = (26 + u1.lo);
    if ((71 << 4) > ((u1.hi + u1.hi) & (i0 + u0.i))) {
      Span<int> v2 = h.a;
      u0.lo = v2.Length;
      if (v2.Length > 3) i0 = v2[0];
      for (int k2 = 0; k2 < 7; k2++) {
        if (u1.l == (20L >> 5)) break;
        if (((u0.d * u1.d) + (u1.d * u1.d)) < 7.25) {
          f0 += (u1.g - u1.g);
          d0 = (d0 + (u0.d - 8.25));
          long v4 = (w0 & (l0 + (u0.l - u0.l)));
        } else {
          d0 += (double)(u0.g - u0.f);
          if (ia.Length <= u1.lo) {
            if (fa[(u1.lo * u1.lo) & 7] != fa[10 & 7]) {
              ia[u0.lo & 7] = (((u1.lo & u0.i) * unchecked((short)u1.hi)) << 7);
            }
          }
        }
        float v5 = (BitConverter.Int32BitsToSingle(u1.lo) + ((u0.f * u0.g) * (u1.g + u0.g)));
        try {
          double v6 = d0;
          if (ia.Length >= u0.lo) throw new Exception();
        } catch (Exception) {
          if ((u1.i << 7) == 71) {
            double v7 = u0.d;
          }
        } finally {
          da[ia.Length & 7] = 5.25;
          long v8 = u1.l;
        }
        long v9 = w0;
        if (d0 > (d0 * (u0.d - u0.d))) {
          if ((h.f * BitConverter.Int32BitsToSingle(i1)) != (5.5f * v5)) {
            double v10 = ((u1.d * da[u1.lo & 7]) * 6.25);
            f1 += (fa[(u0.lo & u1.i) & 7] - BitConverter.Int32BitsToSingle(ia[i0 & 7]));
          }
        } else {
          fa[u0.hi & 7] = (((f0 < u0.f ? u0.f : w1) + (u1.g * u0.f)) + fa[(i0 >> 4) & 7]);
        }
      }
      try {
        w0 = (77L * ((u1.l & l0) * la[u0.lo & 7]));
        if (u1.hi > ia.Length) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        u1.lo = (u1.hi >> 9);
        long v11 = (BitConverter.DoubleToInt64Bits(u1.d) - l0);
      }
    }
    int v12 = v1;
    h.d = (d0 == (d0 + (u1.d * u0.d)) ? d0 : (11L <= (w0 - w0) ? u1.d : da[u0.lo & 7]));
    for (int k12 = 0; k12 < 2 && (u0.lo - v12) != v1; k12++) {
      if (1.5f == f1) break;
      w0 = l0;
      try {
        u0.l = (((u1.l + u0.l) < u0.l ? la[v12 & 7] : la[u1.hi & 7]) | ((u0.hi ^ u1.lo) == (u1.hi ^ i1) ? u1.l : (w0 >> 7)));
        h.f = fa[((u0.lo & u0.hi) << 4) & 7];
        try {
          if (3.5f != 5.5f) {
            if (u1.l > 87L) {
              ReadOnlySpan<int> v14 = n1;
              v12 = v14.Length;
              if (v14.Length > 3) ia[u1.i & 7] = v14[3];
              i1 = BitConverter.SingleToInt32Bits(4.5f);
              if ((fa[i1 & 7] - (u0.f + u0.f)) == (u0.f < (u1.hi != u0.hi ? u0.f : f1) ? (u0.g * f0) : (u1.g + f0))) {
                double v15 = u1.d;
                la[i0 & 7] = (((u1.l + l0) | u1.l) & u1.l);
              }
            }
            if ((h.f * (float)u0.d) <= 2.5f) {
              d0 = (((u1.d - u1.d) - d0) + (u0.d - (u1.d * u0.d)));
            }
          }
          d0 = (((u1.d == u1.d ? u0.g : u0.f) != f1 ? h.d : u1.d) + u1.d);
          if (u1.d == da[ia[v12 & 7] & 7]) throw new Exception();
        } catch (Exception) {
          u1.f = u0.f;
        }
        if (u1.hi != 29) throw new Exception();
      } catch (Exception) {
        long v16 = w0;
      } finally {
        int v17 = (unchecked((byte)u0.i) >> 8);
      }
      if (((u0.g * f0) - (u1.f + u0.f)) > (u0.g + (f0 * u0.f))) {
        long v18 = u1.l;
        if (u1.d == 8.25) {
          float v19 = u1.g;
        }
        for (int k19 = 9; k19 > 0; k19--) {
          f1 = (float)i1;
          Span<int> v21 = n1;
          v1 = v21.Length;
          if (v21.Length > 3) i1 = v21[1];
          if (((u1.d * u1.d) * h.d) > h.d) continue;
        }
      } else {
        switch ((u0.d != u1.d ? u0.hi : u0.lo) & 3) { case 0: u1.i = (u1.hi & u0.lo); break; case 1: h.f = w1; goto case 0; case 2: la[(v12 << 6) & 7] = h.l; break; }
      }
    }
    h.r = (u0.d != d0 ? unchecked((int)la[u1.lo & 7]) : (u0.i | u1.hi)); return u1.l;
  }
  [MethodImpl(NI)] static int M4(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    l0 = u1.l;
    fa[u0.lo & 7] = fa[(i0 ^ (u1.lo + u1.hi)) & 7];
    switch (unchecked((short)u1.i) & 3) { case 0: i0 = (i1 >> 7); break; case 1: f0 = (f0 * u1.g); goto case 0; case 2: h.l = u1.l; break; }
    try {
      int v1 = 21;
      long v2 = (u0.l - (l0 - l0));
      for (int k2 = 9; k2 > 0; k2--) {
        if (((v2 - l0) << 3) <= l0) continue;
        v2 = (u0.l | ((u0.l ^ u0.l) ^ u1.l));
        int v4 = (k2 << 5);
        switch (ia[u0.lo & 7] & 3) { case 0: v4 = (v4 << 5); break; case 1: f0 = u1.g; goto case 0; case 2: la[16 & 7] = (u0.l << 5); break; }
      }
      if (da[(u1.i >> 2) & 7] > u0.d) throw new Exception();
    } catch (Exception) {
      long v5 = BitConverter.DoubleToInt64Bits((double)(u1.i | u0.lo));
      double v6 = (double)u1.f;
    }
    foreach (int k6 in ia) {
      switch ((u0.hi | u1.i) & 3) { case 0: i0 = (u1.lo << 7); break; case 1: u1.g = h.f; goto case 0; case 2: u1.l = la[i1 & 7]; break; }
      foreach (int k7 in ia) {
        if (u1.l <= h.l) break;
        try {
          if ((u1.l - la[i0 & 7]) == ((u1.l & l0) | u0.l)) {
            int v9 = ((u0.hi * (u0.l <= u1.l ? u0.i : k7)) + (BitConverter.SingleToInt32Bits(u1.f) - k6));
          }
          if (((i0 == u1.lo ? u0.i : u0.hi) | ia[u1.i & 7]) > (u0.i & ia[u1.hi & 7])) {
            float v10 = h.f;
            long v11 = u0.l;
            u0.l += BitConverter.DoubleToInt64Bits((u0.d * (u0.f != u0.f ? u1.d : u1.d)));
          }
          if (((u0.d + d0) - (u1.d * u0.d)) <= (u0.d - u1.d)) throw new Exception();
        } catch (Exception) {
          if ((ia[u1.lo & 7] ^ k7) == ia.Length) {
            if (la[(u0.i ^ u1.i) & 7] == ((u1.l - u1.l) << 5)) {
              la[-6 & 7] = u0.l;
              if (k6 == ((k6 ^ u0.lo) | 7)) {
                long v12 = la[(u0.i | unchecked((byte)k7)) & 7];
              }
              long v13 = 50L;
            }
            long v14 = l0;
          }
        } finally {
          Span<int> v15 = ia;
          u0.i = v15.Length;
          if (v15.Length > 3) i0 = v15[1];
          u0.l = (u1.lo <= ((u1.i & i1) >> 5) ? (42L | (u0.l >> 5)) : l0);
        }
        try {
          Span<int> v16 = n1;
          i0 = v16.Length;
          if (v16.Length > 3) u0.lo = v16[2];
          if (da[k6 & 7] == da[(u1.lo * u0.hi) & 7]) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if (u0.lo >= (ia.Length ^ u1.i)) {
            Span<int> v17 = ia;
            u1.i = v17.Length;
            if (v17.Length > 3) u0.i = v17[0];
            if (da[(u0.i & u1.hi) & 7] < (h.d != (u0.d + u0.d) ? BitConverter.Int64BitsToDouble(u1.l) : h.d)) {
              long v18 = u1.l;
            }
            double v19 = (2.25 - 4.25);
          }
          int v20 = u1.i;
        }
        if (h.l < (u1.l * u0.l)) {
          double v21 = u1.d;
          if (l0 != 68L) {
            long v22 = u1.l;
            if (d0 != ((u1.d * u0.d) + (u1.d - u0.d))) {
              i0 = ((ia[u0.lo & 7] & u0.lo) > ((u0.i & u0.i) < u0.hi ? u1.hi : ia[u0.lo & 7]) ? (unchecked((int)u0.l) + (u0.lo - i0)) : unchecked((short)ia.Length));
              if ((double)u0.g > (da[u0.lo & 7] + h.d)) {
                if (((long)u1.hi >> 9) >= l0) {
                  if (u1.l <= u0.l) {
                    i1 = (ia[(u0.hi * k6) & 7] * ia[ia[u0.lo & 7] & 7]);
                    h.l += v22;
                  }
                }
                double v23 = u0.d;
                if (u1.l < la[u1.i & 7]) {
                  long v24 = la[u1.i & 7];
                }
              }
            }
            Span<int> v25 = ia;
            u0.hi = v25.Length;
            if (v25.Length > 3) u1.i = v25[2];
          }
          u1.lo += (((u0.hi | u1.i) + (u0.d < d0 ? k7 : u0.i)) * u0.i);
        }
        u1.i += 55;
      }
    }
    for (int k25 = 0; k25 < 3; k25++) {
      long v27 = u0.l;
      u0.g = (((i1 >= u0.lo ? u1.f : u1.f) + (u0.f - u0.f)) * u1.g);
      d0 = (double)(u0.f - (u1.d < u0.d ? u0.f : u0.g));
    }
    double v28 = u0.d;
    h.r = unchecked((int)u0.l); return (ia.Length & BitConverter.SingleToInt32Bits((u1.g + u0.g)));
  }
  [MethodImpl(NI)] static int M5(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    ReadOnlySpan<int> v1 = n1;
    u1.lo = v1.Length;
    if (v1.Length > 3) i0 = v1[0];
    float v2 = ((u0.g + u1.g) + 8.5f);
    Span<int> v3 = ia;
    i0 = v3.Length;
    if (v3.Length > 3) h.i = v3[3];
    h.r = u0.hi; return (BitConverter.SingleToInt32Bits((float)u0.d) ^ u1.i);
  }
  [MethodImpl(NI)] static double M6(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    long w0 = l0;
    int w1 = i0;
    try {
      if (d0 >= ((double)i1 + u0.d)) {
        da[(u0.i | i0) & 7] = (da[w1 & 7] + ((w0 << 4) != 92L ? 5.25 : (u0.d + d0)));
        for (int k0 = 0; k0 < 4; k0++) {
          if (BitConverter.DoubleToInt64Bits(da[u0.hi & 7]) < (45L | (w1 > u0.hi ? u0.l : w0))) continue;
          double v2 = (d0 - (d0 - (d0 - d0)));
          int v3 = ((88 & u0.hi) & BitConverter.SingleToInt32Bits(fa[u0.hi & 7]));
          int v4 = ia[ia.Length & 7];
          double v5 = u0.d;
          if (BitConverter.Int32BitsToSingle(u0.i) == (u0.g * u0.g)) {
            if (fa[w1 & 7] <= (u0.g * (w0 > u0.l ? u0.g : u0.g))) {
              Span<int> v6 = n1;
              v4 = v6.Length;
              if (v6.Length > 3) i0 = v6[1];
              f0 = BitConverter.Int32BitsToSingle(((u0.lo ^ v3) & u0.i));
            }
          }
        }
      }
      foreach (int k6 in ia) {
        if (((u0.l | l0) - u0.l) <= u0.l) continue;
        long v8 = ((h.l * u0.l) * (u0.l | l0));
        if (((w0 >> 5) + u0.l) == u0.l) {
          if (h.d > (u0.d * (u0.d * u0.d))) {
            if (((w0 ^ l0) - 72L) <= (u0.l & (l0 | u0.l))) {
              ReadOnlySpan<int> v9 = ia;
              u0.i = v9.Length;
              if (v9.Length > 3) u0.i = v9[3];
              int v10 = ((u0.i + 20) << 2);
            }
            u0.g = (h.f * (u0.g * u0.f));
          }
          if (ia.Length < k6) {
            if (w1 > ia[ia[k6 & 7] & 7]) {
              ReadOnlySpan<int> v11 = n1;
              i0 = v11.Length;
              if (v11.Length > 3) h.i = v11[2];
            }
            int v12 = 60;
            double v13 = (da[(v12 * i1) & 7] - ((u0.d * d0) * da[i0 & 7]));
          }
          i1 = (u0.i << 9);
        }
        for (int k13 = 0; k13 < 6; k13++) {
          long v15 = u0.l;
          h.f = h.f;
          Span<int> v16 = ia;
          w1 = v16.Length;
          if (v16.Length > 3) w1 = v16[2];
          if ((u0.f * u0.g) > u0.f) {
            if (((u0.l ^ l0) * (v8 + u0.l)) == la[(i1 >> 4) & 7]) {
              da[(u0.d == d0 ? u0.lo : u0.hi) & 7] = u0.d;
              if (ia.Length < unchecked((byte)i0)) {
                d0 = BitConverter.Int64BitsToDouble(93L);
              }
            }
            long v17 = (u0.l * 0L);
          }
          if (u0.g < (fa[u0.i & 7] + f0)) {
            w0 = ((u0.l + (u0.l << 8)) & w0);
            l0 = la[k6 & 7];
            long v18 = (u0.l << 3);
          }
        }
        int v19 = u0.hi;
        u0.l = u0.l;
      }
      try {
        long v20 = l0;
        la[(u0.lo * i1) & 7] = 71L;
        int v21 = ia[(i1 ^ (u0.lo ^ i1)) & 7];
        if (((d0 * u0.d) + da[u0.i & 7]) > u0.d) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        try {
          if ((float)(d0 + d0) < u0.g) {
            f0 = f1;
          }
          int v22 = ia[u0.hi & 7];
          if (d0 > da[u0.i & 7]) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if (u0.d != (da[u0.hi & 7] * u0.d)) {
            if (d0 != ((u0.d + u0.d) * 2.25)) {
              f0 += u0.g;
              if (unchecked((uint)ia[u0.lo & 7]) >= (w0 + (l0 ^ w0))) {
                if (76L == h.l) {
                  int v23 = (u0.hi << 2);
                }
                w0 = (u0.g < u0.f ? la[u0.i & 7] : (u0.d > (double)f1 ? (w0 >> 1) : unchecked((uint)u0.i)));
              }
              u0.lo = u0.i;
            }
          }
          ReadOnlySpan<int> v24 = h.a;
          h.i = v24.Length;
          if (v24.Length > 3) u0.hi = v24[0];
        }
        double v25 = u0.d;
      }
      if (21L == ((w0 & l0) + la[u0.hi & 7])) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      for (int k25 = 2; k25 > 0; k25--) {
        if ((la[k25 & 7] - (w0 + w0)) < (w0 & (long)u0.lo)) break;
        double v27 = u0.d;
        v27 = u0.d;
        w0 = unchecked((uint)(i1 >> 6));
      }
    } finally {
      if (fa[(u0.f > u0.f ? u0.hi : u0.lo) & 7] < fa[unchecked((int)u0.l) & 7]) {
        f0 = u0.f;
        for (int k27 = 0; k27 < 4 && u0.l < (w0 - u0.l); k27++) {
          if (((l0 << 2) & la[k27 & 7]) < ((u0.lo != u0.i ? u0.l : u0.l) >> 4)) break;
          if (u0.f >= (float)(i0 + u0.lo)) {
            float v29 = u0.g;
            long v30 = la[u0.i & 7];
            if (d0 == da[u0.hi & 7]) {
              if ((la[i1 & 7] & u0.l) >= (h.l - h.l)) {
                l0 += (((u0.d == d0 ? u0.d : u0.d) == u0.d ? la[i1 & 7] : 20L) * v30);
                h.l = la[ia[1 & 7] & 7];
              }
              double v31 = 8.25;
            }
          }
          if ((u0.f > (u0.g * u0.g) ? (u0.d - u0.d) : u0.d) >= 2.25) {
            Span<int> v32 = n1;
            u0.lo = v32.Length;
            if (v32.Length > 3) ia[(u0.lo & u0.hi) & 7] = v32[1];
            long v33 = (l0 * w0);
            f0 = 3.5f;
          }
        }
      }
      ia[u0.i & 7] += unchecked((int)(la[i1 & 7] & la[u0.hi & 7]));
    }
    for (int k33 = 0; k33 < 2; k33++) {
      Span<int> v35 = h.a;
      i1 = v35.Length;
      if (f0 == (6.5f + (float)u0.d)) break;
      if (v35.Length > 3) i1 = v35[2];
      w0 = w0;
    }
    for (int k35 = 0; k35 < 7; k35++) {
      da[(u0.i & w1) & 7] += h.d;
      double v37 = BitConverter.Int64BitsToDouble(u0.l);
    }
    float v38 = (((f0 * f0) - BitConverter.Int32BitsToSingle(u0.hi)) * f1);
    d0 = da[u0.hi & 7];
    u0.lo = (u0.i >> 2);
    long v39 = u0.l;
    h.r = i1; return d0;
  }
  [MethodImpl(NI)] static double M7(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    if (2.5f != (d0 >= d0 ? u0.g : (u0.f * u0.g))) {
      long v1 = 50L;
    } else {
      double v2 = (double)i1;
      u0.i += 48;
    }
    Span<int> v3 = h.a;
    i1 = v3.Length;
    if (v3.Length > 3) i0 = v3[0];
    Span<int> v4 = h.a;
    u0.i = v4.Length;
    if (v4.Length > 3) ia[(u0.lo | u0.hi) & 7] = v4[0];
    if (f0 > ((u0.f * f1) - f0)) {
      foreach (int k4 in ia) {
        float v6 = u0.g;
        da[ia[u0.hi & 7] & 7] += ((3.25 + (u0.d + d0)) - (u0.d + (double)u0.i));
        long v7 = l0;
      }
      if (((u0.l << 4) + (u0.l ^ u0.l)) <= BitConverter.DoubleToInt64Bits(d0)) {
        f1 += ((u0.g * (u0.g * u0.f)) - fa[u0.hi & 7]);
        d0 = (da[u0.lo & 7] + (u0.d - 3.25));
        try {
          if ((float)(u0.d * d0) == (u0.f * (u0.f < f1 ? u0.f : u0.f))) {
            float v8 = fa[((u0.hi | u0.i) | u0.hi) & 7];
            u0.f = 3.5f;
          }
          f1 = (u0.f + f0);
          if ((ia[i0 & 7] >> 5) < (u0.lo | u0.hi)) {
            da[u0.hi & 7] = (h.d * da[u0.hi & 7]);
            double v9 = BitConverter.Int64BitsToDouble(u0.l);
            float v10 = u0.f;
          }
          if ((l0 * unchecked((uint)i0)) != l0) throw new Exception();
        } catch (Exception) {
          double v11 = (((u0.d - d0) + da[i1 & 7]) > u0.d ? (u0.d + da[u0.i & 7]) : u0.d);
        }
      } else {
        if (u0.f == (u0.g - (u0.g - u0.g))) {
          double v12 = 7.25;
          if ((u0.l & l0) >= l0) {
            la[(u0.lo ^ u0.lo) & 7] = la[(ia[i1 & 7] >> 8) & 7];
            u0.l = u0.l;
            u0.g = (fa[(i1 & u0.hi) & 7] - (u0.f + (u0.f - u0.g)));
          }
          if (((u0.f - f0) + (f0 - u0.g)) > ((float)d0 + f1)) {
            if (v12 <= h.d) {
              u0.lo += ((double)h.f == da[(u0.lo - u0.hi) & 7] ? (-2 * i0) : i0);
              d0 = da[u0.i & 7];
              fa[(i1 > u0.i ? u0.lo : u0.lo) & 7] += fa[u0.lo & 7];
            }
            h.f += u0.g;
            double v13 = (((u0.d - u0.d) + da[u0.hi & 7]) * ((u0.d + d0) - (double)u0.f));
          }
        }
        ia[u0.hi & 7] = (93 << 4);
        float v14 = (2.5f - (u0.g * BitConverter.Int32BitsToSingle(u0.hi)));
      }
      da[(u0.hi ^ i1) & 7] += d0;
    } else {
      long v15 = (((l0 & l0) & l0) & (unchecked((uint)u0.i) + h.l));
      float v16 = f1;
      la[ia.Length & 7] = h.l;
    }
    float v17 = (u0.f * fa[ia[u0.i & 7] & 7]);
    h.r = u0.hi; return da[u0.lo & 7];
  }
  [MethodImpl(NI)] static int M8(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    if (h.l == l0) {
      ReadOnlySpan<int> v1 = n1;
      h.i = v1.Length;
      if (v1.Length > 3) h.i = v1[3];
      if (d0 > 2.25) {
        f1 = f1;
        if (i0 < unchecked((int)(l0 | l0))) {
          int v2 = i1;
          d0 += (d0 - ((d0 <= d0 ? d0 : d0) * (d0 * d0)));
        } else {
          d0 = 5.25;
          f1 += ((d0 < d0 ? fa[i1 & 7] : (f1 + f1)) - ((f0 * f0) + f0));
          if (i1 <= (la[i1 & 7] >= (f1 == f0 ? l0 : l0) ? i0 : ia[i1 & 7])) {
            int v3 = ((ia[i0 & 7] | (i0 >> 5)) | ia[99 & 7]);
          }
        }
        if ((unchecked((uint)i0) <= (l0 ^ l0) ? (f0 + f0) : f1) == 1.5f) {
          if ((l0 & (l0 << 3)) > (l0 * (l0 << 6))) {
            if (((f0 * f1) + fa[i0 & 7]) == BitConverter.Int32BitsToSingle(ia[i1 & 7])) {
              double v4 = BitConverter.Int64BitsToDouble(l0);
            }
          }
          if (h.l == l0) {
            if (d0 <= (d0 <= da[i0 & 7] ? (d0 * d0) : (d0 * d0))) {
              double v5 = d0;
            }
            h.f += (f1 - (BitConverter.Int32BitsToSingle(i0) - (f1 * f0)));
            if ((l0 ^ 48L) == (la[i0 & 7] | l0)) {
              d0 += d0;
              if (BitConverter.SingleToInt32Bits(f1) != i1) {
                i1 = i1;
              }
            }
          }
        }
      }
      f0 = fa[(69 | i1) & 7];
    }
    f1 = f0;
    if ((i1 >= 91 ? i0 : i1) >= unchecked((byte)ia[i0 & 7])) {
      try {
        if (l0 <= l0) {
          if (((d0 - d0) * (d0 * d0)) > (d0 + da[i0 & 7])) {
            if ((double)f1 != d0) {
              double v6 = ((f0 != f0 ? (d0 - d0) : (d0 + d0)) * (double)(f0 * f1));
            }
            if (ia[ia[i0 & 7] & 7] == unchecked((int)(l0 ^ l0))) {
              f0 = ((i1 >= 95 ? f1 : (f1 + f0)) - (f0 * f1));
              if (2.25 < h.d) {
                if (17 >= unchecked((int)unchecked((uint)i0))) {
                  if ((d0 * (d0 - d0)) > d0) {
                    d0 += (((d0 + d0) + (d0 + d0)) + d0);
                    float v7 = (((d0 - d0) >= 6.25 ? (f0 + f0) : (f1 - f0)) + f1);
                  }
                  long v8 = (((l0 * l0) & l0) * la[i1 & 7]);
                  if ((i0 > ia[i1 & 7] ? i1 : unchecked((byte)i0)) <= (i0 | (i0 >> 1))) {
                    if (la[unchecked((byte)i0) & 7] != la[i0 & 7]) {
                      h.d = 5.25;
                      if (l0 != (long)8) {
                        ia[unchecked((int)l0) & 7] += ia[((i1 + i1) * i1) & 7];
                      }
                      int v9 = ia[(ia[i1 & 7] * (i1 - i0)) & 7];
                    }
                  }
                }
                if (l0 >= l0) {
                  long v10 = (la[ia.Length & 7] < (25L + l0) ? 17L : (la[i1 & 7] + l0));
                  i0 += (((d0 - d0) + d0) < (d0 - d0) ? i0 : i0);
                }
              }
              la[i1 & 7] = l0;
            }
            float v11 = f1;
          }
        }
        i0 = 33;
        if (la[i0 & 7] < l0) {
          int v12 = i1;
          ReadOnlySpan<int> v13 = ia;
          h.i = v13.Length;
          if (v13.Length > 3) ia[(v12 + v12) & 7] = v13[0];
        }
        if ((f1 * (float)i1) >= h.f) throw new Exception();
      } catch (Exception) {
        for (int k13 = 0; k13 < 6; k13++) {
          if ((d0 + (d0 - d0)) >= ((d0 - d0) + d0)) continue;
          long v15 = 79L;
          double v16 = (double)k13;
          if ((f1 - f1) >= 7.5f) {
            float v17 = (f0 - 5.5f);
          }
          long v18 = ((v16 + 8.25) <= v16 ? (ia[i1 & 7] == 29 ? (v15 << 8) : (v15 | v15)) : unchecked((uint)k13));
          i0 = (BitConverter.DoubleToInt64Bits((double)i0) >= 27L ? k13 : ia[i0 & 7]);
        }
      }
    } else {
      switch (unchecked((short)i0) & 3) { case 0: i0 = i1; break; case 1: f0 = (f0 * f0); goto case 0; case 2: l0 = (l0 * l0); break; }
    }
    if ((2.5f + (f0 + f0)) < (f0 + f1)) {
      if (i0 == ia.Length) {
        if (h.l <= (la[i0 & 7] * (l0 - l0))) {
          if (42 != -1) {
            ReadOnlySpan<int> v19 = n1;
            i1 = v19.Length;
            if (v19.Length > 3) h.i = v19[1];
            i1 = unchecked((byte)(i0 << 3));
          }
        }
        Span<int> v20 = ia;
        i0 = v20.Length;
        if (v20.Length > 3) i0 = v20[1];
        int v21 = (i1 * BitConverter.SingleToInt32Bits((f0 + f1)));
      } else {
        long v22 = (long)i0;
        if (((i0 >> 9) - i0) == i1) {
          if (unchecked((short)(i1 * i0)) >= ia[i0 & 7]) {
            v22 = l0;
            Span<int> v23 = ia;
            i0 = v23.Length;
            if (v23.Length > 3) h.i = v23[3];
          }
        }
      }
      long v24 = l0;
      float v25 = f0;
    }
    da[i0 & 7] = (da[(i0 - i1) & 7] * (d0 + (d0 + d0)));
    double v26 = da[(i1 * (i0 | i0)) & 7];
    ReadOnlySpan<int> v27 = h.a;
    i0 = v27.Length;
    if (v27.Length > 3) i1 = v27[1];
    long v28 = l0;
    h.r = ia.Length; return i1;
  }
  [MethodImpl(NI)] static int M9(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    switch (i1 & 3) { case 0: i0 = unchecked((byte)i1); break; case 1: f0 = f0; goto case 0; case 2: l0 = u0.l; break; }
    float v1 = u0.g;
    switch ((u0.l != l0 ? u0.hi : u0.hi) & 3) { case 0: h.i = (u0.lo << 7); break; case 1: h.f = u0.f; goto case 0; case 2: u0.l = (u0.l << 4); break; }
    h.r = (u0.hi - (u0.lo << 1)); return i1;
  }
  [MethodImpl(NI)] static double M10(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    long v1 = 69L;
    ReadOnlySpan<int> v2 = h.a;
    u0.lo = v2.Length;
    if (v2.Length > 3) u1.i = v2[1];
    long v3 = (long)ia[unchecked((int)u0.l) & 7];
    foreach (int k3 in ia) {
      if (u1.d != BitConverter.Int64BitsToDouble(27L)) break;
      if (64L <= (la[u0.lo & 7] & (u0.l & u0.l))) {
        double v5 = u0.d;
        double v6 = u0.d;
        da[u1.hi & 7] += (((u1.i < u1.hi ? u1.d : u0.d) - (u1.d - v6)) * v6);
      } else {
        double v7 = u1.d;
        int v8 = i0;
      }
      float v9 = u0.f;
      if (((u1.l >> 6) & u1.l) > ((u0.l | u1.l) * u1.l)) {
        u0.i = unchecked((byte)(k3 + u1.i));
      } else {
        ReadOnlySpan<int> v10 = h.a;
        u0.lo = v10.Length;
        if (v10.Length > 3) u1.lo = v10[2];
        double v11 = da[(u1.hi - k3) & 7];
        try {
          int v12 = (((u1.i < i0 ? u0.hi : u0.lo) + (v1 >= v1 ? u1.hi : u0.i)) & (fa[u1.i & 7] < 7.5f ? (i1 + u0.lo) : u0.hi));
          if (fa[(u1.lo | u0.hi) & 7] < (float)u1.hi) throw new Exception();
        } catch (Exception) {
          u1.f += u1.g;
          h.d += (((u1.d * u1.d) + 5.25) + 8.25);
        }
      }
      for (int k12 = 0; k12 < 6 && (v3 * u1.l) >= 95L; k12++) {
        if (u1.d != h.d) break;
        h.d = (d0 - 4.25);
        if (7.5f <= ((u1.g >= u1.f ? u0.i : u0.lo) > u1.hi ? (f1 + u0.f) : h.f)) {
          long v14 = ((long)k3 * (53L ^ h.l));
          l0 += l0;
        } else {
          double v15 = d0;
          long v16 = l0;
        }
        try {
          if (u1.lo >= ia.Length) {
            long v17 = u0.l;
          }
          if (((u1.d * u0.d) - 8.25) < ((double)u0.g * u1.d)) {
            double v18 = 2.25;
            long v19 = l0;
            f1 += f1;
          }
          if ((16L - la[u0.lo & 7]) > (u0.l ^ (u0.l << 3))) {
            ReadOnlySpan<int> v20 = n1;
            i1 = v20.Length;
            if (v20.Length > 3) u1.lo = v20[0];
          }
          if (ia[(u0.f == u1.f ? u1.lo : i1) & 7] <= ia[u0.lo & 7]) throw new Exception();
        } catch (Exception) {
          long v21 = 72L;
        }
        ReadOnlySpan<int> v22 = h.a;
        h.i = v22.Length;
        if (v22.Length > 3) i1 = v22[0];
        d0 = (u0.d - u0.d);
      }
    }
    float v23 = fa[((u0.hi << 6) * u0.hi) & 7];
    long v24 = (u0.l + v3);
    for (int k24 = 0; k24 < 5 && (d0 * d0) == u1.d; k24++) {
      if (la[BitConverter.SingleToInt32Bits(u1.g) & 7] == u1.l) {
        if (((u0.d * d0) * u1.d) < 1.25) {
          d0 += (h.d - ((u1.d - u0.d) - d0));
        } else {
          if (la[unchecked((byte)u0.hi) & 7] != BitConverter.DoubleToInt64Bits((u0.d - u1.d))) {
            if (v24 > (14L >> 7)) {
              if ((la[u0.i & 7] + v1) >= (v24 >> 2)) {
                ReadOnlySpan<int> v26 = ia;
                u0.hi = v26.Length;
                if (v26.Length > 3) u0.lo = v26[3];
                int v27 = u1.i;
                h.d += d0;
              }
            }
          }
          if (((u0.g * v23) <= u0.g ? (u0.d - u1.d) : u0.d) > ((double)u0.lo * (u1.d < d0 ? u1.d : u1.d))) {
            ReadOnlySpan<int> v28 = n1;
            u1.hi = v28.Length;
            if (v28.Length > 3) u0.i = v28[1];
            u1.d = (fa[i0 & 7] > u1.g ? u1.d : (u0.d * (u0.d * u1.d)));
          }
          if (((l0 != u0.l ? u0.g : v23) >= (u1.lo < u0.lo ? u0.g : v23) ? f1 : 4.5f) > f1) {
            long v29 = (u1.i != (85 ^ (u0.lo + u0.lo)) ? 96L : (v24 - 49L));
            double v30 = u1.d;
          }
        }
      }
      float v31 = ((h.f * v23) + BitConverter.Int32BitsToSingle((i1 >> 2)));
      long v32 = v1;
      if (7.5f >= ((u1.f + u0.g) + h.f)) {
        double v33 = 5.25;
        v31 = BitConverter.Int32BitsToSingle((u1.d <= (u0.d - u1.d) ? ia.Length : u0.hi));
        long v34 = 29L;
      } else {
        if (((d0 + d0) < BitConverter.Int64BitsToDouble(u0.l) ? la[k24 & 7] : h.l) <= BitConverter.DoubleToInt64Bits(u0.d)) {
          d0 += da[33 & 7];
          if ((u1.hi & k24) == u0.lo) {
            if ((la[u1.i & 7] + la[i1 & 7]) > ((l0 - u0.l) * (u0.l - v24))) {
              if (u1.d >= u0.d) {
                if (u0.d < (BitConverter.Int64BitsToDouble(v24) <= u0.d ? d0 : u1.d)) {
                  i1 = ia.Length;
                  if (v23 <= (float)ia[u1.hi & 7]) {
                    if (1.25 <= u0.d) {
                      long v35 = (l0 ^ ((u1.l - l0) >> 3));
                      if ((v3 + u1.l) > (u0.l * (u1.l * v35))) {
                        long v36 = v35;
                        f0 += fa[u1.lo & 7];
                        if (u1.i > ((u0.l << 2) > (u0.l >> 2) ? u1.lo : (u1.hi ^ u1.lo))) {
                          if (((u0.d * u0.d) - u1.d) != u1.d) {
                            int v37 = u0.hi;
                            v36 = v3;
                            if (ia.Length == (u0.lo << 2)) {
                              double v38 = u1.d;
                              ReadOnlySpan<int> v39 = h.a;
                              u1.lo = v39.Length;
                              if (v39.Length > 3) i1 = v39[1];
                              u0.lo = BitConverter.SingleToInt32Bits(((f0 - u0.g) + v23));
                            }
                          }
                          ReadOnlySpan<int> v40 = ia;
                          ia[k24 & 7] = v40.Length;
                          if (v40.Length > 3) u0.hi = v40[3];
                          double v41 = (u1.d * d0);
                        }
                      }
                      i1 += u1.i;
                    }
                  }
                  float v42 = (((u1.g + u1.g) * (u0.hi == i1 ? v23 : f0)) + f1);
                }
              }
              if (ia[(u1.lo >> 8) & 7] != (u1.lo ^ (k24 << 7))) {
                int v43 = i0;
              }
            }
            u1.d = u1.d;
          }
          if (unchecked((short)u1.hi) < -9) {
            if (d0 <= u1.d) {
              double v44 = da[((u1.hi & u1.lo) | unchecked((byte)u0.i)) & 7];
              v3 += la[(ia[u1.hi & 7] + (u0.i >> 1)) & 7];
            }
            h.f = f1;
          }
        }
        u0.lo = (ia[u1.lo & 7] - unchecked((byte)(u0.i - k24)));
        for (int k44 = 0; k44 < 7 && (u1.hi & u0.lo) == 62; k44++) {
          if (-3 > (u1.lo ^ 85)) break;
          u1.d = u1.d;
          u0.hi = u0.lo;
        }
      }
      long v46 = (v3 >> 2);
    }
    h.r = (ia[ia[u0.i & 7] & 7] << 5); return (u1.d - ((u0.l ^ u1.l) <= u1.l ? u0.d : (u1.d + d0)));
  }
  [MethodImpl(NI)] static long M11(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    long w0 = l0;
    double w1 = (la[(i1 <= u0.hi ? i1 : u0.lo) & 7] > l0 ? ((u0.d - d0) == (d0 - u0.d) ? 7.25 : (u0.d + u0.d)) : 6.25);
    int v1 = ((63 << 3) >> 8);
    try {
      for (int k1 = 0; k1 < 8 && u0.l == l0; k1++) {
        if ((f1 - fa[u0.hi & 7]) >= (u0.g - h.f)) break;
        int v3 = ia.Length;
        for (int k3 = 0; k3 < 6; k3++) {
          if (((w0 - w0) << 7) != h.l) continue;
          if (BitConverter.SingleToInt32Bits((f0 - u0.g)) >= i0) {
            long v5 = (long)ia[ia.Length & 7];
            f1 = f0;
          }
          ReadOnlySpan<int> v6 = n1;
          i0 = v6.Length;
          if (v6.Length > 3) v1 = v6[0];
        }
        if (((u0.f != u0.g ? u0.g : u0.g) + (u0.g - f0)) < h.f) {
          if (((u0.d - d0) + (u0.d + u0.d)) < w1) {
            if (((w1 * w1) + u0.d) == u0.d) {
              float v7 = ((u0.f + (f1 + f1)) - (h.f - (u0.f + u0.g)));
            }
            w0 = (long)(k1 >> 8);
            if (2.5f <= u0.f) {
              if ((u0.f - u0.g) > f1) {
                f0 = fa[u0.i & 7];
                int v8 = i1;
              }
            }
          }
          if (l0 > ((long)u0.hi | u0.l)) {
            Span<int> v9 = h.a;
            v1 = v9.Length;
            if (v9.Length > 3) u0.i = v9[1];
          }
          if ((BitConverter.Int32BitsToSingle(u0.i) + (f0 + u0.f)) < f1) {
            long v10 = (((long)k1 & (u0.l + u0.l)) | ((i0 == i0 ? u0.d : w1) > d0 ? 60L : (u0.l | u0.l)));
            u0.f = u0.f;
          }
        }
        double v11 = (w1 * u0.d);
      }
      if (u0.i <= 30) throw new Exception();
    } catch (Exception) {
      Span<int> v12 = n1;
      i1 = v12.Length;
      if (v12.Length > 3) u0.i = v12[1];
    }
    fa[v1 & 7] = f0;
    int v13 = v1;
    h.r = unchecked((int)l0); return l0;
  }
  [MethodImpl(NI)] static double M12(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    float w0 = fa[i0 & 7];
    for (int k0 = 0; k0 < 6 && h.f > f0; k0++) {
      if (i0 == i0) break;
      double v2 = d0;
      if (39L > la[i0 & 7]) {
        i0 += unchecked((int)(l0 + (l0 + l0)));
        long v3 = la[i1 & 7];
      }
      try {
        la[91 & 7] = l0;
        float v4 = h.f;
        float v5 = (f0 + ((v4 + v4) * fa[i1 & 7]));
        if (la[(k0 ^ i0) & 7] == la[(k0 >> 7) & 7]) throw new Exception();
      } catch (Exception) {
        if (4.25 >= ((double)w0 - 1.25)) {
          if (l0 >= l0) {
            if ((i1 - (i0 ^ k0)) == 79) {
              if (l0 < (long)i0) {
                ReadOnlySpan<int> v6 = n1;
                i1 = v6.Length;
                if (v6.Length > 3) i1 = v6[2];
              }
              if (h.l <= l0) {
                v2 = (da[ia[k0 & 7] & 7] * ((long)k0 != (d0 > v2 ? l0 : l0) ? da[k0 & 7] : BitConverter.Int64BitsToDouble(l0)));
                h.l += l0;
                float v7 = (((f0 + f1) + (f1 - w0)) + BitConverter.Int32BitsToSingle(18));
              }
            }
          }
          Span<int> v8 = n1;
          h.i = v8.Length;
          if (v8.Length > 3) i0 = v8[2];
        }
      } finally {
        ReadOnlySpan<int> v9 = n1;
        ia[(k0 + i1) & 7] = v9.Length;
        if (v9.Length > 3) i0 = v9[2];
        float v10 = h.f;
      }
      h.d = h.d;
      foreach (int k10 in ia) {
        if (v2 != v2) continue;
        try {
          if (l0 > la[k0 & 7]) {
            long v12 = (l0 - l0);
            d0 += BitConverter.Int64BitsToDouble(l0);
          }
          l0 += l0;
          if (w0 == ((f1 - f0) + w0)) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if (h.l <= (unchecked((uint)i1) >= l0 ? la[i0 & 7] : (i1 > k10 ? l0 : l0))) {
            i0 += (k10 | (44 << 3));
            if (f1 >= w0) {
              i1 += (i0 << 4);
              if (h.l <= l0) {
                if (((d0 + v2) * (k0 == i0 ? d0 : d0)) <= v2) {
                  if (7.25 <= ((f1 + w0) < (w0 - w0) ? v2 : (k0 == k10 ? d0 : v2))) {
                    ReadOnlySpan<int> v13 = h.a;
                    i1 = v13.Length;
                    if (v13.Length > 3) i0 = v13[0];
                  }
                }
                l0 = l0;
              }
              h.i += (k0 + ia.Length);
            }
          }
        }
        int v14 = (ia[unchecked((byte)i1) & 7] << 2);
        if (ia[i0 & 7] == BitConverter.SingleToInt32Bits((f1 - f1))) {
          long v15 = la[v14 & 7];
          d0 = v2;
        }
        try {
          if ((double)f1 == BitConverter.Int64BitsToDouble((l0 >> 3))) {
            float v16 = w0;
            if (w0 < 7.5f) {
              if (f1 > fa[i1 & 7]) {
                i0 = i0;
                l0 = l0;
              }
            }
          }
          if (BitConverter.DoubleToInt64Bits((d0 + v2)) > l0) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          double v17 = (((v2 * v2) * (v2 + d0)) * v2);
        }
      }
    }
    la[(i1 << 9) & 7] = (h.l + ((long)i1 + unchecked((uint)i0)));
    if ((fa[i0 & 7] * BitConverter.Int32BitsToSingle(i1)) <= f0) {
      l0 = (l0 * (l0 & BitConverter.DoubleToInt64Bits(d0)));
    }
    if (l0 < (l0 - la[i0 & 7])) {
      float v18 = f1;
    }
    int v19 = (i0 >> 8);
    double v20 = d0;
    h.f = w0;
    h.r = i0; return d0;
  }
  [MethodImpl(NI)] static double M13(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    double w0 = h.d;
    int w1 = ia.Length;
    u1.hi += ia[unchecked((int)(u1.l << 6)) & 7];
    u0.l += u1.l;
    foreach (int k0 in ia) {
      u1.l = la[u0.i & 7];
      double v2 = w0;
    }
    h.r = ia[(u0.lo >> 5) & 7]; return (double)fa[ia.Length & 7];
  }
  [MethodImpl(NI)] static int M14(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    for (int k0 = 0; k0 < 3; k0++) {
      double v2 = (d0 + d0);
      ReadOnlySpan<int> v3 = ia;
      i1 = v3.Length;
      if (v3.Length > 3) i1 = v3[0];
      for (int k3 = 0; k3 < 5; k3++) {
        if (h.l <= u0.l) {
          v2 = (((u0.f - f0) < (u0.f - u0.g) ? v2 : (u0.d * d0)) - h.d);
          if (ia[i0 & 7] > u0.lo) {
            h.d = u0.d;
          }
        }
        if (BitConverter.DoubleToInt64Bits((d0 * d0)) <= la[ia[u0.i & 7] & 7]) {
          double v5 = da[(ia.Length + i1) & 7];
          long v6 = ((u0.l - u0.l) - l0);
        }
      }
      for (int k6 = 6; k6 > 0; k6--) {
        if (l0 > u0.l) break;
        if (BitConverter.DoubleToInt64Bits(h.d) > (u0.l << 2)) {
          if ((u0.d * da[k0 & 7]) <= v2) {
            double v8 = v2;
            if (u0.i < u0.hi) {
              if (BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(u0.d)) < BitConverter.Int64BitsToDouble((u0.l ^ l0))) {
                if ((k0 + ia[u0.i & 7]) < (u0.lo ^ k6)) {
                  int v9 = u0.lo;
                  int v10 = ia.Length;
                }
              }
              if (((u0.i - u0.hi) * (u0.lo >> 5)) != ia.Length) {
                if (u0.f == u0.f) {
                  if (f0 >= f1) {
                    if (u0.g >= f0) {
                      if (v8 != da[(i1 + i0) & 7]) {
                        if (h.d == 4.25) {
                          if (u0.l <= (BitConverter.DoubleToInt64Bits(u0.d) + la[k0 & 7])) {
                            f0 = u0.f;
                          }
                          if (u0.l < (u0.d >= (u0.d + v2) ? u0.l : l0)) {
                            h.i = u0.lo;
                            if (u0.f < u0.f) {
                              double v11 = d0;
                              if (u0.l != (l0 + u0.l)) {
                                u0.i = (ia.Length >> 2);
                                if (u0.f == u0.f) {
                                  da[(u0.lo >> 5) & 7] = h.d;
                                  i1 += (u0.hi & u0.i);
                                  float v12 = (fa[u0.lo & 7] + u0.f);
                                }
                                int v13 = u0.lo;
                              }
                              i1 = ia[k0 & 7];
                            }
                          }
                          if (((u0.l >> 9) >= (l0 >> 1) ? (f1 * u0.f) : BitConverter.Int32BitsToSingle(k0)) > ((u0.f * u0.g) - f0)) {
                            if (la[u0.hi & 7] != u0.l) {
                              i0 += u0.hi;
                            }
                          }
                        }
                      }
                    }
                    u0.i = u0.hi;
                  }
                  double v14 = (double)f0;
                  la[(u0.hi < u0.i ? k6 : i1) & 7] += (38L ^ (l0 ^ 17L));
                }
              }
              int v15 = ia[u0.i & 7];
            }
            if (u0.g != fa[unchecked((short)i0) & 7]) {
              long v16 = (u0.l >> 4);
              int v17 = (i1 & ia.Length);
              ReadOnlySpan<int> v18 = h.a;
              u0.i = v18.Length;
              if (v18.Length > 3) ia[u0.lo & 7] = v18[3];
            }
          }
        }
        u0.f = (2.5f + u0.f);
        ReadOnlySpan<int> v19 = n1;
        u0.i = v19.Length;
        if (v19.Length > 3) h.i = v19[1];
      }
      if ((la[u0.hi & 7] - (f1 >= f0 ? u0.l : u0.l)) != la[(u0.lo - u0.lo) & 7]) {
        long v20 = (u0.l >> 7);
        d0 = u0.d;
        int v21 = (u0.l <= (78L ^ v20) ? k0 : (i0 - u0.hi));
      }
    }
    if (u0.lo > u0.lo) {
      double v22 = h.d;
      if ((ia[i0 & 7] * (u0.i << 3)) <= (ia[i0 & 7] | i1)) {
        int v23 = ia[(ia.Length - ia.Length) & 7];
        switch ((i0 << 9) & 3) { case 0: ia[(u0.lo | u0.hi) & 7] = ia[u0.hi & 7]; break; case 1: f1 = (u0.f * f0); goto case 0; case 2: l0 = la[u0.lo & 7]; break; }
      }
      fa[22 & 7] = (u0.i == u0.i ? h.f : u0.f);
    } else {
      u0.f = (u0.f + 5.5f);
      u0.f = u0.f;
    }
    for (int k23 = 0; k23 < 7 && (u0.d + u0.d) <= 4.25; k23++) {
      if ((3 + k23) >= 76) break;
      double v25 = da[ia.Length & 7];
      for (int k25 = 0; k25 < 4; k25++) {
        if (u0.l <= (1.25 < h.d ? h.l : (l0 | l0))) break;
        if ((double)h.f >= da[ia[u0.hi & 7] & 7]) {
          i1 = ((k23 + u0.lo) * u0.hi);
          d0 = (7.25 * d0);
          u0.f += (l0 <= (la[u0.hi & 7] & (u0.l ^ u0.l)) ? fa[u0.i & 7] : 4.5f);
        }
        float v27 = f1;
      }
      if (u0.l <= (la[u0.lo & 7] >> 6)) {
        if ((fa[u0.i & 7] + u0.f) <= (9.5f * 9.5f)) {
          ReadOnlySpan<int> v28 = h.a;
          u0.i = v28.Length;
          if (v28.Length > 3) u0.lo = v28[1];
          ReadOnlySpan<int> v29 = ia;
          u0.i = v29.Length;
          if (v29.Length > 3) i1 = v29[1];
        }
        for (int k29 = 4; k29 > 0; k29--) {
          if (f1 >= (f1 + (u0.g - f1))) continue;
          double v31 = ((1.25 * u0.d) + u0.d);
          long v32 = ((94L >> 2) | u0.l);
          if (u0.l <= (66L | (u0.l - u0.l))) {
            if (u0.hi != ((u0.i + u0.i) * u0.lo)) {
              int v33 = k23;
            }
          }
        }
        if (u0.lo < i0) {
          float v34 = f1;
        }
      }
      foreach (int k34 in ia) {
        if (((d0 * v25) > h.d ? d0 : da[k34 & 7]) > 2.25) continue;
        if (fa[k34 & 7] < u0.f) {
          ReadOnlySpan<int> v36 = ia;
          u0.hi = v36.Length;
          if (v36.Length > 3) i1 = v36[3];
          if (((i1 & i1) > (k34 - u0.hi) ? (u0.f - u0.g) : f0) == fa[(u0.lo ^ k23) & 7]) {
            if ((u0.l | u0.l) == 34L) {
              if (ia[(u0.hi - u0.lo) & 7] < ((u0.lo >> 2) ^ 53)) {
                float v37 = u0.f;
              }
              if (((f0 - u0.g) * fa[u0.hi & 7]) != (h.f - 1.5f)) {
                i1 = ia[u0.hi & 7];
                if ((long)(u0.d >= u0.d ? k34 : u0.hi) <= h.l) {
                  if (h.d != ((k23 <= i0 ? v25 : d0) + v25)) {
                    long v38 = (((u0.l + u0.l) & (u0.l + u0.l)) & u0.l);
                    if (unchecked((int)la[k23 & 7]) != ((i1 + u0.lo) ^ unchecked((short)u0.i))) {
                      f1 = u0.f;
                    }
                  }
                  f0 = fa[6 & 7];
                  float v39 = (i1 > ((u0.f + u0.f) < fa[k34 & 7] ? u0.i : (i0 * i0)) ? ((f0 + u0.f) - f0) : u0.f);
                }
              }
            }
          }
          h.l = l0;
        }
        if (((l0 | u0.l) >> 4) <= 45L) {
          if (BitConverter.Int32BitsToSingle(ia[u0.hi & 7]) >= ((float)u0.i * f0)) {
            if (((k23 * i0) | i0) > (BitConverter.SingleToInt32Bits(u0.f) * ia[k34 & 7])) {
              if (33L < BitConverter.DoubleToInt64Bits((v25 * v25))) {
                if (6.25 != ((u0.d * d0) >= u0.d ? da[u0.hi & 7] : (u0.d + u0.d))) {
                  u0.l += unchecked((uint)(ia.Length >> 7));
                  float v40 = h.f;
                  l0 = ((u0.g > (f1 * u0.f) ? (u0.l - l0) : (u0.l << 7)) | h.l);
                }
                float v41 = (float)BitConverter.SingleToInt32Bits(fa[u0.hi & 7]);
                double v42 = (u0.d + ((d0 + u0.d) + d0));
              }
            }
            float v43 = (u0.f + u0.f);
          }
          if (((k34 + i0) ^ ia.Length) != i1) {
            long v44 = 5L;
            if ((9.5f * u0.g) <= u0.g) {
              fa[ia[i0 & 7] & 7] += h.f;
            }
            if (43L >= (long)u0.i) {
              long v45 = h.l;
            }
          }
        }
        int v46 = u0.lo;
        v25 = u0.d;
      }
      if ((unchecked((uint)u0.i) <= BitConverter.DoubleToInt64Bits(u0.d) ? (u0.l << 2) : u0.l) >= 30L) {
        d0 = (da[(u0.hi | u0.i) & 7] + (da[i0 & 7] + h.d));
        if (f1 > ((u0.f * u0.f) * (float)u0.i)) {
          fa[u0.hi & 7] += fa[97 & 7];
        }
      }
    }
    for (int k46 = 0; k46 < 5; k46++) {
      double v48 = u0.d;
      i1 = ((unchecked((byte)u0.hi) * i0) >> 3);
      if ((u0.i >> 3) == ((i0 >> 8) | (i0 & u0.i))) {
        switch ((u0.f > u0.g ? i1 : u0.lo) & 3) { case 0: u0.hi = unchecked((byte)u0.hi); break; case 1: f0 = fa[u0.lo & 7]; goto case 0; case 2: u0.l = u0.l; break; }
        foreach (int k48 in ia) {
          if (37L < (long)(u0.hi ^ u0.hi)) {
            if ((d0 - u0.d) <= (7.25 * u0.d)) {
              if (u0.l < la[u0.hi & 7]) {
                if (ia.Length >= unchecked((short)(i1 - u0.i))) {
                  if ((u0.lo * u0.lo) <= (u0.lo & ia[u0.hi & 7])) {
                    if (u0.d != (63L == -8L ? (u0.g <= f1 ? d0 : u0.d) : d0)) {
                      i0 = (((l0 & l0) == h.l ? (u0.lo << 1) : (u0.i | u0.i)) ^ (unchecked((int)l0) & ia.Length));
                    }
                    int v50 = ((u0.hi << 2) | unchecked((byte)(u0.lo & u0.hi)));
                  }
                  u0.f = u0.g;
                }
              }
              if ((u0.i + u0.i) > ia[25 & 7]) {
                if ((BitConverter.Int32BitsToSingle(k46) + (f1 - u0.g)) == BitConverter.Int32BitsToSingle((u0.i ^ u0.hi))) {
                  ReadOnlySpan<int> v51 = ia;
                  u0.lo = v51.Length;
                  if (v51.Length > 3) u0.lo = v51[1];
                  if (d0 > 3.25) {
                    if ((float)unchecked((byte)i1) != ((u0.f + f1) * h.f)) {
                      if (((d0 != v48 ? i0 : u0.hi) < (u0.i & i0) ? u0.d : (d0 - u0.d)) >= (l0 >= (u0.l + u0.l) ? (u0.d * u0.d) : (u0.l < l0 ? d0 : u0.d))) {
                        if (77 <= u0.lo) {
                          if (h.f > (float)k46) {
                            if ((l0 * (u0.l >> 6)) <= u0.l) {
                              if (la[ia[i1 & 7] & 7] <= la[(i0 | k48) & 7]) {
                                l0 = 91L;
                                u0.f += h.f;
                                d0 = da[u0.lo & 7];
                              }
                            }
                          }
                          long v52 = (l0 << 2);
                          if ((ia[u0.hi & 7] < (i0 ^ u0.i) ? ia.Length : u0.hi) <= (u0.lo >> 8)) {
                            if (i0 <= 25) {
                              if (BitConverter.Int64BitsToDouble(l0) >= da[u0.i & 7]) {
                                da[(u0.i & u0.i) & 7] = v48;
                                if (u0.i >= (u0.lo & (i1 - u0.lo))) {
                                  if ((u0.f * fa[u0.i & 7]) != u0.f) {
                                    ReadOnlySpan<int> v53 = h.a;
                                    i0 = v53.Length;
                                    if (v53.Length > 3) u0.hi = v53[1];
                                    int v54 = BitConverter.SingleToInt32Bits(u0.g);
                                    if (((i0 ^ k46) * k48) >= u0.i) {
                                      if ((u0.i >= k48 ? (l0 != l0 ? u0.f : f1) : (k48 < k48 ? f0 : u0.f)) < (fa[u0.lo & 7] * (u0.g - u0.g))) {
                                        double v55 = 5.25;
                                      }
                                      v48 = 7.25;
                                    }
                                  }
                                  float v56 = (((f0 + f1) - (u0.g + u0.g)) * f1);
                                }
                                u0.l = (long)i1;
                              }
                              Span<int> v57 = h.a;
                              i1 = v57.Length;
                              if (v57.Length > 3) u0.i = v57[3];
                              if ((unchecked((uint)u0.i) - (v52 ^ v52)) <= v52) {
                                u0.d += v48;
                              }
                            }
                            int v58 = (u0.hi ^ BitConverter.SingleToInt32Bits((float)u0.d));
                          }
                        }
                      }
                      int v59 = i1;
                      h.f += u0.g;
                    }
                    i0 = (la[u0.i & 7] == (75L - BitConverter.DoubleToInt64Bits(u0.d)) ? (u0.i | i0) : u0.i);
                  }
                  u0.i += (u0.lo << 9);
                }
                float v60 = u0.f;
              }
            }
            float v61 = BitConverter.Int32BitsToSingle(u0.i);
            int v62 = (((k48 + u0.lo) | u0.i) ^ k46);
          }
          Span<int> v63 = ia;
          i1 = v63.Length;
          if (v63.Length > 3) u0.lo = v63[2];
          v48 = (((d0 * u0.d) * u0.d) + u0.d);
          u0.d = 5.25;
          if (ia[i1 & 7] >= (i0 + ia.Length)) {
            int v64 = u0.hi;
            if (d0 > ((u0.d + u0.d) + (u0.hi != k48 ? u0.d : d0))) {
              ia[ia[u0.lo & 7] & 7] = BitConverter.SingleToInt32Bits(fa[ia[u0.i & 7] & 7]);
              if (v64 < k46) {
                d0 = h.d;
              }
              d0 += (double)u0.f;
            }
            if (d0 != d0) {
              int v65 = u0.i;
              f1 = BitConverter.Int32BitsToSingle(82);
              d0 = (double)h.f;
            }
          }
        }
        float v66 = (float)u0.d;
      }
      h.i += 81;
    }
    if ((u0.l * 4L) >= u0.l) {
      da[(i1 << 5) & 7] = ((u0.i * u0.lo) != unchecked((short)(u0.lo << 8)) ? d0 : ((u0.d - u0.d) - (d0 + u0.d)));
    } else {
      f0 = fa[((u0.l >= l0 ? i1 : u0.hi) - i0) & 7];
      u0.d = 9.25;
    }
    float v67 = (BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(f0)) - u0.f);
    double v68 = (u0.d == (da[u0.lo & 7] - da[i0 & 7]) ? (da[u0.lo & 7] - (u0.d + u0.d)) : h.d);
    if (i0 < u0.lo) {
      int v69 = (unchecked((byte)u0.hi) == u0.hi ? u0.lo : BitConverter.SingleToInt32Bits((u0.g * f0)));
      for (int k69 = 0; k69 < 3 && (double)u0.i <= (f0 >= u0.f ? u0.d : u0.d); k69++) {
        int v71 = (u0.hi >> 9);
        if (8.5f >= 8.5f) continue;
        float v72 = ((fa[k69 & 7] * (u0.i >= u0.i ? v67 : v67)) + (fa[u0.hi & 7] * (float)d0));
        int v73 = (u0.lo ^ ia[ia[v71 & 7] & 7]);
        float v74 = (8.5f * (v72 - (u0.g + u0.g)));
        v68 = 7.25;
      }
    } else {
      if (8.25 >= (da[u0.i & 7] < BitConverter.Int64BitsToDouble(u0.l) ? v68 : da[u0.hi & 7])) {
        if (u0.l <= ((u0.l & l0) >> 7)) {
          int v75 = u0.lo;
          if (((u0.l - u0.l) * BitConverter.DoubleToInt64Bits(d0)) > ((u0.l * u0.l) - u0.l)) {
            v75 += u0.i;
            if (((i1 < v75 ? u0.d : u0.d) - da[u0.hi & 7]) == ((u0.d + u0.d) * da[i1 & 7])) {
              int v76 = u0.i;
              if (f1 <= 5.5f) {
                v76 += (v76 - v76);
              }
              long v77 = BitConverter.DoubleToInt64Bits(u0.d);
            }
          }
        }
        try {
          long v78 = u0.l;
          if (da[unchecked((byte)i1) & 7] < (ia.Length >= (u0.i | i0) ? da[u0.hi & 7] : da[u0.hi & 7])) throw new Exception();
        } catch (Exception) {
          d0 += u0.d;
        } finally {
          if (((v67 * u0.f) + (v67 + u0.f)) == fa[u0.i & 7]) {
            double v79 = h.d;
            float v80 = f1;
            u0.l += l0;
          }
        }
      }
      double v81 = (d0 + da[ia[u0.hi & 7] & 7]);
      if (u0.i < ia[(u0.lo << 5) & 7]) {
        int v82 = -9;
        fa[(u0.lo >> 4) & 7] = (4.5f - u0.g);
        for (int k82 = 0; k82 < 7; k82++) {
          long v84 = h.l;
          ReadOnlySpan<int> v85 = n1;
          h.i = v85.Length;
          if (v85.Length > 3) i0 = v85[1];
        }
      } else {
        int v86 = (33 <= ia[(u0.lo * u0.lo) & 7] ? -5 : u0.i);
      }
    }
    h.r = i0; return (32 + ia[-1 & 7]);
  }
  [MethodImpl(NI)] static int M15(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    float w0 = f0;
    float w1 = (u0.i >= u0.lo ? u0.f : f0);
    switch (u0.lo & 3) { case 0: ia[(u0.hi ^ u0.hi) & 7] = ia.Length; break; case 1: f0 = (u0.g + u0.g); goto case 0; case 2: l0 = (u0.l >> 2); break; }
    switch ((u0.lo << 6) & 3) { case 0: u0.lo = (u0.lo << 7); break; case 1: w1 = fa[i1 & 7]; goto case 0; case 2: h.l = (u0.l * u0.l); break; }
    long v1 = u0.l;
    h.r = (((i1 & u0.hi) ^ (i0 + u0.hi)) | ia[u0.i & 7]); return u0.i;
  }
  [MethodImpl(NI)] static float M16(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    double w0 = d0;
    l0 += u0.l;
    if (u0.l != (u0.l << 6)) {
      if (80 < 41) {
        double v1 = da[(2 | u0.lo) & 7];
        if ((34 + ia[u0.hi & 7]) >= ((u0.d == u0.d ? i1 : u0.i) > ia.Length ? (u0.hi >> 7) : 24)) {
          if (ia.Length == unchecked((int)u0.l)) {
            double v2 = d0;
            float v3 = ((4.5f - fa[i0 & 7]) + (f0 - f1));
          }
        } else {
          if (da[i1 & 7] < ((v1 != v1 ? v1 : u0.d) + da[i0 & 7])) {
            if (la[(v1 < u0.d ? u0.lo : u0.i) & 7] < 34L) {
              if (h.d <= w0) {
                Span<int> v4 = ia;
                u0.hi = v4.Length;
                if (v4.Length > 3) i1 = v4[1];
                if (i0 >= ((u0.hi + u0.lo) ^ ia[i1 & 7])) {
                  long v5 = u0.l;
                }
              }
              double v6 = BitConverter.Int64BitsToDouble(l0);
            }
          }
        }
      }
      try {
        f1 = h.f;
        float v7 = (float)da[(d0 <= w0 ? u0.i : u0.hi) & 7];
        int v8 = ia[29 & 7];
        if (2.5f != ((u0.g - u0.g) * h.f)) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        u0.i = unchecked((short)ia[53 & 7]);
      }
      h.d = (u0.d + h.d);
    }
    if (((u0.d * w0) - u0.d) > ((u0.d * u0.d) + da[u0.hi & 7])) {
      double v9 = d0;
      long v10 = (unchecked((uint)unchecked((byte)u0.lo)) * l0);
      switch (58 & 3) { case 0: i0 = unchecked((byte)u0.hi); break; case 1: u0.g = u0.f; goto case 0; case 2: v10 = (u0.l - l0); break; }
    } else {
      if (u0.f >= u0.f) {
        if ((fa[u0.i & 7] != (f0 * f0) ? la[i0 & 7] : l0) == u0.l) {
          float v11 = (float)ia[(u0.f == u0.g ? u0.i : u0.lo) & 7];
        }
      } else {
        int v12 = ((unchecked((byte)u0.i) - ia[u0.i & 7]) | (unchecked((byte)u0.lo) * u0.lo));
      }
      int v13 = ia[u0.i & 7];
    }
    for (int k13 = 8; k13 > 0; k13--) {
      if ((ia.Length >= ia[i0 & 7] ? (f1 + u0.f) : f1) == ((u0.d > d0 ? u0.f : u0.f) - BitConverter.Int32BitsToSingle(i0))) {
        if (((u0.g * u0.g) - u0.f) < u0.f) {
          i0 = ((u0.i << 9) + u0.lo);
        }
        long v15 = (u0.l >> 5);
        if ((double)fa[u0.i & 7] <= d0) {
          if ((u0.g + h.f) <= u0.g) {
            ReadOnlySpan<int> v16 = n1;
            i1 = v16.Length;
            if (v16.Length > 3) ia[u0.i & 7] = v16[0];
            w0 = (h.d + u0.d);
            h.i = (ia[u0.i & 7] << 8);
          }
          u0.hi += (u0.hi | unchecked((byte)(u0.hi + u0.lo)));
        }
      }
      ReadOnlySpan<int> v17 = ia;
      i1 = v17.Length;
      if (v17.Length > 3) i1 = v17[0];
      int v18 = ((i1 - (u0.l <= l0 ? u0.i : u0.hi)) >= u0.i ? (u0.i <= (u0.hi >> 4) ? 75 : 70) : ia.Length);
      double v19 = d0;
    }
    long v20 = (unchecked((uint)(u0.lo * u0.hi)) | l0);
    h.r = ia[ia[ia[u0.i & 7] & 7] & 7]; return (fa[u0.lo & 7] - 9.5f);
  }
  [MethodImpl(NI)] static int M17(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    double w0 = u0.d;
    l0 += ((float)u0.i <= u0.g ? l0 : (l0 | l0));
    for (int k0 = 0; k0 < 2; k0++) {
      if (u0.l < (u0.lo <= u0.i ? (u0.f <= f0 ? u0.l : u0.l) : 79L)) continue;
      if (da[(k0 - u0.hi) & 7] >= (da[u0.i & 7] + (w0 + u0.d))) {
        double v2 = da[(u0.i & 64) & 7];
      }
      int v3 = BitConverter.SingleToInt32Bits((unchecked((int)u0.l) <= u0.lo ? (float)u0.i : fa[i1 & 7]));
    }
    Span<int> v4 = h.a;
    i1 = v4.Length;
    if (v4.Length > 3) u0.lo = v4[0];
    i0 += BitConverter.SingleToInt32Bits(h.f);
    f1 = u0.f;
    h.r = i0; return (((u0.hi ^ u0.i) - i0) ^ 96);
  }
  [MethodImpl(NI)] static long M18(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    long v1 = la[i0 & 7];
    long v2 = la[(59 | (i1 << 7)) & 7];
    double v3 = d0;
    if ((d0 * d0) != BitConverter.Int64BitsToDouble((l0 | v2))) {
      for (int k3 = 0; k3 < 6; k3++) {
        long v5 = la[(i1 >> 7) & 7];
        int v6 = i1;
      }
      float v7 = 9.5f;
      for (int k7 = 0; k7 < 4; k7++) {
        if (8.5f != ((f1 > f1 ? f0 : f1) - f1)) break;
        i1 += 65;
        try {
          i1 += (BitConverter.SingleToInt32Bits((v7 * f1)) & k7);
          if (((long)i0 >> 9) <= (v2 ^ l0)) throw new Exception();
        } catch (Exception) {
          if (da[unchecked((byte)k7) & 7] < ((f1 + f0) <= BitConverter.Int32BitsToSingle(i1) ? h.d : (v3 * d0))) {
            float v9 = fa[ia[(k7 + i0) & 7] & 7];
            i0 = i0;
            v3 = da[(i1 - i0) & 7];
          }
        } finally {
          f1 += ((fa[i1 & 7] * (f0 - f1)) - (f0 * 6.5f));
        }
      }
    }
    h.d += v3;
    float v10 = f0;
    fa[(i0 ^ i0) & 7] = (float)v3;
    int v11 = (i0 ^ unchecked((byte)unchecked((byte)i0)));
    h.r = ia[(i0 * i1) & 7]; return l0;
  }
  [MethodImpl(NI)] static int M19(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    da[(u0.hi | i1) & 7] += ((2.25 + u0.d) + (3.25 - (d0 <= u0.d ? u0.d : u0.d)));
    u0.f = ((BitConverter.Int32BitsToSingle(i1) + 8.5f) - ((float)u0.d - fa[u0.hi & 7]));
    switch (u0.hi & 3) { case 0: u0.lo = (u0.i | i0); break; case 1: u0.g = (f0 * u0.g); goto case 0; case 2: l0 = (u0.l * u0.l); break; }
    long v1 = (la[u0.lo & 7] - u0.l);
    da[(u0.lo & i0) & 7] = d0;
    h.r = unchecked((int)u0.l); return i1;
  }
  [MethodImpl(NI)] static double M20(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    float v1 = (fa[(f1 == f0 ? i1 : i1) & 7] + BitConverter.Int32BitsToSingle(i0));
    double v2 = d0;
    long v3 = l0;
    if (v1 != (float)h.d) {
      int v4 = ia.Length;
    } else {
      for (int k4 = 0; k4 < 3; k4++) {
        if (f0 >= fa[k4 & 7]) break;
        int v6 = i1;
        for (int k6 = 0; k6 < 8 && BitConverter.DoubleToInt64Bits(d0) != (v3 + v3); k6++) {
          float v8 = (((v1 + f0) + f0) < (h.d > da[i0 & 7] ? (v1 - v1) : (f1 * v1)) ? fa[(k6 << 4) & 7] : BitConverter.Int32BitsToSingle((i1 & v6)));
          la[(k6 & i1) & 7] = v3;
          double v9 = (d0 * v2);
          long v10 = l0;
          Span<int> v11 = n1;
          v6 = v11.Length;
          if (v11.Length > 3) v6 = v11[2];
        }
        for (int k11 = 0; k11 < 8; k11++) {
          if ((double)(float)i0 != v2) break;
          int v13 = (i0 * (v6 | (k11 & k11)));
          int v14 = ia[k11 & 7];
          int v15 = ia.Length;
          if (l0 <= (BitConverter.DoubleToInt64Bits(d0) * 58L)) {
            long v16 = (10L + la[i1 & 7]);
          }
        }
        ReadOnlySpan<int> v17 = h.a;
        v6 = v17.Length;
        if (v17.Length > 3) v6 = v17[0];
      }
    }
    long v18 = la[ia[i0 & 7] & 7];
    switch (unchecked((byte)i0) & 3) { case 0: h.i = (i1 << 4); break; case 1: f0 = (v1 - f0); goto case 0; case 2: v18 = (v18 * v18); break; }
    h.r = i1; return da[((d0 - d0) != BitConverter.Int64BitsToDouble(l0) ? i0 : i0) & 7];
  }
  [MethodImpl(NI)] static long M21(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    int v1 = ((u0.lo >> 7) + unchecked((short)(u0.i << 3)));
    switch (ia[u0.i & 7] & 3) { case 0: u0.hi = (u0.l > l0 ? u0.i : u0.lo); break; case 1: u0.f = (u0.g - f0); goto case 0; case 2: l0 = (u0.l << 9); break; }
    la[(u0.i + u0.hi) & 7] = 27L;
    h.r = u0.i; return (h.l + (long)(u0.lo << 7));
  }
  [MethodImpl(NI)] static double M22(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    if ((d0 + (d0 + d0)) < (d0 * (f0 <= f1 ? d0 : d0))) {
      int v1 = i1;
      for (int k1 = 0; k1 < 5; k1++) {
        if ((double)(f0 * f0) <= (double)i1) break;
        for (int k2 = 4; k2 > 0; k2--) {
          i0 = ia.Length;
          long v4 = l0;
          Span<int> v5 = h.a;
          v1 = v5.Length;
          if (v5.Length > 3) i0 = v5[1];
          double v6 = da[i1 & 7];
        }
        if ((la[v1 & 7] == l0 ? ia[v1 & 7] : unchecked((short)i0)) >= (unchecked((short)k1) ^ i1)) {
          if (i1 > 64) {
            d0 += h.d;
          }
          double v7 = d0;
          l0 = (long)i1;
        } else {
          if (f1 != f0) {
            if (l0 > l0) {
              if ((unchecked((byte)v1) > (d0 > d0 ? v1 : k1) ? (k1 & v1) : (k1 ^ v1)) < (k1 ^ 74)) {
                f1 = (fa[(d0 < d0 ? i0 : i1) & 7] - (f0 * fa[i1 & 7]));
                d0 += d0;
              }
              long v8 = l0;
            }
          }
        }
        int v9 = ia.Length;
        f0 = fa[i0 & 7];
        if ((da[k1 & 7] - (d0 - d0)) >= (double)(f1 + f1)) {
          f1 += f0;
          if ((double)f0 >= ((k1 >> 3) > ia.Length ? da[v1 & 7] : (d0 * d0))) {
            f1 = fa[ia.Length & 7];
            int v10 = i1;
          }
          ReadOnlySpan<int> v11 = n1;
          i1 = v11.Length;
          if (v11.Length > 3) v9 = v11[0];
        }
      }
    } else {
      int v12 = (i0 * ia.Length);
      v12 += ((ia[v12 & 7] ^ (i1 != v12 ? v12 : i1)) * unchecked((int)(l0 | l0)));
    }
    ia[52 & 7] = i1;
    for (int k12 = 0; k12 < 2; k12++) {
      if ((f1 + f1) >= ((i1 < i0 ? f0 : f0) + (f1 - f1))) continue;
      for (int k13 = 0; k13 < 6; k13++) {
        if (6.5f < fa[(i0 + i0) & 7]) break;
        if (fa[i0 & 7] <= f1) {
          int v15 = k12;
          d0 = (double)i0;
        }
        if ((f1 + f0) == f0) {
          if ((l0 & (l0 << 4)) <= la[k13 & 7]) {
            if (((l0 ^ l0) | l0) < (l0 - (d0 <= d0 ? l0 : l0))) {
              long v16 = l0;
              if (k12 < unchecked((int)40L)) {
                f0 = ((float)(d0 - d0) - fa[(i1 >> 7) & 7]);
                long v17 = la[(k13 - i1) & 7];
              }
            }
            long v18 = h.l;
          }
          float v19 = BitConverter.Int32BitsToSingle(ia[i0 & 7]);
          if ((86L | 2L) != l0) {
            ReadOnlySpan<int> v20 = n1;
            i1 = v20.Length;
            if (v20.Length > 3) i1 = v20[3];
            if ((la[k13 & 7] & l0) <= ((l0 ^ l0) << 5)) {
              f0 = ((fa[i1 & 7] + (v19 * f1)) * ((f0 + f1) * f0));
              if (((d0 + d0) < 5.25 ? (k12 >> 3) : ia[k12 & 7]) == i1) {
                int v21 = i1;
              }
              if (d0 <= 3.25) {
                float v22 = f0;
              }
            }
            h.d += (d0 + (6.25 >= (f0 == f1 ? d0 : d0) ? (d0 + d0) : (i0 > i1 ? d0 : d0)));
          }
        }
        if (fa[k13 & 7] < (f0 + 8.5f)) {
          if (f1 > f0) {
            i0 = k12;
          }
          if (((f0 < f0 ? d0 : d0) - (d0 + d0)) >= 6.25) {
            if ((h.d + (d0 - d0)) < (d0 <= (d0 - d0) ? d0 : (d0 - d0))) {
              if (((k13 - i1) >> 9) >= k13) {
                if (8.5f != f0) {
                  double v23 = (double)unchecked((short)k12);
                  v23 = d0;
                }
                Span<int> v24 = n1;
                h.i = v24.Length;
                if (v24.Length > 3) i0 = v24[0];
                if (3.5f == f1) {
                  double v25 = d0;
                  int v26 = (i1 | (k12 + k13));
                  ReadOnlySpan<int> v27 = ia;
                  ia[v26 & 7] = v27.Length;
                  if (v27.Length > 3) i1 = v27[1];
                }
              }
              if (k13 == (i0 & ia.Length)) {
                int v28 = ia.Length;
                double v29 = d0;
              }
              float v30 = (((f0 + f0) - f1) * f1);
            }
            if (BitConverter.Int64BitsToDouble(la[i1 & 7]) != da[(k13 | k13) & 7]) {
              double v31 = d0;
              long v32 = (l0 * 25L);
            }
            if (BitConverter.DoubleToInt64Bits((d0 * d0)) < h.l) {
              float v33 = f0;
              long v34 = ((k12 > ia[i1 & 7] ? la[k13 & 7] : la[i1 & 7]) << 8);
              i1 = unchecked((byte)ia[ia[k12 & 7] & 7]);
            }
          }
          if (((k13 & k13) * (k12 + i0)) >= i1) {
            int v35 = (((k13 >> 9) | (i1 * i0)) & ((k12 * i1) & (k13 | k12)));
            if ((i1 * k13) < unchecked((short)(i1 * i0))) {
              i1 = ia[i0 & 7];
              int v36 = unchecked((int)la[(v35 >= v35 ? i0 : i1) & 7]);
            }
            ReadOnlySpan<int> v37 = ia;
            i0 = v37.Length;
            if (v37.Length > 3) i1 = v37[2];
          }
        }
      }
      switch (73 & 3) { case 0: i0 = (i1 + i1); break; case 1: f0 = h.f; goto case 0; case 2: la[i0 & 7] = l0; break; }
    }
    double v38 = (((d0 - d0) + (d0 + d0)) + 1.25);
    h.r = ((unchecked((byte)i0) ^ (i1 | i0)) & (ia.Length ^ (i0 >> 7))); return d0;
  }
  [MethodImpl(NI)] static float M23(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    if (u0.l < (BitConverter.DoubleToInt64Bits(u1.d) << 1)) {
      l0 = u0.l;
    }
    if (((u1.d * u1.d) * u0.d) < da[u1.lo & 7]) {
      float v1 = ((u1.g * h.f) * u0.g);
    }
    h.d = (da[u1.lo & 7] + u0.d);
    u1.lo = ((ia[u1.lo & 7] + (i0 + i0)) * ((u0.l < u1.l ? u1.lo : u0.i) & u1.hi));
    h.r = (u0.i << 6); return h.f;
  }
  [MethodImpl(NI)] static float M24(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    int v1 = (ia.Length * (u0.hi * BitConverter.SingleToInt32Bits(u1.g)));
    for (int k1 = 0; k1 < 2; k1++) {
      if ((double)(u1.f * u1.g) < d0) break;
      if ((62 | ia.Length) == (i0 >> 1)) {
        if ((ia.Length - u1.hi) > unchecked((int)(long)u0.i)) {
          float v3 = u1.f;
          int v4 = (ia.Length >> 7);
        }
      } else {
        switch (u0.hi & 3) { case 0: i1 = (u0.d != u0.d ? u1.hi : k1); break; case 1: f1 = f1; goto case 0; case 2: h.l = h.l; break; }
        float v5 = u1.g;
        float v6 = f1;
      }
      long v7 = u0.l;
      h.d += u0.d;
      Span<int> v8 = ia;
      v1 = v8.Length;
      if (v8.Length > 3) h.i = v8[0];
    }
    double v9 = u1.d;
    for (int k9 = 5; k9 > 0; k9--) {
      if ((long)unchecked((int)u0.l) < (la[i1 & 7] ^ unchecked((uint)u0.i))) continue;
      if (u0.d >= ((u1.d + u0.d) + u0.d)) {
        l0 += (unchecked((uint)u1.lo) ^ u1.l);
      } else {
        float v11 = fa[(i1 >> 2) & 7];
      }
      int v12 = ia.Length;
      int v13 = u0.i;
      u1.d += u0.d;
      l0 = la[-2 & 7];
    }
    if (h.f == 6.5f) {
      for (int k13 = 0; k13 < 8; k13++) {
        double v15 = (4.25 + u0.d);
        if ((v9 * h.d) >= (da[v1 & 7] * (u0.f <= u1.f ? u0.d : d0))) continue;
        double v16 = u1.d;
        long v17 = (((long)u1.lo - (l0 | u0.l)) - (u1.l + (l0 ^ u0.l)));
      }
      l0 = (17L != l0 ? u0.l : ((u0.l | l0) + (u0.l & u0.l)));
      double v18 = (2.25 * ((u1.hi >= u1.hi ? u0.d : u1.d) * u0.d));
    }
    switch ((u1.lo << 3) & 3) { case 0: u0.lo = (i0 + u0.lo); break; case 1: fa[v1 & 7] = BitConverter.Int32BitsToSingle(u0.hi); goto case 0; case 2: l0 = (l0 ^ u1.l); break; }
    i0 += (i0 + ((u1.hi << 8) - BitConverter.SingleToInt32Bits(u0.g)));
    u1.i = ia[ia[(u0.lo << 4) & 7] & 7];
    h.r = (u0.i + (BitConverter.SingleToInt32Bits(u1.f) ^ u0.lo)); return (55 >= ia[u0.hi & 7] ? u0.f : 7.5f);
  }
  [MethodImpl(NI)] static long M25(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    try {
      for (int k0 = 0; k0 < 3 && (i1 + k0) != i1; k0++) {
        for (int k1 = 0; k1 < 6; k1++) {
          if (((k1 - i1) * i0) >= i1) continue;
          f1 = 9.5f;
          double v3 = (double)ia[k0 & 7];
          if (da[(k0 - k0) & 7] == (double)(f0 * f1)) {
            f0 = 4.5f;
          }
        }
        f0 = f0;
        int v4 = ia[((i1 * k0) << 7) & 7];
        long v5 = (l0 >> 8);
        h.i += k0;
      }
      if (la[95 & 7] > ((l0 ^ l0) ^ la[i0 & 7])) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      if (f0 != f0) {
        try {
          float v6 = f0;
          if (h.d != da[(i0 * i1) & 7]) {
            float v7 = f0;
            if (da[i1 & 7] != (da[i0 & 7] - d0)) {
              da[ia.Length & 7] = h.d;
              int v8 = (i0 != i1 ? ia[BitConverter.SingleToInt32Bits(f1) & 7] : i1);
              if ((la[v8 & 7] & (d0 < d0 ? l0 : l0)) < ((l0 * l0) >> 6)) {
                int v9 = v8;
                int v10 = unchecked((byte)(i1 - (i0 - i1)));
                la[ia[v10 & 7] & 7] = (la[unchecked((byte)i1) & 7] | l0);
              }
            }
            Span<int> v11 = h.a;
            i1 = v11.Length;
            if (v11.Length > 3) i1 = v11[3];
          }
          d0 += d0;
          if ((d0 * 3.25) != h.d) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if ((81 - i1) <= i1) {
            if ((da[i0 & 7] >= (d0 + d0) ? BitConverter.DoubleToInt64Bits(d0) : (l0 & l0)) > 40L) {
              float v12 = f1;
              if (f0 == 4.5f) {
                ReadOnlySpan<int> v13 = ia;
                ia[18 & 7] = v13.Length;
                if (v13.Length > 3) h.i = v13[1];
                ReadOnlySpan<int> v14 = n1;
                i1 = v14.Length;
                if (v14.Length > 3) ia[(i1 << 3) & 7] = v14[1];
              }
              double v15 = da[i0 & 7];
            }
            i1 += ia[i0 & 7];
            long v16 = (l0 < 47L ? -5L : l0);
          }
          i0 += ia[i0 & 7];
        } finally {
          if (unchecked((int)90L) > 8) {
            if (((f1 - f1) * 7.5f) != f1) {
              if (d0 == da[(i1 + i0) & 7]) {
                if (h.f != ((f0 * f0) + f0)) {
                  float v17 = (((f1 * f1) > (f0 - f1) ? (float)i1 : h.f) + ((f1 + f0) * f0));
                  if (h.f >= f1) {
                    long v18 = l0;
                  }
                }
                if (((f0 - f0) - (f0 - f0)) <= f1) {
                  Span<int> v19 = n1;
                  i0 = v19.Length;
                  if (v19.Length > 3) h.i = v19[3];
                  if (((l0 << 3) ^ l0) < ((l0 << 3) + l0)) {
                    if (BitConverter.DoubleToInt64Bits(h.d) > 60L) {
                      if (l0 > 96L) {
                        da[unchecked((int)l0) & 7] = da[(i0 - i0) & 7];
                      }
                      long v20 = l0;
                    }
                    la[(i1 ^ i1) & 7] = unchecked((uint)((i1 & i0) | ia[i1 & 7]));
                    if (3.5f != (BitConverter.Int32BitsToSingle(i0) * (float)d0)) {
                      if (ia[(i1 * i1) & 7] != (BitConverter.SingleToInt32Bits(f1) - 66)) {
                        i0 += i0;
                        i0 += (ia[(i1 + i0) & 7] | ia[(i1 & i0) & 7]);
                        if (h.l >= la[i1 & 7]) {
                          l0 = 34L;
                          i0 = i0;
                          if (4.25 > d0) {
                            long v21 = l0;
                            double v22 = d0;
                          }
                        }
                      }
                    }
                  }
                  i0 = ia[(ia[i0 & 7] & i1) & 7];
                }
              }
            }
            if (d0 != ((d0 + d0) - d0)) {
              ReadOnlySpan<int> v23 = ia;
              i0 = v23.Length;
              if (v23.Length > 3) i0 = v23[2];
            }
            if (f0 >= (fa[i0 & 7] - 7.5f)) {
              d0 = (((double)i0 - d0) + ((d0 >= d0 ? d0 : d0) - (double)i0));
              ia[(i1 <= i0 ? i0 : i0) & 7] = i0;
              ReadOnlySpan<int> v24 = n1;
              i1 = v24.Length;
              if (v24.Length > 3) i1 = v24[0];
            }
          }
          if (i1 == (i1 + i0)) {
            f1 = f1;
          }
        }
        long v25 = la[i1 & 7];
      }
      if (BitConverter.Int64BitsToDouble(l0) <= d0) {
        if ((double)f0 > (9.25 * 9.25)) {
          if (d0 < (h.d + 5.25)) {
            if (d0 == d0) {
              h.f += ((9.5f * f1) + 5.5f);
              long v26 = la[i0 & 7];
            }
            d0 = d0;
            double v27 = BitConverter.Int64BitsToDouble(l0);
          }
          if (8.25 == da[(i1 | i1) & 7]) {
            int v28 = (i1 + ((i1 << 7) - (i0 ^ i0)));
          }
        }
        try {
          Span<int> v29 = n1;
          ia[unchecked((short)i0) & 7] = v29.Length;
          if (v29.Length > 3) ia[i0 & 7] = v29[3];
          Span<int> v30 = h.a;
          i0 = v30.Length;
          if (v30.Length > 3) ia[(i0 | i1) & 7] = v30[3];
          d0 = d0;
          if (i1 >= (i1 * unchecked((int)l0))) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if (f0 != (9.5f * f0)) {
            if (((l0 * l0) >> 1) >= l0) {
              if (h.f != f0) {
                int v31 = i0;
                if (8L >= (l0 - (l0 - l0))) {
                  if (ia[(i1 ^ v31) & 7] <= ia[(i1 <= i1 ? i1 : i0) & 7]) {
                    l0 += (((l0 * l0) ^ (l0 * l0)) | (long)70);
                    if (9.25 != (double)(f1 - f1)) {
                      if ((v31 + i1) < i1) {
                        fa[(i0 ^ i0) & 7] = (h.f - ((f0 + f0) + f1));
                        float v32 = ((5.5f * (d0 >= d0 ? f0 : f1)) - (BitConverter.Int32BitsToSingle(i1) < (f1 - f1) ? h.f : f1));
                        int v33 = i1;
                      }
                      if (h.d != d0) {
                        double v34 = (d0 + ((d0 + d0) + (d0 < d0 ? d0 : d0)));
                      }
                      long v35 = l0;
                    }
                  }
                  ReadOnlySpan<int> v36 = h.a;
                  v31 = v36.Length;
                  if (v36.Length > 3) v31 = v36[2];
                  if ((ia[i1 & 7] ^ 21) > 44) {
                    if ((float)da[i1 & 7] >= f0) {
                      if (h.d >= d0) {
                        da[(i1 | v31) & 7] = (9.25 - (3.25 - (d0 * d0)));
                      }
                    }
                    double v37 = (((d0 * d0) - d0) - ((d0 - d0) + d0));
                    v31 = v31;
                  }
                }
                long v38 = 82L;
              }
              if ((l0 | (l0 - l0)) != (l0 - la[i1 & 7])) {
                long v39 = l0;
                if (6.25 < h.d) {
                  h.f += f1;
                }
              }
            }
            fa[ia.Length & 7] = (i1 <= ia[57 & 7] ? 6.5f : (f1 * (float)d0));
          }
        }
      }
    } finally {
      if (l0 > (la[i1 & 7] | (l0 * l0))) {
        d0 += ((d0 <= d0 ? (d0 * d0) : (d0 - d0)) * d0);
      }
    }
    double v40 = (h.d - 1.25);
    f1 = ((f1 <= h.f ? (f0 - f0) : (f0 + f1)) + BitConverter.Int32BitsToSingle(i1));
    if (((i1 << 9) > i0 ? 5.5f : f0) < ((i1 << 3) != (i1 >> 9) ? f1 : (f1 * f1))) {
      la[unchecked((byte)i0) & 7] = l0;
      float v41 = ((fa[i1 & 7] + f1) * (f0 - fa[i0 & 7]));
      i0 = i0;
    }
    for (int k41 = 0; k41 < 7; k41++) {
      if (ia.Length == ((i0 - i0) + ia.Length)) break;
      if (((f1 - f0) - (f1 + f1)) < (ia.Length >= i0 ? (f0 + f1) : f0)) {
        if (l0 >= l0) {
          int v43 = i1;
        }
        h.l = ((l0 ^ (l0 + l0)) + la[(i1 << 1) & 7]);
      } else {
        int v44 = i0;
        float v45 = 5.5f;
        double v46 = ((BitConverter.Int64BitsToDouble(l0) + 9.25) * d0);
      }
      for (int k46 = 0; k46 < 8; k46++) {
        if (f1 > 7.5f) break;
        try {
          if (((k41 & i0) != (i0 & k41) ? (i0 == i0 ? f1 : f1) : h.f) <= ((l0 >= l0 ? f0 : f1) + (f0 + f0))) {
            if (l0 == (da[k41 & 7] <= BitConverter.Int64BitsToDouble(l0) ? l0 : l0)) {
              f1 = ((f1 * (d0 < v40 ? f1 : f1)) * f1);
              v40 = da[((i0 >> 7) | k46) & 7];
            }
            ReadOnlySpan<int> v48 = h.a;
            i1 = v48.Length;
            if (v48.Length > 3) i0 = v48[0];
            if (((i0 & i0) >> 9) < i1) {
              long v49 = (l0 << 4);
            }
          }
          ReadOnlySpan<int> v50 = n1;
          i0 = v50.Length;
          if (v50.Length > 3) i1 = v50[2];
          if (l0 != (l0 >> 6)) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          Span<int> v51 = ia;
          i0 = v51.Length;
          if (v51.Length > 3) h.i = v51[1];
        } finally {
          long v52 = ((h.l >> 4) + l0);
          int v53 = 26;
        }
        try {
          if (6.5f >= (f1 + f1)) {
            long v54 = la[BitConverter.SingleToInt32Bits(3.5f) & 7];
            if ((double)f1 > 8.25) {
              if ((d0 - v40) <= d0) {
                if ((d0 - d0) == BitConverter.Int64BitsToDouble((l0 * l0))) {
                  h.d = 9.25;
                  d0 = (v40 * ((double)k41 * da[k41 & 7]));
                }
                float v55 = 9.5f;
                if (((v55 * f0) + h.f) > 9.5f) {
                  l0 += (la[unchecked((byte)i1) & 7] != (BitConverter.DoubleToInt64Bits(d0) | la[k41 & 7]) ? l0 : ((long)i1 - la[i1 & 7]));
                  double v56 = (((v40 - v40) + v40) + v40);
                }
              }
            }
          }
          l0 += l0;
          if (l0 == (long)k41) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if (l0 <= -9L) {
            if ((long)6 != (h.l - 20L)) {
              if (((long)k41 >> 2) < (long)k46) {
                if (k46 >= i0) {
                  h.f = ((float)77 > (f0 * fa[i0 & 7]) ? (fa[k41 & 7] + fa[i0 & 7]) : ((f1 + f0) + f0));
                  double v57 = da[ia[(k46 & i1) & 7] & 7];
                }
                ReadOnlySpan<int> v58 = ia;
                ia[k46 & 7] = v58.Length;
                if (v58.Length > 3) i0 = v58[0];
                int v59 = i1;
              }
            }
            ReadOnlySpan<int> v60 = h.a;
            i0 = v60.Length;
            if (v60.Length > 3) i1 = v60[3];
          }
          int v61 = ia[92 & 7];
        } finally {
          long v62 = h.l;
        }
        i0 = i0;
      }
      ReadOnlySpan<int> v63 = n1;
      i0 = v63.Length;
      if (v63.Length > 3) i0 = v63[1];
    }
    float v64 = f1;
    l0 = l0;
    v40 = ((v40 + (v40 * v40)) + d0);
    h.r = i1; return l0;
  }
  [MethodImpl(NI)] static double M26(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    double w0 = ((u1.g - u1.g) < u0.f ? u1.d : (u0.d * (double)u0.i));
    float v1 = (u1.g - u0.f);
    f0 += h.f;
    float v2 = v1;
    long v3 = (la[ia.Length & 7] | h.l);
    double v4 = (d0 * u0.d);
    if ((u0.l > (u1.l ^ l0) ? u0.d : da[u1.lo & 7]) != (double)(u1.g - u0.f)) {
      v3 += u0.l;
      foreach (int k4 in ia) {
        if (ia[(u1.hi - i0) & 7] >= u1.lo) break;
        try {
          if (83 >= ((u0.i > u0.hi ? u0.i : u0.lo) & 38)) {
            int v6 = (u1.lo & u0.i);
            float v7 = (h.f + (6.5f - v1));
            u1.g += (v7 * f0);
          }
          if (u0.l == u1.l) {
            int v8 = ia[((u0.hi - i1) ^ BitConverter.SingleToInt32Bits(u0.f)) & 7];
          }
          if (((u1.i << 8) ^ u0.i) <= u1.lo) throw new Exception();
        } catch (Exception) {
          if (u1.d >= w0) {
            d0 += da[unchecked((int)la[u1.i & 7]) & 7];
            if (v4 == v4) {
              float v9 = v2;
              if (((u0.hi | k4) << 7) > 46) {
                float v10 = u0.g;
              }
              if (la[(u0.lo & u0.i) & 7] > (la[u0.i & 7] + (v3 >> 9))) {
                if (u1.g >= fa[(u1.i >> 5) & 7]) {
                  double v11 = u0.d;
                  if (ia.Length == ia[(u0.hi << 5) & 7]) {
                    double v12 = (9.25 + u0.d);
                  }
                }
                Span<int> v13 = ia;
                i1 = v13.Length;
                if (v13.Length > 3) u0.i = v13[0];
                ia[u0.hi & 7] = ia[u0.lo & 7];
              }
            }
          }
          if ((u1.l < h.l ? (u1.g - u0.g) : (u1.g * u1.f)) != BitConverter.Int32BitsToSingle((u1.hi * u0.lo))) {
            int v14 = u1.hi;
          }
        } finally {
          l0 = l0;
          u1.lo = (82 + u1.lo);
        }
        v2 += (((u0.f + v2) + u1.g) > ((float)u1.i - (u0.g - v1)) ? u0.g : 9.5f);
        if ((u0.l == u0.l ? BitConverter.Int32BitsToSingle(i1) : v1) == (1.5f - h.f)) {
          long v15 = (long)u1.hi;
          ia[u0.lo & 7] = u1.hi;
        } else {
          int v16 = (ia.Length << 7);
          ReadOnlySpan<int> v17 = n1;
          u1.lo = v17.Length;
          if (v17.Length > 3) i0 = v17[1];
          if (((v4 - u0.d) * w0) != 3.25) {
            w0 = (double)h.f;
          }
        }
        if (u1.l == l0) {
          if (unchecked((byte)(u0.l == v3 ? u1.i : u0.hi)) == (u1.hi * i1)) {
            long v18 = (u1.f == (u0.d < v4 ? (float)u1.d : (float)u1.d) ? l0 : (l0 + l0));
            u0.l = (l0 | v18);
            if (u0.l != unchecked((uint)u1.i)) {
              double v19 = (8.25 + ((u1.d - u0.d) + (u1.d + u1.d)));
              w0 = (double)(ia.Length < u1.lo ? u0.lo : 92);
              Span<int> v20 = h.a;
              ia[u1.i & 7] = v20.Length;
              if (v20.Length > 3) i1 = v20[0];
            }
          }
          if ((double)4.5f >= v4) {
            w0 += (u1.d * (double)u1.i);
          }
          if (unchecked((byte)(u1.lo | u1.hi)) != 76) {
            float v21 = u1.f;
            u0.hi += ia[u0.lo & 7];
            float v22 = v21;
          }
        }
      }
    }
    for (int k22 = 0; k22 < 9; k22++) {
      try {
        v1 = ((h.f + (v3 != u0.l ? u0.g : v1)) - (BitConverter.Int32BitsToSingle(u1.lo) * u0.g));
        float v24 = ((l0 + la[k22 & 7]) != (u1.l & la[i1 & 7]) ? u1.f : (u0.f * u0.g));
        if (u1.l != (long)(u0.hi ^ u0.i)) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        if ((ia[u1.lo & 7] >> 1) >= u0.hi) {
          long v25 = (unchecked((uint)u0.lo) - (u0.l << 4));
          u0.lo += ((u1.lo | 57) * (ia[u0.lo & 7] >> 5));
          la[(i1 + u0.i) & 7] = u0.l;
        } else {
          d0 = da[k22 & 7];
          if ((k22 << 1) <= ((u0.hi ^ u0.lo) - -5)) {
            long v26 = (u0.l - ((u0.l + u1.l) ^ la[u0.hi & 7]));
          }
          ReadOnlySpan<int> v27 = n1;
          ia[ia[u0.lo & 7] & 7] = v27.Length;
          if (v27.Length > 3) h.i = v27[0];
        }
        if (((i1 >= u0.i ? u0.hi : u1.lo) * (i0 & u1.i)) <= u1.i) {
          if ((u0.d + 1.25) >= da[u0.lo & 7]) {
            if ((u0.g < (u0.f - u0.f) ? ia[u0.hi & 7] : (u0.i - k22)) > ia[(u1.hi ^ u0.hi) & 7]) {
              v4 += (d0 - da[ia.Length & 7]);
            }
          }
        }
      }
      long v28 = (u0.l & BitConverter.DoubleToInt64Bits(u0.d));
      float v29 = ((u0.g + (u0.f * u1.g)) * fa[4 & 7]);
    }
    if (((v4 + u1.d) * (u1.d - u0.d)) <= ((double)u1.g + u0.d)) {
      if ((double)ia.Length == v4) {
        u0.hi = ((u0.hi & (u1.hi * u0.hi)) & (u1.hi + (u0.i ^ u1.i)));
        for (int k29 = 0; k29 < 2 && h.d >= v4; k29++) {
          if (93L < (u1.f == (float)u1.hi ? u1.l : (v3 + u0.l))) continue;
          long v31 = ((u1.d > (u0.d - v4) ? v3 : u0.l) >> 8);
          if ((d0 * d0) == (double)(i0 & u1.i)) {
            if (u1.f <= (u0.f - (float)u1.i)) {
              if ((k29 << 7) <= (u1.lo | 65)) {
                ReadOnlySpan<int> v32 = n1;
                u1.hi = v32.Length;
                if (v32.Length > 3) i1 = v32[0];
              }
              if (v2 > ((f1 - u1.f) - (u0.g - f0))) {
                d0 += 3.25;
                double v33 = (u1.d + ((d0 + u0.d) * (w0 * u1.d)));
                h.f = u0.f;
              }
            }
            long v34 = u1.l;
          }
          double v35 = d0;
          v4 = (w0 * ((u1.hi * u0.lo) > ia[u1.hi & 7] ? da[u0.lo & 7] : (w0 * u0.d)));
          u0.l = (((v31 >> 6) > 89L ? u0.l : u0.l) >> 3);
        }
      } else {
        double v36 = v4;
        u1.lo = (i1 - unchecked((byte)16));
      }
      if (u1.l < (unchecked((uint)u0.hi) ^ (long)u0.hi)) {
        u1.hi += (ia.Length * 68);
        ReadOnlySpan<int> v37 = h.a;
        u1.hi = v37.Length;
        if (v37.Length > 3) i0 = v37[0];
        Span<int> v38 = ia;
        u1.lo = v38.Length;
        if (v38.Length > 3) i0 = v38[3];
      }
    }
    h.r = 63; return (w0 - (w0 * u1.d));
  }
  [MethodImpl(NI)] static double M27(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    long w0 = u0.l;
    float w1 = u0.g;
    int v1 = u0.hi;
    l0 += h.l;
    if (h.l != la[(u0.lo >> 9) & 7]) {
      try {
        if (u0.d >= (u0.d - (u0.d * u0.d))) {
          i0 = 44;
        }
        if (u0.l == ((u0.l ^ l0) & (u0.l + u0.l))) throw new Exception();
      } catch (Exception) {
        ReadOnlySpan<int> v2 = n1;
        u0.i = v2.Length;
        if (v2.Length > 3) v1 = v2[3];
        ReadOnlySpan<int> v3 = ia;
        v1 = v3.Length;
        if (v3.Length > 3) h.i = v3[0];
      }
      w0 = 74L;
      long v4 = h.l;
    }
    switch (u0.lo & 3) { case 0: h.i = v1; break; case 1: u0.g = (w0 >= u0.l ? u0.g : f0); goto case 0; case 2: w0 = u0.l; break; }
    f1 = f1;
    float v5 = u0.f;
    float v6 = (u0.f + ((w1 - w1) + (w1 - f0)));
    try {
      int v7 = (u0.hi + BitConverter.SingleToInt32Bits(u0.f));
      for (int k7 = 0; k7 < 3 && v6 != h.f; k7++) {
        int v9 = ((u0.hi <= ia[i0 & 7] ? (i0 * u0.lo) : unchecked((int)w0)) + (ia.Length & (u0.lo | i1)));
        long v10 = ((float)u0.d >= (fa[k7 & 7] - 6.5f) ? w0 : l0);
        l0 = (v10 | (99L >> 7));
        v6 = v5;
        if ((fa[u0.lo & 7] + (l0 > w0 ? u0.f : u0.f)) > v5) {
          ReadOnlySpan<int> v11 = n1;
          i0 = v11.Length;
          if (v11.Length > 3) v7 = v11[3];
        }
      }
      int v12 = (ia[v1 & 7] >> 5);
      if (h.d >= d0) throw new Exception();
    } catch (Exception) {
      if (u0.lo == BitConverter.SingleToInt32Bits((float)u0.d)) {
        if (v5 != ((f1 - u0.g) * f1)) {
          if (BitConverter.DoubleToInt64Bits((u0.d + u0.d)) == la[v1 & 7]) {
            if (ia.Length != i1) {
              i0 = (da[(u0.hi * i0) & 7] == BitConverter.Int64BitsToDouble(la[u0.hi & 7]) ? u0.i : 10);
              if (ia.Length <= ia[u0.i & 7]) {
                double v13 = (u0.d + h.d);
              }
            }
            if (unchecked((byte)u0.hi) != ((float)i1 <= u0.f ? i1 : u0.i)) {
              w0 = 65L;
              if ((15 * i1) == (u0.hi * ia[u0.i & 7])) {
                if (w0 <= u0.l) {
                  if (u0.i < (unchecked((byte)u0.i) ^ u0.lo)) {
                    int v14 = (unchecked((short)i0) & u0.hi);
                  }
                  float v15 = (float)((i0 == v1 ? d0 : u0.d) * da[u0.lo & 7]);
                }
                if (f0 <= ((u0.g * v6) + w1)) {
                  if ((BitConverter.Int32BitsToSingle(i0) - (v5 * f1)) > (float)d0) {
                    double v16 = u0.d;
                  }
                  long v17 = la[91 & 7];
                  h.d = (8.25 * d0);
                }
                if ((4.5f + w1) <= f1) {
                  double v18 = (u0.d * 9.25);
                  u0.g += ((fa[i0 & 7] * h.f) - (float)da[i1 & 7]);
                  if (-6 != ((u0.d > u0.d ? u0.lo : i1) | (u0.lo | i0))) {
                    fa[(u0.lo * i1) & 7] = 5.5f;
                    if (-1L <= w0) {
                      if (u0.l == 9L) {
                        v18 += h.d;
                      }
                      if ((da[u0.hi & 7] + (u0.d + d0)) != h.d) {
                        long v19 = la[ia[unchecked((byte)u0.hi) & 7] & 7];
                      }
                    }
                  }
                }
              }
              if ((u0.d + h.d) >= (h.d * (double)v5)) {
                long v20 = ((u0.l - (w0 + l0)) - la[ia[u0.lo & 7] & 7]);
              }
            }
          }
        }
        Span<int> v21 = n1;
        i0 = v21.Length;
        if (v21.Length > 3) u0.hi = v21[3];
        double v22 = u0.d;
      }
      for (int k22 = 0; k22 < 4 && (float)i0 != (f1 - u0.g); k22++) {
        long v24 = h.l;
        ReadOnlySpan<int> v25 = n1;
        i1 = v25.Length;
        if (v25.Length > 3) v1 = v25[0];
      }
    } finally {
      if (((long)u0.lo ^ la[u0.hi & 7]) != l0) {
        w0 = (l0 * u0.l);
        l0 = 42L;
      }
    }
    h.r = (u0.i * i0); return u0.d;
  }
  [MethodImpl(NI)] static int M28(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    double w0 = d0;
    double w1 = (d0 - ((d0 * w0) - da[i0 & 7]));
    float v1 = ((f0 * h.f) + BitConverter.Int32BitsToSingle(i0));
    double v2 = w1;
    l0 = l0;
    int v3 = (ia[i1 & 7] * (unchecked((short)i0) ^ ia[i0 & 7]));
    h.r = i1; return i1;
  }
  [MethodImpl(NI)] static double M29(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    double v1 = (double)(float)d0;
    i0 = ia.Length;
    long v2 = (la[(i0 ^ i1) & 7] << 1);
    Span<int> v3 = h.a;
    i0 = v3.Length;
    if (v3.Length > 3) i1 = v3[3];
    fa[(i0 + i0) & 7] = BitConverter.Int32BitsToSingle(ia[i1 & 7]);
    h.r = 41; return (da[(i0 + i0) & 7] * d0);
  }
  [MethodImpl(NI)] static long M30(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    float v1 = u1.g;
    h.d = d0;
    u0.l += (h.l < unchecked((uint)(i0 - u1.i)) ? l0 : u0.l);
    da[0 & 7] = (((u0.d * u0.d) + u1.d) * da[ia[u0.i & 7] & 7]);
    switch ((u0.d != d0 ? u0.lo : u0.hi) & 3) { case 0: i0 = (u1.hi >> 2); break; case 1: u0.f = (u0.f + u1.f); goto case 0; case 2: h.l = (l0 >> 7); break; }
    if (u0.l < (69L | (u1.l + u0.l))) {
      for (int k1 = 0; k1 < 7; k1++) {
        if (fa[(u0.lo + u0.hi) & 7] > (u0.f - (u0.f - u1.f))) continue;
        float v3 = f0;
        double v4 = (((u0.lo * u1.hi) == unchecked((int)u0.l) ? (d0 != u1.d ? u1.d : u1.d) : d0) - u1.d);
        foreach (int k4 in ia) {
          if (u1.g < f1) continue;
          float v6 = fa[3 & 7];
          if (u1.d > (v4 - d0)) {
            if (l0 == (la[u1.i & 7] | la[u1.lo & 7])) {
              if ((u0.d * v4) >= (u0.l != u1.l ? v4 : da[u1.hi & 7])) {
                d0 = v4;
                Span<int> v7 = ia;
                u1.lo = v7.Length;
                if (v7.Length > 3) u1.lo = v7[1];
                if (v6 != (v6 * (f1 + u0.g))) {
                  if ((unchecked((byte)u0.lo) + u1.i) >= (i1 - i1)) {
                    u1.g += (h.f * BitConverter.Int32BitsToSingle(u1.lo));
                    long v8 = u0.l;
                    if ((fa[k1 & 7] + v1) == (u0.f - v1)) {
                      Span<int> v9 = ia;
                      u1.lo = v9.Length;
                      if (v9.Length > 3) u1.i = v9[2];
                      if (u0.f <= (f0 * u1.f)) {
                        v8 += l0;
                        long v10 = unchecked((uint)64);
                      }
                    }
                  }
                }
              }
              if (u0.d >= (u1.d * u1.d)) {
                if (u0.l != (u1.l >> 8)) {
                  h.f += (((float)i1 * v6) - (u1.f * u0.f));
                  float v11 = (fa[(u1.d > u1.d ? u0.hi : u0.i) & 7] + f1);
                  double v12 = da[u1.i & 7];
                }
                if (12 >= u1.hi) {
                  fa[(i1 + u0.i) & 7] += (u0.g + u1.g);
                  if (d0 <= ((d0 >= u0.d ? u1.d : u1.d) + h.d)) {
                    if ((h.d + da[u0.i & 7]) == 5.25) {
                      if (u0.f < ((u0.l >= u0.l ? u1.g : u0.g) - (float)d0)) {
                        if (u0.l >= ((long)u1.hi ^ u0.l)) {
                          la[u1.hi & 7] = u0.l;
                          if (u1.d == ((u0.d - u1.d) + (u1.d + u1.d))) {
                            if (((u0.d * d0) < da[k4 & 7] ? (u0.l == u0.l ? v4 : d0) : da[u0.lo & 7]) >= da[u0.i & 7]) {
                              Span<int> v13 = ia;
                              u0.i = v13.Length;
                              if (v13.Length > 3) u0.hi = v13[0];
                              if (((u1.lo << 6) - (k1 ^ u0.i)) >= u1.lo) {
                                ReadOnlySpan<int> v14 = ia;
                                i1 = v14.Length;
                                if (v14.Length > 3) i0 = v14[2];
                                float v15 = h.f;
                              }
                            }
                            double v16 = h.d;
                            if (36 <= ((k1 < u1.hi ? u0.i : k4) << 9)) {
                              if (86 == u0.i) {
                                if ((h.d * (v6 < u1.f ? d0 : v4)) != (da[u1.hi & 7] * 2.25)) {
                                  long v17 = la[k4 & 7];
                                  if (v4 != ((u0.d * u1.d) * (d0 * v16))) {
                                    d0 += v4;
                                    if (i0 < ia[ia[u1.hi & 7] & 7]) {
                                      if (ia[ia[u1.hi & 7] & 7] > BitConverter.SingleToInt32Bits((u1.g == v3 ? u1.f : u0.f))) {
                                        int v18 = ((u0.i * u1.i) ^ i0);
                                        if (u1.l <= u0.l) {
                                          if (la[u1.lo & 7] <= -2L) {
                                            u1.hi += ia[u1.hi & 7];
                                          }
                                          float v19 = (u0.f - ((f0 - u1.f) + (f0 - u0.g)));
                                        }
                                      }
                                    }
                                  }
                                  if (la[(u1.i | k1) & 7] != v17) {
                                    v16 += (u1.d - (u0.d + v4));
                                    float v20 = v1;
                                    if ((k4 | u1.hi) > (ia.Length * u1.hi)) {
                                      int v21 = (unchecked((byte)unchecked((short)k4)) * unchecked((short)(u1.hi >> 9)));
                                    }
                                  }
                                }
                                double v22 = da[((v4 >= u0.d ? u1.i : u1.i) | u0.i) & 7];
                                ReadOnlySpan<int> v23 = h.a;
                                i1 = v23.Length;
                                if (v23.Length > 3) i0 = v23[1];
                              }
                              Span<int> v24 = ia;
                              u1.lo = v24.Length;
                              if (v24.Length > 3) u0.lo = v24[2];
                              if (f1 >= 6.5f) {
                                v3 += (((u0.f * v1) * 6.5f) - fa[ia[u0.lo & 7] & 7]);
                                if (v4 > ((v4 * u1.d) - h.d)) {
                                  float v25 = 7.5f;
                                  if (((u1.i - u1.hi) - BitConverter.SingleToInt32Bits(f0)) >= ia[u0.hi & 7]) {
                                    if (u0.l > 59L) {
                                      l0 += (u1.l & l0);
                                    }
                                    long v26 = ((f1 - (float)v16) != (BitConverter.Int32BitsToSingle(u1.lo) * (u0.f - u0.g)) ? l0 : 25L);
                                    if ((u1.l << 4) == u0.l) {
                                      if (((float)u0.d + (v25 * u0.g)) < u0.f) {
                                        if (v26 != la[(u0.lo >> 9) & 7]) {
                                          float v27 = (float)u1.i;
                                          long v28 = u1.l;
                                          if (v26 <= (fa[u0.hi & 7] == 7.5f ? (v26 + u0.l) : la[u0.lo & 7])) {
                                            if ((BitConverter.Int32BitsToSingle(i1) * u1.f) >= fa[i0 & 7]) {
                                              u0.i += (k1 < (unchecked((short)i1) * -8) ? ((u1.l <= v28 ? u0.i : k1) + (u1.lo ^ u1.hi)) : ia[(u1.g <= v27 ? u0.hi : i1) & 7]);
                                              float v29 = v25;
                                              u1.i += u0.lo;
                                            }
                                            Span<int> v30 = h.a;
                                            ia[(u1.hi << 9) & 7] = v30.Length;
                                            if (v30.Length > 3) h.i = v30[0];
                                            if (99L <= h.l) {
                                              int v31 = (((u0.i + u0.hi) & unchecked((int)u0.l)) | u0.i);
                                            }
                                          }
                                        }
                                        if (3.25 != u0.d) {
                                          ReadOnlySpan<int> v32 = h.a;
                                          i1 = v32.Length;
                                          if (v32.Length > 3) i1 = v32[0];
                                        }
                                      }
                                      int v33 = u1.hi;
                                    }
                                  }
                                }
                                int v34 = u1.lo;
                              }
                            }
                          }
                          if (u1.l == u0.l) {
                            double v35 = (v4 + u1.d);
                            int v36 = u1.lo;
                            if ((float)u1.i < (u0.f * (u1.g - v3))) {
                              i0 = u0.lo;
                              h.d += BitConverter.Int64BitsToDouble(u0.l);
                              if (u0.lo > u0.hi) {
                                float v37 = fa[v36 & 7];
                              }
                            }
                          }
                        }
                        if (u1.d == v4) {
                          if (da[ia.Length & 7] <= h.d) {
                            if (u0.l == u1.l) {
                              if ((k4 << 2) == (BitConverter.DoubleToInt64Bits(v4) <= (u0.l ^ l0) ? ia[u0.lo & 7] : (i0 + u0.i))) {
                                if (h.f >= 6.5f) {
                                  if ((double)u1.hi <= (u1.d + (u1.hi <= u1.lo ? u1.d : d0))) {
                                    float v38 = 1.5f;
                                    ReadOnlySpan<int> v39 = h.a;
                                    i0 = v39.Length;
                                    if (v39.Length > 3) u1.hi = v39[2];
                                    float v40 = BitConverter.Int32BitsToSingle((u0.hi << 9));
                                  }
                                }
                              }
                              long v41 = (73L <= u1.l ? u0.l : ((l0 * u1.l) << 1));
                            }
                            if (((l0 - l0) >> 5) < u0.l) {
                              if (3.5f >= v3) {
                                u0.i = (u0.hi + (96 * (u1.lo << 7)));
                                if (ia[(u1.lo + k4) & 7] == unchecked((int)BitConverter.DoubleToInt64Bits(u0.d))) {
                                  float v42 = (((u1.f - f0) + (u1.f - u1.f)) - u0.f);
                                  if (fa[(u0.i | u1.hi) & 7] >= ((u1.f * u1.g) * u0.f)) {
                                    if (u1.l == h.l) {
                                      if (((u1.l | u1.l) + (u1.l & u1.l)) >= unchecked((uint)u1.hi)) {
                                        if ((da[k4 & 7] + (u0.d * v4)) < u1.d) {
                                          if ((BitConverter.Int64BitsToDouble(l0) - (double)u1.i) <= d0) {
                                            if (ia[ia[u0.i & 7] & 7] < k4) {
                                              u1.f += 1.5f;
                                              if (((u0.l << 7) - (u1.l & u0.l)) <= (92L * (u0.l - u0.l))) {
                                                u1.l = 97L;
                                                v6 = u0.f;
                                                if (u1.g < (float)(u0.d - u0.d)) {
                                                  if ((u0.d - v4) >= (u1.d * u1.d)) {
                                                    int v43 = u1.hi;
                                                  }
                                                }
                                              }
                                              da[(u1.lo - u0.hi) & 7] = u0.d;
                                            }
                                            double v44 = ((u0.d + (double)u1.f) - u0.d);
                                          }
                                          if (h.d <= da[u0.lo & 7]) {
                                            u0.hi += 11;
                                            double v45 = u1.d;
                                            if ((fa[u1.hi & 7] - (float)u0.d) > 6.5f) {
                                              u1.l = ((long)ia[i1 & 7] != la[u0.i & 7] ? la[unchecked((byte)u1.hi) & 7] : ((u1.hi > u0.hi ? u1.l : u0.l) & h.l));
                                              if ((u0.i | -3) == ((u0.l <= l0 ? u1.lo : u0.lo) * u0.i)) {
                                                if ((u0.l & (l0 - u0.l)) <= ((l0 >= u1.l ? l0 : u0.l) - u1.l)) {
                                                  long v46 = (-5L | (u1.d < (u0.d + d0) ? 11L : (u0.l << 6)));
                                                }
                                                h.i = u0.hi;
                                              }
                                            }
                                          }
                                          u0.f = BitConverter.Int32BitsToSingle(u0.lo);
                                        }
                                        long v47 = h.l;
                                        if (28L != ((l0 * u0.l) - h.l)) {
                                          float v48 = (v1 - h.f);
                                          if (k1 != i0) {
                                            int v49 = (ia[u0.i & 7] >> 4);
                                            l0 = (90L - v47);
                                            int v50 = ((unchecked((int)u0.l) + unchecked((int)u1.l)) | v49);
                                          }
                                          v47 += la[u1.hi & 7];
                                        }
                                      }
                                      if (unchecked((uint)u0.i) == u1.l) {
                                        da[i1 & 7] = da[60 & 7];
                                      }
                                      la[u0.lo & 7] = (u0.l >> 9);
                                    }
                                    v4 = (((v3 - f0) > 6.5f ? (d0 * u0.d) : (u0.d + v4)) * ((u1.d * v4) - 7.25));
                                  }
                                }
                                i1 = ((d0 * (v4 - u0.d)) != (u0.d * (u1.d - u1.d)) ? ia[ia[u0.i & 7] & 7] : (u0.hi << 1));
                              }
                            }
                          }
                          double v51 = (BitConverter.Int64BitsToDouble((u0.l >> 3)) - (u0.d * (u1.d - u0.d)));
                          if (u0.d > v51) {
                            l0 = l0;
                          }
                        }
                        if (((k4 * u0.lo) & (k1 & k4)) == unchecked((byte)(u1.hi << 9))) {
                          if ((float)ia[k1 & 7] < f1) {
                            if (ia.Length >= unchecked((short)unchecked((short)u1.lo))) {
                              d0 = u1.d;
                              float v52 = h.f;
                              float v53 = v6;
                            }
                            i1 += (u0.i << 3);
                          }
                          if ((u0.d - u0.d) < u0.d) {
                            f0 = 8.5f;
                          }
                        }
                      }
                    }
                    if ((u1.l >> 6) >= u0.l) {
                      if (BitConverter.Int32BitsToSingle(74) <= (f1 * v3)) {
                        v4 += (h.d + v4);
                        l0 = (BitConverter.DoubleToInt64Bits((u0.d + v4)) - u1.l);
                      }
                      if (BitConverter.Int64BitsToDouble(la[u0.i & 7]) != (v4 - (v4 * d0))) {
                        if (BitConverter.DoubleToInt64Bits(u1.d) != (ia.Length > u0.lo ? u0.l : u0.l)) {
                          if (((u0.hi >= u0.hi ? u1.l : u0.l) * (l0 < u0.l ? l0 : l0)) < ((u0.l >> 1) > la[u1.i & 7] ? (u0.l * u0.l) : u1.l)) {
                            u0.lo += u1.hi;
                          }
                          if ((v6 * (d0 > u0.d ? u0.f : f0)) >= (float)da[u0.i & 7]) {
                            if ((long)ia[u1.hi & 7] >= u1.l) {
                              if ((v4 - 6.25) < (double)(k1 - u0.hi)) {
                                if ((la[u1.i & 7] < (u1.l + u1.l) ? (u1.lo + k4) : (u1.lo >> 9)) != ((u1.i ^ u1.hi) * unchecked((short)i0))) {
                                  if (ia[u1.lo & 7] < u1.i) {
                                    if (u1.l > (long)(u1.i * u0.hi)) {
                                      float v54 = u1.f;
                                      u0.i = ia[BitConverter.SingleToInt32Bits((f0 - v3)) & 7];
                                      u1.f += v54;
                                    }
                                    float v55 = (u0.g - (BitConverter.Int32BitsToSingle(k1) - (float)u0.d));
                                    if (v6 >= v1) {
                                      long v56 = 53L;
                                      if (u1.d > ((u0.lo < u0.i ? u1.d : d0) + u1.d)) {
                                        Span<int> v57 = ia;
                                        i1 = v57.Length;
                                        if (v57.Length > 3) u1.hi = v57[3];
                                        u0.d = (d0 + (da[u1.lo & 7] - (u0.d * u0.d)));
                                        if (u1.i == ((k4 * u0.i) >> 9)) {
                                          long v58 = v56;
                                          d0 = u0.d;
                                          int v59 = u1.lo;
                                        }
                                      }
                                    }
                                  }
                                  if (u1.f <= u0.g) {
                                    i0 = ((k4 >> 1) * unchecked((int)(u0.l != u0.l ? u0.l : u1.l)));
                                    h.d = u1.d;
                                    ReadOnlySpan<int> v60 = ia;
                                    ia[BitConverter.SingleToInt32Bits(v6) & 7] = v60.Length;
                                    if (v60.Length > 3) u1.hi = v60[1];
                                  }
                                  if ((ia[i0 & 7] << 2) < ((i0 << 4) - 27)) {
                                    if (7.25 <= u1.d) {
                                      if (((u1.l << 6) == (u0.l ^ u1.l) ? (l0 & u1.l) : l0) > l0) {
                                        u0.hi += i1;
                                        if (u0.d >= 6.25) {
                                          if (47 <= u0.hi) {
                                            ReadOnlySpan<int> v61 = ia;
                                            u1.i = v61.Length;
                                            if (v61.Length > 3) i0 = v61[0];
                                            float v62 = (fa[unchecked((byte)u1.i) & 7] + ((u1.i > i1 ? u1.f : u0.g) - 5.5f));
                                          }
                                        }
                                        double v63 = BitConverter.Int64BitsToDouble(u1.l);
                                      }
                                      if (u1.hi < (u0.i << 7)) {
                                        if (fa[(k1 & u1.hi) & 7] == fa[39 & 7]) {
                                          if ((v1 * fa[u0.lo & 7]) < ((u0.f + u1.f) + fa[u1.lo & 7])) {
                                            int v64 = u0.hi;
                                            if (da[k4 & 7] != v4) {
                                              u1.l = (la[(v64 & u0.i) & 7] | (u1.l * u1.l));
                                              float v65 = fa[(ia[u1.lo & 7] - u0.lo) & 7];
                                            }
                                          }
                                          if ((u0.hi >> 6) == (i1 + u1.hi)) {
                                            f1 = v6;
                                            float v66 = v1;
                                          }
                                          int v67 = (unchecked((short)(u1.i & u0.i)) & ((i1 >> 9) - u0.lo));
                                        }
                                      }
                                    }
                                  }
                                }
                                if (v4 > (u1.d == (d0 - u1.d) ? (u0.d * d0) : u1.d)) {
                                  f1 += (u0.f + fa[(u0.lo << 2) & 7]);
                                }
                                float v68 = (fa[u0.hi & 7] + (float)3.25);
                              }
                              h.f += h.f;
                            }
                          }
                        }
                      }
                    }
                  }
                }
                float v69 = (float)v4;
              }
            }
            l0 = (u0.l * (long)u1.i);
          }
          Span<int> v70 = h.a;
          ia[(u0.hi << 7) & 7] = v70.Length;
          if (v70.Length > 3) i1 = v70[2];
          if ((u0.f * u1.g) >= fa[(u0.hi << 6) & 7]) {
            if (37 == (ia[i1 & 7] | 70)) {
              da[ia.Length & 7] += ((double)v6 - 5.25);
              long v71 = u0.l;
              float v72 = 7.5f;
            }
            u1.g = BitConverter.Int32BitsToSingle(u1.lo);
            double v73 = 2.25;
          }
          v6 = (u0.g + v6);
        }
        i1 = u1.hi;
      }
      int v74 = ia.Length;
      if (u0.l == u0.l) {
        float v75 = u1.g;
        u0.hi += 23;
        int v76 = (((u0.lo + u1.hi) + ia[u0.i & 7]) << 3);
      } else {
        int v77 = u0.hi;
        if (la[(u0.i & u0.lo) & 7] <= l0) {
          float v78 = u0.f;
          int v79 = (u1.hi - i1);
        }
      }
    }
    h.r = (u0.hi << 4); return u0.l;
  }
  [MethodImpl(NI)] static double M31(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    if (u0.d > h.d) {
      da[84 & 7] = u0.d;
    }
    l0 += (long)(u1.i - u0.hi);
    try {
      try {
        ReadOnlySpan<int> v1 = ia;
        u1.i = v1.Length;
        if (v1.Length > 3) u1.hi = v1[2];
        if (u0.d >= da[ia[i0 & 7] & 7]) {
          l0 += ((u0.d - u1.d) < (double)u1.f ? la[u1.lo & 7] : h.l);
          u0.hi = (ia[(u0.lo & u1.hi) & 7] + u1.lo);
          f1 = u1.g;
        }
        d0 = u1.d;
        if (2.25 <= d0) throw new Exception();
      } catch (Exception) {
        ReadOnlySpan<int> v2 = ia;
        i1 = v2.Length;
        if (v2.Length > 3) h.i = v2[2];
        long v3 = u1.l;
      }
      h.l = 79L;
      if ((u0.f * (u1.g + u1.f)) <= u0.g) throw new Exception();
    } catch (Exception) {
      switch ((u0.hi * u1.lo) & 3) { case 0: i1 = (u1.g == f0 ? i1 : u0.lo); break; case 1: u0.g = (u0.lo != i0 ? u1.f : f0); goto case 0; case 2: l0 = l0; break; }
      for (int k3 = 0; k3 < 4 && (i0 >= k3 ? u0.g : u0.f) < fa[u0.lo & 7]; k3++) {
        u0.g += u1.f;
        int v5 = u1.hi;
        u1.hi = 70;
        for (int k5 = 0; k5 < 8; k5++) {
          u0.f = (u0.g * ((f0 + u0.g) * u0.g));
          float v7 = u0.g;
          u0.l = (u1.l << 5);
          f1 = 9.5f;
          Span<int> v8 = h.a;
          ia[(k3 <= u1.lo ? u0.hi : i1) & 7] = v8.Length;
          if (v8.Length > 3) ia[ia[k5 & 7] & 7] = v8[1];
        }
        if ((double)unchecked((byte)v5) == BitConverter.Int64BitsToDouble(h.l)) {
          v5 = u0.hi;
        }
      }
    } finally {
      u0.i = u0.hi;
    }
    la[ia[u0.hi & 7] & 7] += 91L;
    for (int k8 = 0; k8 < 7 && (u0.l << 8) == u1.l; k8++) {
      if (i1 != u1.i) break;
      switch (u1.i & 3) { case 0: i0 = (u1.lo ^ u0.i); break; case 1: u0.f = fa[u1.hi & 7]; goto case 0; case 2: u0.l = u0.l; break; }
      u1.lo = (u1.lo + unchecked((int)la[u0.lo & 7]));
      float v10 = fa[u1.i & 7];
    }
    l0 = (fa[(u1.hi | i1) & 7] < h.f ? u0.l : h.l);
    float v11 = (h.f - fa[u1.hi & 7]);
    float v12 = (l0 <= la[(u0.i * u1.lo) & 7] ? u1.g : ((u0.f - u0.f) * u1.f));
    h.r = u0.i; return ((da[u0.i & 7] - (d0 + u0.d)) + da[u0.hi & 7]);
  }
  [MethodImpl(NI)] static long M32(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    float w0 = f1;
    int w1 = 44;
    i1 = 88;
    fa[(i1 + i0) & 7] += w0;
    try {
      switch ((w1 ^ w1) & 3) { case 0: w1 = ia[w1 & 7]; break; case 1: w0 = (f0 * f1); goto case 0; case 2: la[(w1 >> 8) & 7] = 62L; break; }
      double v1 = (6.25 - (double)(f1 - f0));
      if ((l0 << 8) >= (la[i0 & 7] - (l0 | l0))) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      w1 += (i1 ^ (59 & (i1 < i0 ? w1 : i1)));
      double v2 = d0;
    }
    f0 = ((float)(d0 < d0 ? w1 : w1) * w0);
    l0 += ((h.l | la[w1 & 7]) << 3);
    h.r = ia[i1 & 7]; return 97L;
  }
  [MethodImpl(NI)] static int M33(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    Span<int> v1 = h.a;
    h.i = v1.Length;
    if (v1.Length > 3) u0.lo = v1[1];
    long v2 = l0;
    f0 += ((float)u0.hi - u0.f);
    for (int k2 = 0; k2 < 8 && (u0.g < u0.g ? u0.hi : u0.hi) > u0.i; k2++) {
      if (((long)k2 << 7) >= unchecked((uint)u0.hi)) {
        u0.lo = unchecked((byte)u0.i);
        long v4 = ((h.l * (l0 * u0.l)) - u0.l);
      }
      int v5 = (5.25 > BitConverter.Int64BitsToDouble(u0.l) ? (u0.lo + u0.i) : ((k2 & u0.i) << 1));
      int v6 = v5;
      try {
        v2 += (((v2 & l0) ^ (v2 & u0.l)) << 5);
        if ((u0.d * u0.d) > u0.d) throw new Exception();
      } catch (Exception) {
        if (((float)u0.lo * (f1 * u0.g)) > (8.5f - u0.f)) {
          if (u0.l <= h.l) {
            if (l0 != l0) {
              float v7 = (l0 == v2 ? u0.g : ((u0.g - u0.f) + (u0.g - f0)));
            }
          }
          if (((u0.d * u0.d) * (double)f1) > u0.d) {
            if (BitConverter.SingleToInt32Bits((u0.f + u0.g)) != ia.Length) {
              long v8 = 80L;
              f0 = 4.5f;
            }
            h.f = (fa[(u0.i + k2) & 7] + ((u0.f * u0.g) + u0.f));
          }
          double v9 = (((double)k2 + u0.d) * (double)u0.lo);
        } else {
          if (u0.f > u0.g) {
            fa[BitConverter.SingleToInt32Bits(u0.f) & 7] = f1;
          }
          double v10 = ((da[i0 & 7] - (double)u0.i) * BitConverter.Int64BitsToDouble(la[u0.lo & 7]));
        }
        long v11 = u0.l;
      }
      for (int k11 = 0; k11 < 4; k11++) {
        d0 += 1.25;
        da[(u0.hi << 9) & 7] += (u0.d > ((u0.d - u0.d) + d0) ? u0.d : (d0 + da[i1 & 7]));
        Span<int> v13 = h.a;
        u0.i = v13.Length;
        if (v13.Length > 3) i1 = v13[0];
        if (la[u0.i & 7] >= u0.l) break;
      }
    }
    h.r = u0.lo; return u0.hi;
  }
  [MethodImpl(NI)] static int M34(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    int w0 = ((ia.Length << 5) >> 6);
    long w1 = l0;
    switch (u0.lo & 3) { case 0: i1 = u0.lo; break; case 1: h.f = fa[i1 & 7]; goto case 0; case 2: la[u0.hi & 7] = (u0.l | u0.l); break; }
    ReadOnlySpan<int> v1 = ia;
    u0.i = v1.Length;
    if (v1.Length > 3) i1 = v1[1];
    if (((u0.d - u0.d) <= da[u0.lo & 7] ? ia.Length : ia[u0.lo & 7]) > (ia[i1 & 7] * (f0 != u0.g ? u0.i : i0))) {
      ReadOnlySpan<int> v2 = h.a;
      w0 = v2.Length;
      if (v2.Length > 3) h.i = v2[2];
    }
    int v3 = u0.lo;
    if ((v3 > u0.i ? (f1 * f1) : u0.g) != (u0.g + (u0.f > f0 ? u0.f : u0.g))) {
      switch (ia.Length & 3) { case 0: v3 = 88; break; case 1: h.f = u0.g; goto case 0; case 2: w1 = (i0 >= i0 ? u0.l : u0.l); break; }
      if (w1 == u0.l) {
        switch ((u0.i & u0.hi) & 3) { case 0: i0 = BitConverter.SingleToInt32Bits(f1); break; case 1: h.f = 8.5f; goto case 0; case 2: u0.l = (l0 << 5); break; }
        Span<int> v4 = h.a;
        u0.i = v4.Length;
        if (v4.Length > 3) i1 = v4[0];
        int v5 = ((w1 != h.l ? u0.g : (u0.f * u0.g)) == u0.g ? (58 + (u0.f < u0.f ? u0.hi : u0.hi)) : (i1 << 3));
      }
    }
    switch (i1 & 3) { case 0: v3 = -7; break; case 1: u0.f = (f1 * f0); goto case 0; case 2: u0.l = u0.l; break; }
    try {
      float v6 = ((8.5f + 2.5f) - f1);
      switch (u0.hi & 3) { case 0: i1 = ia.Length; break; case 1: v6 = (u0.f * u0.g); goto case 0; case 2: w1 = (u0.l | l0); break; }
      if (((w1 - l0) ^ (u0.l - u0.l)) > u0.l) throw new Exception();
    } catch (Exception) {
      l0 = unchecked((uint)16);
      if (u0.f == ((u0.f * u0.f) - (f0 - f0))) {
        float v7 = u0.f;
        if (67 > u0.i) {
          h.l += (((u0.l * w1) >> 8) | w1);
          long v8 = (l0 << 8);
          float v9 = (float)((v3 - u0.i) ^ u0.i);
        }
      }
    }
    h.r = u0.i; return 81;
  }
  [MethodImpl(NI)] static int M35(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    int v1 = u1.i;
    int v2 = (((u0.hi + u0.i) << 4) | (u1.lo & (u1.hi | u0.i)));
    int v3 = ia.Length;
    h.d = ((u0.d - (d0 * u0.d)) * ((u1.lo != u0.hi ? u0.d : d0) * u1.d));
    if (fa[29 & 7] < (BitConverter.DoubleToInt64Bits(u1.d) == 2L ? u1.f : u0.f)) {
      long v4 = u0.l;
    }
    i1 = (((d0 * d0) < 9.25 ? ia[u1.i & 7] : (f1 != u1.f ? u0.i : u1.hi)) | (ia[u1.hi & 7] ^ (u0.i - u0.i)));
    h.r = (i0 & (u0.lo | (i0 >> 2))); return ((BitConverter.SingleToInt32Bits(u1.f) - (u1.i - u1.lo)) | u1.lo);
  }
  [MethodImpl(NI)] static int M36(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    int w0 = i0;
    double w1 = (da[BitConverter.SingleToInt32Bits(f0) & 7] - BitConverter.Int64BitsToDouble((l0 + l0)));
    int v1 = ((30 >> 4) << 3);
    long v2 = l0;
    if ((d0 * da[v1 & 7]) > h.d) {
      foreach (int k2 in ia) {
        v1 = unchecked((int)l0);
        if (ia.Length == (k2 * unchecked((short)w0))) {
          v1 = i1;
          if (ia[i1 & 7] > ((v1 >> 9) << 1)) {
            da[v1 & 7] = w1;
          }
        }
        l0 = BitConverter.DoubleToInt64Bits(w1);
      }
      for (int k3 = 7; k3 > 0; k3--) {
        if (l0 == ((long)k3 * l0)) continue;
        if (f1 >= h.f) {
          Span<int> v5 = h.a;
          h.i = v5.Length;
          if (v5.Length > 3) v1 = v5[0];
        }
        switch (i1 & 3) { case 0: w0 = (k3 << 8); break; case 1: h.f = f1; goto case 0; case 2: v2 = l0; break; }
        int v6 = ia.Length;
        int v7 = v6;
      }
      w1 += (w1 * w1);
    }
    h.r = BitConverter.SingleToInt32Bits(f1); return (unchecked((byte)(w0 + i0)) * i0);
  }
  [MethodImpl(NI)] static float M37(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    float w0 = h.f;
    double w1 = u0.d;
    ia[ia[u0.i & 7] & 7] = ia[((w0 - u0.f) != (float)w1 ? (l0 > l0 ? u0.lo : u0.i) : (i0 * u0.i)) & 7];
    float v1 = ((f1 + (u0.f + u0.f)) * (f0 - 3.5f));
    if (6.25 > u0.d) {
      long v2 = u0.l;
      long v3 = 71L;
    }
    v1 += f1;
    switch (ia.Length & 3) { case 0: i1 = 7; break; case 1: u0.g = fa[u0.i & 7]; goto case 0; case 2: l0 = (u0.l & u0.l); break; }
    ReadOnlySpan<int> v4 = ia;
    i0 = v4.Length;
    if (v4.Length > 3) i1 = v4[1];
    for (int k4 = 0; k4 < 7; k4++) {
      long v6 = (u0.l ^ u0.l);
      double v7 = (double)u0.i;
    }
    h.r = (67 - unchecked((short)(u0.hi + i1))); return 8.5f;
  }
  [MethodImpl(NI)] static long M38(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    u0.d += (d0 + u0.d);
    switch (ia[i0 & 7] & 3) { case 0: h.i = (u0.hi >> 4); break; case 1: f1 = h.f; goto case 0; case 2: la[(u0.lo - i1) & 7] = u0.l; break; }
    if (ia.Length <= ia.Length) {
      u1.d = ((h.l > 42L ? d0 : (u0.d * u0.d)) + u1.d);
      if (((u0.d - u1.d) + d0) != (u1.d - h.d)) {
        double v1 = (d0 + ((u0.g - u1.g) <= fa[u1.lo & 7] ? u0.d : h.d));
        if (u1.l > la[(u1.i * u0.lo) & 7]) {
          long v2 = (la[(u0.hi * u0.hi) & 7] + (h.l + (u0.l * u0.l)));
        } else {
          if (7.25 == v1) {
            i0 = unchecked((int)h.l);
            if ((u1.i + ia[i1 & 7]) > u0.i) {
              long v3 = BitConverter.DoubleToInt64Bits(da[(u0.hi * i1) & 7]);
              int v4 = i1;
              u1.g += BitConverter.Int32BitsToSingle(unchecked((int)u0.l));
            }
          }
          if ((u1.g * (u1.g + u1.f)) <= ((u1.hi >> 7) != 63 ? (u0.l > u1.l ? u0.f : f0) : (u0.g * u1.f))) {
            ReadOnlySpan<int> v5 = h.a;
            u1.hi = v5.Length;
            if (v5.Length > 3) i1 = v5[2];
          }
          if (((u1.i < u1.lo ? u0.l : u1.l) & (u0.l & u0.l)) > unchecked((uint)u1.hi)) {
            Span<int> v6 = h.a;
            i1 = v6.Length;
            if (v6.Length > 3) i0 = v6[0];
            Span<int> v7 = ia;
            h.i = v7.Length;
            if (v7.Length > 3) ia[(u1.d >= v1 ? u1.lo : u1.lo) & 7] = v7[0];
            h.d += u0.d;
          }
        }
      }
      for (int k7 = 0; k7 < 3; k7++) {
        if (l0 != la[(u1.hi | u1.hi) & 7]) continue;
        if (u0.l > la[(u1.hi - u0.lo) & 7]) {
          if (h.f > fa[(u1.i * u0.hi) & 7]) {
            if (u1.f != 5.5f) {
              if (((u0.i >> 6) << 2) != 4) {
                long v9 = u1.l;
              }
              ia[u0.lo & 7] += ((i1 >> 2) + (u0.i + k7));
              double v10 = u1.d;
            }
            float v11 = u1.f;
          }
          u0.g = (fa[(u0.lo ^ u0.i) & 7] - u0.f);
          double v12 = (double)u0.f;
        }
        if (3.5f != (u1.g + 7.5f)) {
          if (u0.d == (double)(f1 + u1.g)) {
            Span<int> v13 = n1;
            u0.lo = v13.Length;
            if (v13.Length > 3) i0 = v13[2];
            u0.hi = ((i0 << 3) + (ia[i0 & 7] + (u1.i & i1)));
          }
          float v14 = (((u1.g - u0.g) + f0) <= fa[(i0 ^ i0) & 7] ? (float)da[u1.lo & 7] : (u0.f + (u0.f * f0)));
          if (i0 != u0.lo) {
            Span<int> v15 = ia;
            u0.i = v15.Length;
            if (v15.Length > 3) u0.lo = v15[3];
            long v16 = (((u1.l * u0.l) | l0) + unchecked((uint)u1.lo));
          }
        }
        long v17 = la[(ia[u0.hi & 7] * (u0.i + u1.i)) & 7];
        da[40 & 7] = u1.d;
      }
    } else {
      int v18 = (u1.lo + BitConverter.SingleToInt32Bits(fa[u0.lo & 7]));
    }
    if (u0.l == u0.l) {
      if ((da[u0.i & 7] + h.d) >= 9.25) {
        if (u1.g > 8.5f) {
          if (u1.d >= ((u0.d + u0.d) - (d0 * u0.d))) {
            int v19 = ia.Length;
            if (da[BitConverter.SingleToInt32Bits(u1.g) & 7] > ((u1.d + u1.d) * (u0.hi != u1.hi ? u0.d : u0.d))) {
              double v20 = h.d;
              if ((u0.d + (d0 * u1.d)) > u1.d) {
                f1 += fa[u1.hi & 7];
                if (ia[u1.i & 7] == unchecked((byte)41)) {
                  double v21 = ((5.25 + (u0.d + u1.d)) * u1.d);
                  long v22 = u1.l;
                  if ((f0 == fa[u1.hi & 7] ? u1.d : d0) <= da[(u1.l < u0.l ? u1.lo : i0) & 7]) {
                    if (((u1.d * u0.d) * u0.d) >= (d0 + (u1.d - v20))) {
                      long v23 = (unchecked((uint)i1) * u1.l);
                    }
                    ReadOnlySpan<int> v24 = ia;
                    v19 = v24.Length;
                    if (v24.Length > 3) v19 = v24[3];
                  }
                }
                u0.d = BitConverter.Int64BitsToDouble(la[u1.hi & 7]);
              }
              if ((long)(u1.lo | u1.i) > l0) {
                la[ia[v19 & 7] & 7] = u0.l;
                int v25 = u1.lo;
                double v26 = (u1.lo > 14 ? ((u0.d - d0) <= u1.d ? (double)u1.lo : (double)u1.f) : h.d);
              }
            }
          }
          if (h.f != fa[ia.Length & 7]) {
            if ((u0.l >> 7) > (u0.l & l0)) {
              u0.g += (((u0.i > u1.hi ? u1.f : f0) + fa[u0.hi & 7]) + ((u1.d > u1.d ? u1.f : u1.f) * (u0.f * u1.f)));
            }
            if (ia[u1.lo & 7] != u1.i) {
              if (u1.d < BitConverter.Int64BitsToDouble(l0)) {
                double v27 = (u1.g > u0.g ? h.d : 3.25);
                if (90L > ((u1.l ^ l0) | (u1.l * u1.l))) {
                  long v28 = u0.l;
                  if (((u1.lo - u0.i) ^ u0.i) < u1.lo) {
                    Span<int> v29 = h.a;
                    ia[(u0.hi * u0.hi) & 7] = v29.Length;
                    if (v29.Length > 3) ia[(u0.hi | i0) & 7] = v29[3];
                  }
                  Span<int> v30 = ia;
                  ia[u1.hi & 7] = v30.Length;
                  if (v30.Length > 3) u1.i = v30[2];
                }
                if ((double)fa[u0.i & 7] > (double)(float)u1.i) {
                  int v31 = BitConverter.SingleToInt32Bits((u0.f - f0));
                  if (unchecked((byte)ia.Length) >= ((f1 * u0.g) == (float)u1.i ? u0.hi : u1.lo)) {
                    f0 = (u1.g - f0);
                    if ((u0.l >> 2) == la[u1.i & 7]) {
                      if (da[(v27 >= d0 ? u1.i : v31) & 7] > (double)(u0.d == u1.d ? u1.lo : u1.hi)) {
                        double v32 = (((u0.d - u1.d) - (v27 + v27)) + v27);
                        if (u1.l <= h.l) {
                          if (f0 != BitConverter.Int32BitsToSingle(unchecked((int)u0.l))) {
                            u1.lo = (u0.lo != (13 | (u0.lo & v31)) ? BitConverter.SingleToInt32Bits((u0.f * u0.g)) : (ia.Length < ia.Length ? u0.hi : ia[u0.lo & 7]));
                          }
                        }
                        int v33 = 13;
                      }
                      h.d = ((u1.d - da[u1.hi & 7]) - d0);
                    }
                    float v34 = ((fa[u1.i & 7] + u0.f) * 3.5f);
                  }
                  ReadOnlySpan<int> v35 = h.a;
                  u0.i = v35.Length;
                  if (v35.Length > 3) u0.i = v35[0];
                }
              }
              int v36 = ia.Length;
              if (u1.d > (da[u1.lo & 7] * (u0.d - u1.d))) {
                if (u1.g > 6.5f) {
                  double v37 = (((u0.d * u1.d) - (u0.d - u0.d)) + BitConverter.Int64BitsToDouble(u0.l));
                  double v38 = (double)(u0.i >> 7);
                }
              }
            }
            h.f += ((float)h.d + (u1.g + (f0 + u0.f)));
          }
          ReadOnlySpan<int> v39 = n1;
          i0 = v39.Length;
          if (v39.Length > 3) h.i = v39[2];
        } else {
          long v40 = (((l0 >> 3) << 9) * u1.l);
        }
      }
    }
    h.r = u0.hi; return 66L;
  }
  [MethodImpl(NI)] static double M39(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    int w0 = u0.lo;
    float v1 = ((u0.g + (u0.f * f0)) + fa[ia[u0.i & 7] & 7]);
    if (h.l == la[(u0.lo + w0) & 7]) {
      int v2 = u0.hi;
      for (int k2 = 0; k2 < 6 && unchecked((short)u0.i) >= (u0.hi + k2); k2++) {
        if (d0 > u0.d) break;
        if (u0.f > ((f0 + u0.f) * fa[i1 & 7])) {
          if (((long)w0 >> 6) <= (u0.l * BitConverter.DoubleToInt64Bits(u0.d))) {
            int v4 = w0;
            Span<int> v5 = ia;
            u0.hi = v5.Length;
            if (v5.Length > 3) w0 = v5[0];
          }
        }
        f0 += (BitConverter.Int32BitsToSingle(49) + (fa[i1 & 7] - (u0.f + u0.g)));
        if (79L >= u0.l) {
          if ((double)(u0.l >= l0 ? f0 : u0.f) == u0.d) {
            h.f = u0.f;
            if (u0.l != ((u0.l & l0) & 70L)) {
              double v6 = u0.d;
              float v7 = ((u0.g * u0.f) - ((f0 - u0.g) + u0.f));
            }
            if (ia.Length <= 72) {
              f1 = (float)5.25;
            }
          }
          if ((d0 < (u0.d * u0.d) ? v1 : (f1 * u0.f)) != (float)(u0.d + u0.d)) {
            double v8 = (da[(u0.i & k2) & 7] * da[(w0 | i1) & 7]);
          }
          int v9 = (u0.l > ((l0 * u0.l) ^ la[u0.lo & 7]) ? (ia[w0 & 7] * u0.i) : ia.Length);
        }
        h.i = (((v1 * f1) <= (u0.g * u0.f) ? u0.i : unchecked((byte)u0.hi)) >> 9);
        ReadOnlySpan<int> v10 = n1;
        i0 = v10.Length;
        if (v10.Length > 3) h.i = v10[2];
      }
      double v11 = (double)(-6 >> 6);
    }
    ReadOnlySpan<int> v12 = ia;
    i1 = v12.Length;
    if (v12.Length > 3) h.i = v12[2];
    try {
      double v13 = 6.25;
      if (u0.f == fa[ia[u0.i & 7] & 7]) {
        for (int k13 = 2; k13 > 0; k13--) {
          if (u0.lo != (ia[w0 & 7] & u0.hi)) break;
          double v15 = 1.25;
          long v16 = ((unchecked((uint)u0.lo) | h.l) + (BitConverter.DoubleToInt64Bits(v13) * (u0.l + u0.l)));
          if (u0.lo > u0.hi) {
            int v17 = ((i1 << 8) << 9);
            double v18 = (double)u0.g;
            if (da[(v17 & k13) & 7] <= ((u0.hi == w0 ? v18 : v13) * (v13 * u0.d))) {
              if (u0.f > (float)ia.Length) {
                if (((d0 - u0.d) > h.d ? (u0.l - v16) : v16) < (u0.l << 1)) {
                  if ((fa[u0.lo & 7] - (float)v15) < u0.f) {
                    double v19 = 2.25;
                    ReadOnlySpan<int> v20 = h.a;
                    i1 = v20.Length;
                    if (v20.Length > 3) h.i = v20[0];
                    float v21 = h.f;
                  }
                  if (la[(u0.lo | u0.lo) & 7] > ((i0 * u0.i) > 96 ? 85L : l0)) {
                    i0 += (u0.i - unchecked((short)82));
                  }
                  if (i0 < v17) {
                    float v22 = ((f1 - (u0.g - v1)) + h.f);
                    if (u0.i != ((u0.i >> 8) + (u0.hi >> 4))) {
                      int v23 = u0.lo;
                      i0 = (u0.i << 6);
                    }
                    h.i = (i1 & (i0 ^ i0));
                  }
                }
                ReadOnlySpan<int> v24 = n1;
                h.i = v24.Length;
                if (v24.Length > 3) w0 = v24[0];
                if (((u0.lo + v17) >= (u0.hi - u0.hi) ? (u0.i >= u0.i ? u0.l : v16) : (long)u0.hi) == (u0.l & l0)) {
                  if (u0.d == u0.d) {
                    i1 += 79;
                  }
                  if (v15 < (h.d + u0.d)) {
                    int v25 = unchecked((int)(l0 & l0));
                  }
                }
              }
              if ((h.f * u0.f) != 2.5f) {
                if (f1 <= BitConverter.Int32BitsToSingle((u0.i << 6))) {
                  if ((i1 - BitConverter.SingleToInt32Bits(f0)) != unchecked((short)(u0.lo ^ i0))) {
                    if (ia[(k13 + k13) & 7] < BitConverter.SingleToInt32Bits((float)w0)) {
                      if ((h.l | (v16 >> 1)) == (h.f <= BitConverter.Int32BitsToSingle(u0.hi) ? u0.l : (v16 & v16))) {
                        if (da[(k13 ^ u0.hi) & 7] <= da[unchecked((byte)u0.lo) & 7]) {
                          l0 = u0.l;
                          ReadOnlySpan<int> v26 = ia;
                          w0 = v26.Length;
                          if (v26.Length > 3) w0 = v26[2];
                          float v27 = u0.f;
                        }
                        if (u0.l < u0.l) {
                          long v28 = ((ia[w0 & 7] > (u0.d < v13 ? u0.i : u0.i) ? l0 : v16) - la[unchecked((short)u0.i) & 7]);
                          if (u0.hi <= ((w0 >> 1) ^ u0.hi)) {
                            da[i1 & 7] = da[93 & 7];
                          }
                        }
                      }
                      l0 += h.l;
                      int v29 = u0.i;
                    }
                    if (v16 >= u0.l) {
                      if (6.25 == u0.d) {
                        if (unchecked((byte)ia[i0 & 7]) <= unchecked((int)(u0.l ^ l0))) {
                          h.l += v16;
                          double v30 = u0.d;
                          if ((u0.d <= v30 ? u0.d : da[u0.hi & 7]) != (da[u0.lo & 7] + (v13 * v15))) {
                            f0 = h.f;
                            if (la[u0.lo & 7] <= h.l) {
                              int v31 = w0;
                              int v32 = i0;
                              if (v1 < (u0.f - (u0.f - v1))) {
                                double v33 = BitConverter.Int64BitsToDouble((h.l & v16));
                                if (ia[(u0.lo != v17 ? u0.i : u0.hi) & 7] != (da[u0.lo & 7] <= (v18 - u0.d) ? u0.i : (w0 | u0.lo))) {
                                  if (((u0.l & u0.l) | la[v32 & 7]) < ((l0 >> 1) | h.l)) {
                                    f1 += v1;
                                  }
                                }
                                v15 = v15;
                              }
                            }
                          }
                        }
                      }
                    }
                    if (u0.d > v15) {
                      v17 = u0.i;
                      if (f0 > 7.5f) {
                        if (((l0 >= l0 ? l0 : l0) >> 7) > 98L) {
                          if (u0.g <= h.f) {
                            int v34 = u0.lo;
                            if ((i1 & unchecked((short)u0.i)) != i1) {
                              v17 = i0;
                              double v35 = h.d;
                              int v36 = unchecked((short)v34);
                            }
                            long v37 = la[(unchecked((int)u0.l) | k13) & 7];
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
      if (u0.d > ((u0.d * d0) * (u0.f == f1 ? d0 : u0.d))) throw new Exception();
    } catch (Exception) {
      u0.g = f1;
      u0.d += ((fa[i1 & 7] - fa[u0.hi & 7]) > f0 ? (da[u0.i & 7] - (d0 + u0.d)) : u0.d);
    }
    h.r = ia[(u0.f < (u0.f - f1) ? unchecked((byte)w0) : ia[u0.lo & 7]) & 7]; return da[i1 & 7];
  }
  [MethodImpl(NI)] static long M40(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    if ((BitConverter.Int64BitsToDouble(u0.l) != (d0 + u0.d) ? la[u0.i & 7] : (u0.l & u0.l)) >= u0.l) {
      h.i += -9;
      switch ((u0.hi + u0.hi) & 3) { case 0: u0.i = u0.i; break; case 1: f0 = u0.f; goto case 0; case 2: u0.l = u0.l; break; }
      long v1 = (ia[(u0.i + u0.lo) & 7] > u0.lo ? u0.l : u0.l);
    }
    for (int k1 = 8; k1 > 0; k1--) {
      if ((h.f * fa[u0.lo & 7]) != (float)u0.hi) {
        int v3 = ((15 & u0.hi) | ia.Length);
        l0 = (u0.l - (u0.l * (long)u0.hi));
      }
      Span<int> v4 = h.a;
      ia[u0.hi & 7] = v4.Length;
      if (v4.Length > 3) ia[ia.Length & 7] = v4[3];
      Span<int> v5 = h.a;
      u0.i = v5.Length;
      if (v5.Length > 3) u0.i = v5[1];
      d0 = (u0.g > u0.g ? h.d : h.d);
      l0 = l0;
    }
    double v6 = da[(i1 >> 4) & 7];
    h.r = BitConverter.SingleToInt32Bits(fa[(i1 ^ u0.lo) & 7]); return la[u0.lo & 7];
  }
  [MethodImpl(NI)] static long M41(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    double w0 = (d0 - 3.25);
    h.d = (d0 - (d0 - (w0 * w0)));
    i1 += ((BitConverter.SingleToInt32Bits(f0) & i0) ^ (i1 + (i0 << 6)));
    float v1 = ((8.5f + fa[i0 & 7]) * fa[ia.Length & 7]);
    i0 = (i1 + 31);
    h.r = ia.Length; return (l0 ^ ((l0 >> 9) & l0));
  }
  [MethodImpl(NI)] static long M42(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    long w0 = (l0 ^ la[ia[i1 & 7] & 7]);
    ia[i0 & 7] += i0;
    d0 += d0;
    double v1 = ((BitConverter.Int64BitsToDouble(w0) + (d0 - d0)) + ((d0 * d0) * (d0 * d0)));
    switch (i0 & 3) { case 0: i0 = (i1 - i0); break; case 1: fa[(i1 * i1) & 7] = (f0 * f0); goto case 0; case 2: l0 = BitConverter.DoubleToInt64Bits(v1); break; }
    da[i1 & 7] = ((d0 - v1) - v1);
    if (9.5f <= f1) {
      float v2 = f0;
      if ((1.5f + fa[i1 & 7]) > fa[(i0 | i1) & 7]) {
        foreach (int k2 in ia) {
          if (k2 >= ia.Length) break;
          double v4 = h.d;
          float v5 = (v1 <= ((v4 + v4) * (v1 * d0)) ? ((v2 * v2) * f0) : fa[ia.Length & 7]);
          v4 = (6.25 > (v4 - (v4 + v1)) ? (h.d + (v1 - v4)) : (double)(v5 * v5));
          if (f0 > f0) {
            long v6 = w0;
          }
        }
      }
    } else {
      long v7 = (w0 >> 8);
      fa[(i1 ^ i1) & 7] = (v1 >= (6.25 * (d0 + v1)) ? ((f1 * f1) * f0) : (f1 * (f1 + f1)));
    }
    for (int k7 = 0; k7 < 4; k7++) {
      if (unchecked((int)la[i1 & 7]) > k7) continue;
      foreach (int k8 in ia) {
        if (((i1 | i0) + k8) == ((i0 ^ k7) + unchecked((byte)i1))) break;
        if ((la[i1 & 7] >= l0 ? (f1 - f0) : (float)d0) <= (float)v1) {
          long v10 = (((d0 + v1) * (v1 + v1)) > (h.d * d0) ? (l0 - la[k8 & 7]) : ((l0 & w0) - l0));
        }
        d0 = 2.25;
        long v11 = l0;
        if (w0 < (88L | (v11 << 7))) {
          v1 = (l0 >= ((v11 << 6) + 16L) ? da[ia.Length & 7] : 9.25);
          h.i = (k8 * i1);
        }
        ReadOnlySpan<int> v12 = h.a;
        i1 = v12.Length;
        if (v12.Length > 3) i1 = v12[1];
      }
      v1 = d0;
    }
    h.r = i1; return la[ia[(i0 + i0) & 7] & 7];
  }
  [MethodImpl(NI)] static long M43(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    if ((h.f + f0) != fa[i0 & 7]) {
      switch (i0 & 3) { case 0: i0 = (i0 + i1); break; case 1: f1 = f0; goto case 0; case 2: l0 = l0; break; }
      h.d += ((BitConverter.Int64BitsToDouble(l0) * da[i0 & 7]) - ((d0 * d0) - (d0 + d0)));
      long v1 = l0;
    } else {
      switch ((i1 << 3) & 3) { case 0: i1 = (i1 ^ i1); break; case 1: h.f = (i0 >= i1 ? f0 : f0); goto case 0; case 2: l0 = (l0 | l0); break; }
      try {
        if ((l0 == 66L ? i1 : (d0 < d0 ? i1 : i1)) == (i0 & unchecked((short)i1))) {
          i1 += ia[i0 & 7];
          if (9.25 > d0) {
            float v2 = (f0 + (fa[i1 & 7] - f0));
          }
          l0 += h.l;
        }
        da[(i0 << 1) & 7] = d0;
        if (((l0 >> 7) | l0) == 47L) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        foreach (int k2 in ia) {
          if ((d0 - da[i0 & 7]) > d0) break;
          if (h.l == (BitConverter.DoubleToInt64Bits(d0) + (l0 & l0))) {
            if (9L < la[k2 & 7]) {
              ReadOnlySpan<int> v4 = ia;
              i1 = v4.Length;
              if (v4.Length > 3) i1 = v4[2];
              double v5 = d0;
              double v6 = h.d;
            }
          }
          if ((l0 * l0) < la[i1 & 7]) {
            l0 = l0;
            if (d0 < da[(i1 - i1) & 7]) {
              if ((fa[k2 & 7] * f0) > f1) {
                long v7 = l0;
                int v8 = k2;
                float v9 = f0;
              }
              Span<int> v10 = n1;
              i0 = v10.Length;
              if (v10.Length > 3) h.i = v10[0];
            }
          }
          if (((l0 << 9) >> 6) <= l0) {
            if ((ia.Length * ia[k2 & 7]) >= ((i0 + i1) ^ i0)) {
              long v11 = ((long)(i0 * i1) + 12L);
            }
            float v12 = h.f;
            if (h.d >= ((d0 - d0) + 6.25)) {
              ia[(i1 >> 9) & 7] = (k2 + ia[i0 & 7]);
              d0 += ((double)f1 * (4L != l0 ? da[i0 & 7] : (d0 < d0 ? d0 : d0)));
              if (i1 <= i1) {
                f0 += f0;
                if ((h.d - BitConverter.Int64BitsToDouble(l0)) != (double)k2) {
                  if (ia[(k2 >> 4) & 7] >= 4) {
                    float v13 = f0;
                    float v14 = (h.f + (6.5f + f0));
                    if (fa[k2 & 7] != ((l0 >= l0 ? v12 : v13) + (l0 <= l0 ? v12 : v13))) {
                      if (d0 > da[28 & 7]) {
                        da[(k2 + i1) & 7] = da[(i0 == i1 ? (f0 >= f0 ? k2 : k2) : i1) & 7];
                        int v15 = unchecked((byte)((k2 * k2) | i1));
                        if (((v15 * i1) ^ i0) < 10) {
                          ia[v15 & 7] = ((i0 ^ (v15 - k2)) & ((i0 << 3) & (i1 * v15)));
                        }
                      }
                    }
                  }
                }
              }
            }
          }
          if ((float)i1 > fa[ia.Length & 7]) {
            if (((i1 | k2) <= (k2 << 5) ? d0 : (double)f1) >= h.d) {
              if ((d0 + (d0 + d0)) >= 9.25) {
                double v16 = ((1.25 - d0) * d0);
                Span<int> v17 = ia;
                ia[(d0 < v16 ? i1 : i0) & 7] = v17.Length;
                if (v17.Length > 3) i0 = v17[2];
                h.f = (unchecked((byte)11) < ((i1 << 2) >> 9) ? h.f : f1);
              }
            }
          }
          ReadOnlySpan<int> v18 = ia;
          h.i = v18.Length;
          if (v18.Length > 3) i0 = v18[1];
        }
      }
      f1 = (8.5f * ((f1 != f1 ? l0 : l0) == (l0 * l0) ? 8.5f : (f1 * f1)));
    }
    switch (i0 & 3) { case 0: i1 = i1; break; case 1: f1 = (d0 < d0 ? f0 : f1); goto case 0; case 2: l0 = l0; break; }
    if (la[(i1 > i0 ? i1 : i0) & 7] <= ((l0 >> 2) & l0)) {
      f0 = f0;
      int v19 = i1;
      f0 = fa[((v19 | v19) & (v19 - i1)) & 7];
    }
    int v20 = i0;
    h.r = i0; return h.l;
  }
  [MethodImpl(NI)] static double M44(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    float w0 = (fa[(u1.i << 5) & 7] - 1.5f);
    long w1 = BitConverter.DoubleToInt64Bits(da[(u1.hi * u0.hi) & 7]);
    u0.lo += ((u0.lo - u0.lo) ^ (u0.hi * (u0.hi & i1)));
    try {
      switch (unchecked((byte)u1.lo) & 3) { case 0: i0 = 48; break; case 1: f1 = (u1.f * u0.f); goto case 0; case 2: h.l = u0.l; break; }
      if ((i1 << 3) < unchecked((byte)(u0.hi | u1.i))) throw new Exception();
    } catch (Exception) {
      h.l = 36L;
      long v1 = (la[BitConverter.SingleToInt32Bits(u0.f) & 7] << 8);
    }
    float v2 = 6.5f;
    if (v2 < (11 == u0.lo ? BitConverter.Int32BitsToSingle(u1.lo) : u0.f)) {
      h.l = (d0 > (u0.d + (d0 * u0.d)) ? (h.l ^ u1.l) : (u1.l >> 5));
      u1.l += (((u0.d * u0.d) * (u1.d + u1.d)) >= u0.d ? w1 : u1.l);
      if (((u0.i * u1.lo) + (u1.hi >> 1)) < (ia[u0.hi & 7] - u0.lo)) {
        int v3 = 19;
        u1.hi = ((9.25 <= u1.d ? (u1.hi > i0 ? u0.lo : u1.lo) : ia[u0.i & 7]) << 3);
      }
    }
    switch (u0.hi & 3) { case 0: i0 = ia.Length; break; case 1: u0.g = fa[u1.i & 7]; goto case 0; case 2: l0 = (u1.l << 3); break; }
    l0 = (f0 <= fa[ia.Length & 7] ? 84L : ((u1.l - u0.l) << 4));
    for (int k3 = 0; k3 < 7; k3++) {
      if (1.5f != 6.5f) continue;
      d0 += d0;
      ReadOnlySpan<int> v5 = h.a;
      u0.i = v5.Length;
      if (v5.Length > 3) u1.i = v5[2];
      if ((u0.hi >> 3) > ((u0.lo * u0.i) | u0.lo)) {
        switch (ia[u0.lo & 7] & 3) { case 0: u1.i = (k3 * u0.i); break; case 1: u0.f = (u0.d == u1.d ? u0.g : w0); goto case 0; case 2: u0.l = la[u1.i & 7]; break; }
      } else {
        double v6 = (da[u0.hi & 7] - BitConverter.Int64BitsToDouble(u1.l));
      }
      for (int k6 = 0; k6 < 8 && u1.d <= 9.25; k6++) {
        float v8 = (BitConverter.Int32BitsToSingle((k3 ^ u1.i)) - w0);
        try {
          double v9 = u1.d;
          w1 += l0;
          if ((u0.f - (v2 + w0)) <= 5.5f) {
            ReadOnlySpan<int> v10 = h.a;
            ia[(i0 >> 8) & 7] = v10.Length;
            if (v10.Length > 3) u0.hi = v10[1];
          }
          if (((i1 | u1.hi) * (d0 <= d0 ? u0.hi : u0.hi)) <= u0.lo) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          double v11 = u0.d;
        } finally {
          h.d = (((u1.d * u1.d) - (u1.d - u0.d)) - u1.d);
          if ((u1.hi - (u0.g < v2 ? u1.lo : u1.lo)) == ia.Length) {
            float v12 = (float)(d0 + u1.d);
            if (((u1.d * u1.d) - u0.d) == u0.d) {
              v12 = (ia[(u0.i < u1.hi ? u1.i : u0.hi) & 7] != ((d0 - u1.d) < BitConverter.Int64BitsToDouble(u1.l) ? (k3 & u0.hi) : ia.Length) ? (fa[i1 & 7] * u0.g) : u0.f);
            }
            long v13 = w1;
          }
        }
        Span<int> v14 = ia;
        u0.i = v14.Length;
        if (v14.Length > 3) u0.i = v14[3];
        da[16 & 7] = 7.25;
      }
    }
    long v15 = ((u0.l << 6) & 36L);
    h.r = u1.lo; return ((u0.d * u0.d) * 4.25);
  }
  [MethodImpl(NI)] static double M45(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    int w0 = (unchecked((byte)(u0.i ^ i1)) << 6);
    long v1 = (u0.l >> 5);
    long v2 = (((long)u0.hi ^ (u0.l & u0.l)) * u0.l);
    try {
      if (u0.d > BitConverter.Int64BitsToDouble((u0.l + l0))) {
        d0 = ((9.25 * (double)u0.lo) - u0.d);
        if (l0 < 34L) {
          int v3 = u0.i;
          if (u0.d <= (da[u0.i & 7] * u0.d)) {
            if (((v1 * l0) << 5) != BitConverter.DoubleToInt64Bits(u0.d)) {
              if (v1 > (u0.l << 5)) {
                int v4 = u0.hi;
              }
              if (w0 < 36) {
                if (u0.lo != u0.i) {
                  Span<int> v5 = h.a;
                  i0 = v5.Length;
                  if (v5.Length > 3) v3 = v5[3];
                }
                f0 = u0.g;
                if ((u0.g + f0) == (h.f + u0.f)) {
                  if (-4L < la[(i1 * u0.i) & 7]) {
                    l0 = v2;
                  }
                  if ((double)u0.g != ((double)f1 * h.d)) {
                    int v6 = (unchecked((int)h.l) >> 6);
                    long v7 = (((v2 - l0) ^ (d0 != u0.d ? v2 : l0)) * (v1 + (v2 << 5)));
                  }
                }
              }
              u0.f = ((9.5f * f1) - f0);
            }
            long v8 = v2;
            v1 = la[unchecked((byte)BitConverter.SingleToInt32Bits(u0.g)) & 7];
          }
        }
      }
      if (((float)d0 - f1) != ((f1 == f1 ? f0 : u0.g) - fa[u0.hi & 7])) throw new Exception();
    } catch (Exception) {
      for (int k8 = 0; k8 < 2; k8++) {
        if ((float)(u0.d + u0.d) != fa[ia[u0.i & 7] & 7]) break;
        fa[w0 & 7] = fa[(96L != (l0 << 8) ? (w0 ^ i0) : (u0.i >> 2)) & 7];
        foreach (int k9 in ia) {
          if (((u0.d + d0) - d0) >= 4.25) continue;
          if (w0 <= u0.hi) {
            if (u0.l <= (long)(u0.lo ^ u0.i)) {
              if (8.5f >= (u0.f - fa[k8 & 7])) {
                if (((l0 * u0.l) << 5) >= u0.l) {
                  if ((3.25 * (u0.d - d0)) != (double)(f1 - f0)) {
                    ReadOnlySpan<int> v11 = ia;
                    i0 = v11.Length;
                    if (v11.Length > 3) i1 = v11[2];
                  }
                  if (-1L > u0.l) {
                    if (((u0.f * u0.f) * (u0.f + f0)) > (u0.f * u0.g)) {
                      if (79L != h.l) {
                        if (u0.g > h.f) {
                          double v12 = u0.d;
                        }
                      }
                      u0.f = f0;
                    }
                    int v13 = i1;
                    long v14 = la[((u0.d == d0 ? v13 : u0.i) >> 5) & 7];
                  }
                }
                int v15 = (71 | ia[(u0.hi & k9) & 7]);
                d0 = (h.d + u0.d);
              }
              l0 = BitConverter.DoubleToInt64Bits(((double)u0.f + (d0 - u0.d)));
            }
          }
          u0.hi += u0.hi;
          if ((la[k9 & 7] ^ la[u0.i & 7]) == ((u0.l << 9) * (v2 - l0))) {
            if (v2 != (f1 > fa[i1 & 7] ? h.l : (v1 >> 4))) {
              int v16 = (ia[i0 & 7] - k9);
            }
            if ((u0.i + (k9 - u0.i)) <= u0.hi) {
              if (90 > u0.i) {
                if ((u0.l ^ (u0.f <= u0.g ? u0.l : u0.l)) > 88L) {
                  int v17 = ((unchecked((byte)k9) & (l0 < v2 ? i1 : u0.i)) + ia[k8 & 7]);
                  float v18 = ((fa[k8 & 7] * (u0.f - f0)) * ((u0.f + u0.f) + f1));
                  float v19 = f0;
                }
                if (3.5f == ((f1 * u0.f) + (f1 * u0.g))) {
                  da[unchecked((byte)u0.i) & 7] = u0.d;
                  h.d = (u0.d + ((u0.d + u0.d) * u0.d));
                }
              }
              ReadOnlySpan<int> v20 = h.a;
              u0.lo = v20.Length;
              if (v20.Length > 3) i1 = v20[1];
            }
            if (BitConverter.Int64BitsToDouble(u0.l) <= d0) {
              float v21 = (((l0 != v1 ? u0.g : u0.g) - u0.f) + h.f);
            }
          }
          int v22 = ((u0.lo * 77) << 8);
          long v23 = l0;
        }
        h.d = 7.25;
      }
    } finally {
      if (27 >= (ia.Length + 52)) {
        float v24 = h.f;
        da[38 & 7] = u0.d;
        w0 = ia.Length;
      }
    }
    h.r = ia[w0 & 7]; return u0.d;
  }
  [MethodImpl(NI)] static float M46(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    int w0 = (da[(i1 & u0.i) & 7] > (double)(u0.f != f0 ? u0.g : f1) ? ((u0.i - u0.hi) * (u0.lo << 8)) : (u0.lo >> 6));
    int w1 = BitConverter.SingleToInt32Bits((fa[u0.lo & 7] * (u0.f * u0.f)));
    if ((f1 - h.f) != u0.f) {
      float v1 = (46L != ((u0.d >= u0.d ? u0.l : l0) >> 5) ? u0.f : BitConverter.Int32BitsToSingle((i1 + u0.hi)));
    }
    if (u0.l >= unchecked((uint)98)) {
      int v2 = (((u0.hi * i0) == (u0.hi ^ u0.lo) ? unchecked((short)w1) : u0.i) ^ ia.Length);
    }
    foreach (int k2 in ia) {
      int v4 = unchecked((byte)i0);
      w0 += ia[unchecked((int)l0) & 7];
      if (46 > (46 | (u0.lo & w0))) {
        u0.i = 0;
        ReadOnlySpan<int> v5 = h.a;
        w1 = v5.Length;
        if (v5.Length > 3) w1 = v5[2];
        if ((u0.l - (u0.l * u0.l)) >= u0.l) {
          Span<int> v6 = ia;
          u0.hi = v6.Length;
          if (v6.Length > 3) i1 = v6[0];
          if ((unchecked((uint)u0.hi) | u0.l) == ((l0 >> 2) + la[u0.hi & 7])) {
            if (h.f != (f1 + BitConverter.Int32BitsToSingle(w0))) {
              u0.d += (da[u0.hi & 7] + ((u0.d - d0) * (d0 + u0.d)));
              if (9.25 >= da[ia.Length & 7]) {
                if (f0 != u0.g) {
                  u0.l = (u0.l | 30L);
                }
                int v7 = v4;
              }
              float v8 = (float)u0.d;
            }
          }
          if (ia.Length >= u0.lo) {
            int v9 = u0.hi;
          }
        } else {
          l0 = u0.l;
          d0 = d0;
          ReadOnlySpan<int> v10 = ia;
          i0 = v10.Length;
          if (v10.Length > 3) i0 = v10[1];
        }
      }
    }
    ReadOnlySpan<int> v11 = n1;
    w1 = v11.Length;
    if (v11.Length > 3) w1 = v11[3];
    la[unchecked((byte)u0.hi) & 7] = la[(u0.hi << 4) & 7];
    switch (u0.lo & 3) { case 0: w0 = ia[u0.hi & 7]; break; case 1: fa[u0.hi & 7] = (u0.g * u0.g); goto case 0; case 2: l0 = la[u0.i & 7]; break; }
    h.r = u0.hi; return 2.5f;
  }
  [MethodImpl(NI)] static double M47(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    for (int k0 = 0; k0 < 9; k0++) {
      if (ia[28 & 7] >= 86) continue;
      for (int k1 = 8; k1 > 0; k1--) {
        if ((u0.l << 1) > ((u0.l | l0) & (u0.l ^ u0.l))) break;
        d0 = (1.25 * 1.25);
        try {
          u0.l += 2L;
          if (((u0.d - u0.d) * (u0.d * u0.d)) >= 8.25) {
            double v3 = da[((u0.hi + u1.i) - (u0.hi & u0.hi)) & 7];
          }
          if (k0 == BitConverter.SingleToInt32Bits((u1.g * u1.f))) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          long v4 = (h.f < (u1.f + (u0.f + f1)) ? la[(u1.hi == u0.i ? i1 : u0.hi) & 7] : h.l);
          ReadOnlySpan<int> v5 = ia;
          h.i = v5.Length;
          if (v5.Length > 3) u1.i = v5[3];
        } finally {
          u1.d = u0.d;
          int v6 = u0.hi;
        }
      }
      if (u1.i > i0) {
        for (int k6 = 0; k6 < 5; k6++) {
          double v8 = h.d;
          double v9 = (da[11 & 7] - (double)unchecked((int)u0.l));
          if ((u0.l + (u0.hi == u0.i ? u1.l : u0.l)) < (u0.l | 31L)) break;
          u1.lo = k6;
        }
        switch ((u1.lo * u0.lo) & 3) { case 0: u0.hi = (u1.lo ^ i1); break; case 1: h.f = (u1.l != l0 ? u1.g : u0.g); goto case 0; case 2: h.l = u1.l; break; }
      } else {
        d0 = u1.d;
        int v10 = unchecked((int)78L);
        if (u1.g >= f1) {
          if (((u0.g + u1.g) * f0) > (f1 * h.f)) {
            if ((u1.f * (u0.f * f1)) <= u0.g) {
              h.i += (ia[53 & 7] * u1.hi);
              long v11 = la[85 & 7];
            }
            float v12 = ((u0.g * (u1.f * u1.f)) - (8.5f * u1.f));
            l0 = u0.l;
          }
        } else {
          if ((d0 * (u1.d + d0)) == (u0.d + da[u1.lo & 7])) {
            fa[(u1.lo & u1.i) & 7] += (6.5f * u0.f);
            if (((u0.g >= u0.f ? u1.lo : v10) << 4) != u1.lo) {
              if (u0.f < fa[i0 & 7]) {
                double v13 = ((la[u1.lo & 7] << 5) > ((u1.l >> 6) << 9) ? u1.d : (da[u0.hi & 7] * u1.d));
                v10 += ia.Length;
                h.d = (double)8.5f;
              }
              u0.f += fa[((u0.lo - v10) - u1.i) & 7];
            }
          }
          if (f1 < (BitConverter.Int64BitsToDouble(u1.l) > (u0.d + u0.d) ? (v10 <= u1.hi ? u0.f : u1.g) : (u1.f * f0))) {
            la[u0.hi & 7] = la[((u0.hi & u1.i) ^ (u0.i == u0.hi ? u1.hi : i0)) & 7];
          }
        }
      }
      u0.hi += (u1.hi + 52);
      if ((double)u1.g <= ((u0.d + u0.d) * u0.d)) {
        int v14 = (ia[u1.lo & 7] | (u1.i >> 8));
        f1 = fa[ia.Length & 7];
      } else {
        float v15 = 6.5f;
        try {
          int v16 = (da[(u1.lo & i1) & 7] < ((u0.d - u1.d) + u1.d) ? u1.lo : (ia[u0.lo & 7] << 3));
          if (((u1.d == u1.d ? i1 : u1.hi) >> 1) >= (62L == la[u1.lo & 7] ? i1 : (u1.hi ^ u1.i))) {
            if ((u0.hi - u1.i) >= (v16 < u1.i ? u0.i : u0.lo)) {
              Span<int> v17 = h.a;
              u0.lo = v17.Length;
              if (v17.Length > 3) i0 = v17[0];
              f0 += fa[87 & 7];
              Span<int> v18 = h.a;
              i0 = v18.Length;
              if (v18.Length > 3) i0 = v18[3];
            }
            long v19 = la[u1.lo & 7];
            if (((float)u1.d - u1.g) > 2.5f) {
              int v20 = u1.i;
              u0.hi = (u0.lo >> 6);
              if (u0.l >= (unchecked((uint)u1.i) ^ u0.l)) {
                if ((double)k0 <= 5.25) {
                  Span<int> v21 = h.a;
                  i0 = v21.Length;
                  if (v21.Length > 3) i1 = v21[1];
                  int v22 = u0.i;
                }
                if (((i1 & v20) >= (u1.hi >> 6) ? u1.l : la[u0.i & 7]) > (u0.l | l0)) {
                  if (((u0.g + u1.g) * (u0.f * u1.f)) == ((u0.f - v15) + 3.5f)) {
                    if (u1.f == ((f1 * f1) * fa[u1.lo & 7])) {
                      if ((ia[i1 & 7] >= (u1.lo & v16) ? 5.25 : (double)u0.i) > u1.d) {
                        float v23 = ((f0 * h.f) - 3.5f);
                        long v24 = (96L & BitConverter.DoubleToInt64Bits(u1.d));
                      }
                      if (6.25 >= BitConverter.Int64BitsToDouble((l0 - l0))) {
                        if (5.5f != (4.5f * (u0.g - u1.f))) {
                          if (((u0.lo - u0.i) | 88) > unchecked((short)ia.Length)) {
                            double v25 = u0.d;
                            long v26 = la[(ia[u0.hi & 7] ^ (u1.l > l0 ? k0 : u0.lo)) & 7];
                            int v27 = i1;
                          }
                          if (u1.i < i1) {
                            double v28 = da[u0.i & 7];
                            if (u0.hi != ia[u0.i & 7]) {
                              h.f = ((fa[u1.lo & 7] + fa[u0.hi & 7]) - (u1.g - (float)u1.d));
                              int v29 = (unchecked((byte)i0) ^ 14);
                              d0 = u1.d;
                            }
                            if (((v15 + u1.g) - (u0.f - u0.f)) >= fa[-4 & 7]) {
                              u0.l = ((v19 & h.l) & 95L);
                              v15 += (BitConverter.Int32BitsToSingle(ia.Length) + u0.g);
                              int v30 = v20;
                            }
                          }
                          if ((BitConverter.Int64BitsToDouble(v19) * 4.25) != (u0.d - u1.d)) {
                            double v31 = u0.d;
                            if (h.d < d0) {
                              long v32 = (((v19 >> 1) * h.l) - 11L);
                              if (la[u0.hi & 7] < u1.l) {
                                int v33 = unchecked((short)(ia.Length >> 1));
                              }
                            }
                            if (((i0 << 9) ^ u1.hi) != (-6 + u0.i)) {
                              if (fa[(u0.lo << 6) & 7] <= ((f0 < u1.f ? u0.g : u0.f) + f0)) {
                                if (99 >= u0.lo) {
                                  if ((h.f + BitConverter.Int32BitsToSingle(u0.hi)) >= (h.f * (float)u0.d)) {
                                    long v34 = 48L;
                                  }
                                  long v35 = 18L;
                                  float v36 = u1.f;
                                }
                              }
                            }
                          }
                        }
                        if ((float)(u1.lo | u0.hi) >= u1.g) {
                          if (u1.d < d0) {
                            float v37 = u0.g;
                          }
                        }
                        v20 = (da[u1.hi & 7] >= ((u1.g - f1) > (v15 + u0.f) ? u0.d : da[u1.lo & 7]) ? ia[(u1.hi * u1.hi) & 7] : ((u1.i ^ k0) * (u1.hi << 4)));
                      }
                      if ((double)(u0.hi & u1.lo) < (d0 - h.d)) {
                        if (u1.f <= 6.5f) {
                          float v38 = ((f0 - u0.g) + (u0.f * (u1.i >= v16 ? u1.g : u0.g)));
                          if ((u1.f - f0) < fa[(u1.lo - u1.hi) & 7]) {
                            if (u0.d > 2.25) {
                              u0.g = BitConverter.Int32BitsToSingle(ia.Length);
                            }
                            v20 = unchecked((short)u0.hi);
                          }
                          d0 = ((double)(f0 + u0.f) - 9.25);
                        }
                        if ((ia[u0.i & 7] * u1.lo) >= u1.lo) {
                          float v39 = (float)u0.d;
                        }
                      }
                    }
                    if (u1.lo == ((u0.hi | u0.i) | (u1.hi >> 4))) {
                      float v40 = f0;
                      float v41 = (u1.g + (float)i0);
                    }
                  }
                  float v42 = ((la[v16 & 7] < u0.l ? v15 : (u0.f * u0.f)) - ((u1.g - u0.f) - (u1.g * u0.g)));
                  Span<int> v43 = h.a;
                  i1 = v43.Length;
                  if (v43.Length > 3) i0 = v43[0];
                }
                if (u0.l <= v19) {
                  if (u0.lo == u1.lo) {
                    v15 = (u1.f >= u1.g ? ((u1.f - u0.f) - (float)u0.d) : u1.f);
                    double v44 = u0.d;
                    if (u0.d < (8.25 + (double)u1.i)) {
                      da[(u1.i << 8) & 7] = (((u0.f < f1 ? v44 : u0.d) <= u0.d ? (d0 + u1.d) : 4.25) - (d0 - da[v16 & 7]));
                    }
                  }
                  d0 = da[((i1 >> 9) - (u1.hi >> 2)) & 7];
                  if (((u1.l - u1.l) > u1.l ? (u1.d + u1.d) : u1.d) < u0.d) {
                    fa[(u1.i >> 5) & 7] = (h.f * fa[(u0.hi << 8) & 7]);
                    if ((long)(i1 | u0.lo) != ((u1.l ^ u1.l) & l0)) {
                      if (BitConverter.Int64BitsToDouble((u0.l >> 6)) < (u0.d - (d0 - u1.d))) {
                        if (5.5f < (u0.f - (float)k0)) {
                          if (((double)u1.g - da[u0.i & 7]) >= (u0.d + (d0 + u1.d))) {
                            if (((u1.d + u1.d) - 2.25) > ((u1.d * u0.d) - u1.d)) {
                              if (u0.l >= ((v19 << 6) - u0.l)) {
                                if ((u0.l << 4) == (la[u1.i & 7] | (u0.l + v19))) {
                                  if (u0.l >= ((v19 >> 5) < (u0.f < f1 ? v19 : u1.l) ? (l0 | u1.l) : BitConverter.DoubleToInt64Bits(d0))) {
                                    u0.l += (((v19 * u0.l) + (u1.l | v19)) * (v19 * (u0.l + u1.l)));
                                    if ((h.d * d0) < u0.d) {
                                      long v45 = (BitConverter.DoubleToInt64Bits((u1.d + u1.d)) - u0.l);
                                      ia[ia[u1.lo & 7] & 7] += k0;
                                    }
                                    long v46 = l0;
                                  }
                                  double v47 = da[unchecked((short)BitConverter.SingleToInt32Bits(f1)) & 7];
                                  if (u0.f == fa[(u0.i - u1.hi) & 7]) {
                                    double v48 = (5.25 - da[(k0 ^ u1.lo) & 7]);
                                  }
                                }
                              }
                              u1.d = 3.25;
                            }
                            int v49 = (98 << 7);
                          }
                          u1.f = u0.g;
                          l0 = -4L;
                        }
                      }
                      u1.d = ((u0.d - da[u1.i & 7]) == da[BitConverter.SingleToInt32Bits(u1.g) & 7] ? da[ia.Length & 7] : BitConverter.Int64BitsToDouble((v19 - u0.l)));
                      Span<int> v50 = h.a;
                      i1 = v50.Length;
                      if (v50.Length > 3) ia[ia.Length & 7] = v50[1];
                    }
                  }
                }
              }
            }
          }
          if (((v15 - u0.f) + (v15 * u1.g)) == ((f0 != u0.f ? u0.f : u1.g) == (u0.g - u1.g) ? (u1.f * u1.g) : (u1.f < u0.g ? u0.g : u0.f))) {
            u1.lo += (((u1.i * k0) << 8) + u0.lo);
            ReadOnlySpan<int> v51 = n1;
            v16 = v51.Length;
            if (v51.Length > 3) ia[46 & 7] = v51[2];
            d0 += (u1.d + u0.d);
          }
          if (u1.hi > ia[(i1 << 8) & 7]) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          if (u1.d > h.d) {
            if (d0 <= 6.25) {
              long v52 = u1.l;
              if (7.25 <= (double)2.5f) {
                ReadOnlySpan<int> v53 = n1;
                u0.lo = v53.Length;
                if (v53.Length > 3) u1.i = v53[3];
              }
              u0.hi = (u1.i & ia[(i0 & k0) & 7]);
            }
          }
        } finally {
          double v54 = da[((u0.i & u0.lo) | k0) & 7];
          if (u1.g > (h.f * (u0.g * u1.g))) {
            double v55 = u1.d;
            if ((BitConverter.Int32BitsToSingle(u1.i) * (u0.g * u1.f)) < (u1.g * (u1.f + u1.g))) {
              if ((u0.g <= h.f ? u1.d : 3.25) > u0.d) {
                if (h.l > la[BitConverter.SingleToInt32Bits(u0.f) & 7]) {
                  long v56 = h.l;
                  float v57 = fa[u0.lo & 7];
                  d0 += (d0 * (h.d - da[u1.hi & 7]));
                }
                f0 += h.f;
              }
              if ((v55 - (u1.d + v54)) != h.d) {
                float v58 = fa[unchecked((int)(u1.l * u1.l)) & 7];
              }
              double v59 = da[ia[u1.lo & 7] & 7];
            }
          }
        }
        int v60 = ((u0.lo ^ 58) | u0.lo);
      }
    }
    int v61 = (u1.i + ((u1.hi & u1.hi) * u1.i));
    float v62 = u0.g;
    double v63 = u0.d;
    Span<int> v64 = ia;
    u1.lo = v64.Length;
    if (v64.Length > 3) i0 = v64[3];
    for (int k64 = 0; k64 < 5 && h.l < (u0.l ^ l0); k64++) {
      if (unchecked((byte)67) <= ia.Length) break;
      switch (u0.i & 3) { case 0: v61 = u1.lo; break; case 1: v62 = (u1.g == u1.f ? u1.g : v62); goto case 0; case 2: u1.l = u1.l; break; }
      int v66 = (u0.d >= u1.d ? BitConverter.SingleToInt32Bits((u1.f + f0)) : ia.Length);
      int v67 = (v61 + (ia[i1 & 7] ^ v66));
    }
    f0 = u0.f;
    double v68 = u0.d;
    h.r = u1.lo; return (double)((u0.l & u0.l) > u1.l ? (u1.f - u1.f) : u0.g);
  }
  [MethodImpl(NI)] static float M48(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    long w0 = u0.l;
    float v1 = (((d0 - u0.d) == BitConverter.Int64BitsToDouble(w0) ? 5.5f : fa[u0.hi & 7]) * u0.g);
    u0.d = (u0.d - (u0.d > d0 ? (d0 + u0.d) : da[u0.lo & 7]));
    u0.lo = u0.lo;
    long v2 = w0;
    ReadOnlySpan<int> v3 = ia;
    u0.lo = v3.Length;
    if (v3.Length > 3) u0.hi = v3[3];
    for (int k3 = 0; k3 < 2; k3++) {
      if (u0.g == fa[ia[u0.hi & 7] & 7]) continue;
      long v5 = (((k3 + u0.hi) <= (u0.lo & i1) ? v2 : 93L) | la[(u0.i ^ u0.i) & 7]);
      int v6 = u0.lo;
      switch ((u0.i - u0.i) & 3) { case 0: i1 = (v6 * u0.lo); break; case 1: f0 = f1; goto case 0; case 2: u0.l = la[u0.i & 7]; break; }
    }
    Span<int> v7 = n1;
    h.i = v7.Length;
    if (v7.Length > 3) i1 = v7[1];
    if ((u0.g - (v1 - v1)) >= 5.5f) {
      for (int k7 = 0; k7 < 8; k7++) {
        if (6.5f <= (u0.g - fa[u0.lo & 7])) continue;
        long v9 = (l0 & (la[u0.i & 7] >> 1));
        if (9.5f < u0.g) {
          if (((u0.d * u0.d) + u0.d) >= ((u0.d - u0.d) * u0.d)) {
            long v10 = (unchecked((uint)k7) | w0);
            ReadOnlySpan<int> v11 = n1;
            i1 = v11.Length;
            if (v11.Length > 3) ia[ia[i0 & 7] & 7] = v11[3];
            da[25 & 7] = ((h.d - u0.d) + ((u0.d - u0.d) - (u0.d + d0)));
          }
        }
      }
      int v12 = (v2 != ((u0.l >> 8) >> 2) ? ((u0.i << 8) & (i1 & i1)) : ia.Length);
    }
    h.r = u0.hi; return (u0.f + BitConverter.Int32BitsToSingle(u0.hi));
  }
  [MethodImpl(NI)] static float M49(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    long w0 = (la[(u0.lo << 6) & 7] >> 4);
    double w1 = (((u0.d + u0.d) != d0 ? h.d : (u0.d == u0.d ? u0.d : d0)) - da[1 & 7]);
    if (((u0.lo + u0.i) * unchecked((short)u0.lo)) > 17) {
      if (u0.l <= la[u0.lo & 7]) {
        u0.f = fa[23 & 7];
        double v1 = 9.25;
      }
      if (((u0.d + d0) + w1) <= (double)(u0.g + u0.f)) {
        if ((float)w1 > 6.5f) {
          if ((u0.d - w1) != w1) {
            long v2 = l0;
            if ((f0 + fa[i0 & 7]) == h.f) {
              ia[u0.hi & 7] += u0.i;
              float v3 = (u0.g * u0.g);
            }
          }
          if ((u0.hi * ia[u0.lo & 7]) == BitConverter.SingleToInt32Bits((u0.f * f1))) {
            float v4 = (ia[ia[u0.hi & 7] & 7] > (ia.Length * (u0.i << 4)) ? f0 : (fa[i1 & 7] + fa[i1 & 7]));
          }
        }
      } else {
        int v5 = BitConverter.SingleToInt32Bits(u0.f);
        h.l = w0;
        double v6 = u0.d;
      }
      float v7 = u0.f;
    }
    i1 = i1;
    if (l0 != u0.l) {
      i0 += u0.lo;
      long v8 = w0;
    } else {
      for (int k8 = 0; k8 < 7; k8++) {
        if (h.d > ((w1 - w1) + 2.25)) break;
        h.l += ((l0 - w0) & u0.l);
        long v10 = w0;
        Span<int> v11 = ia;
        u0.hi = v11.Length;
        if (v11.Length > 3) i1 = v11[0];
        if (7.5f > u0.f) {
          Span<int> v12 = n1;
          i0 = v12.Length;
          if (v12.Length > 3) h.i = v12[1];
          double v13 = ((u0.f - (u0.f + u0.f)) >= u0.f ? (double)-9 : (double)u0.lo);
        }
      }
      if ((u0.d + u0.d) != u0.d) {
        float v14 = (u0.f - ((u0.f * u0.g) + (u0.f * f1)));
        w1 = da[unchecked((int)h.l) & 7];
        long v15 = w0;
      }
    }
    if (i1 < i1) {
      int v16 = ia[(55 & i1) & 7];
    } else {
      if (ia.Length == unchecked((short)(u0.hi | u0.i))) {
        ia[8 & 7] = (ia[ia[i0 & 7] & 7] | u0.hi);
        double v17 = (da[ia[u0.hi & 7] & 7] - w1);
        try {
          h.f += h.f;
          int v18 = ((u0.i >> 7) >> 6);
          if (i0 <= ((u0.hi | i1) << 4)) throw new Exception();
        } catch (Exception) {
          d0 = ((1.25 - (v17 * u0.d)) <= (4.25 * da[u0.hi & 7]) ? u0.d : da[(u0.lo >> 3) & 7]);
        } finally {
          if (u0.l < ((u0.l >> 5) ^ (w0 - u0.l))) {
            if (u0.hi < u0.hi) {
              if (i0 <= ((i0 * u0.hi) * (u0.hi * u0.i))) {
                if (f0 > BitConverter.Int32BitsToSingle(u0.i)) {
                  w1 += (BitConverter.Int64BitsToDouble(-8L) + v17);
                }
                d0 = h.d;
                if ((u0.g - f1) > f1) {
                  if (u0.l != w0) {
                    u0.g += u0.g;
                    Span<int> v19 = n1;
                    i1 = v19.Length;
                    if (v19.Length > 3) u0.hi = v19[0];
                  }
                  f0 = f1;
                }
              }
              l0 = la[ia.Length & 7];
              if (((f0 * f0) * 4.5f) != ((u0.lo == u0.i ? u0.l : u0.l) >= h.l ? (u0.f + f1) : (f1 * f0))) {
                f1 = (float)BitConverter.SingleToInt32Bits(u0.g);
                float v20 = fa[u0.i & 7];
              }
            }
            if ((l0 * (u0.l & w0)) > ((l0 & w0) * l0)) {
              long v21 = ((u0.l - u0.l) - h.l);
              ReadOnlySpan<int> v22 = h.a;
              i0 = v22.Length;
              if (v22.Length > 3) ia[i0 & 7] = v22[3];
            }
          }
        }
      } else {
        w1 = w1;
      }
    }
    for (int k22 = 0; k22 < 5; k22++) {
      if (((u0.l ^ w0) << 5) <= (la[u0.hi & 7] + (w0 >> 1))) break;
      for (int k23 = 0; k23 < 4; k23++) {
        float v25 = (l0 == (w0 ^ la[k22 & 7]) ? (u0.f + u0.g) : ((u0.lo << 4) < (u0.hi << 9) ? fa[u0.i & 7] : BitConverter.Int32BitsToSingle(u0.lo)));
        if (u0.l >= l0) break;
        int v26 = ia.Length;
        v25 += u0.f;
        int v27 = v26;
      }
      double v28 = 9.25;
      ReadOnlySpan<int> v29 = n1;
      i1 = v29.Length;
      if (v29.Length > 3) ia[u0.lo & 7] = v29[3];
      fa[85 & 7] += u0.g;
      int v30 = i1;
    }
    if (h.f == f0) {
      w1 = ((h.l < 22L ? d0 : (w1 + d0)) * BitConverter.Int64BitsToDouble(84L));
      int v31 = 7;
      long v32 = la[u0.lo & 7];
    }
    h.r = (u0.i > unchecked((byte)ia.Length) ? u0.i : (u0.i | (i0 < u0.hi ? i0 : u0.lo))); return u0.g;
  }
  [MethodImpl(NI)] static double M50(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    if ((ia[i0 & 7] & unchecked((int)l0)) > unchecked((short)(i1 * i0))) {
      ia[70 & 7] = ((unchecked((byte)i0) - 95) - i0);
      if (ia[ia[i0 & 7] & 7] == i0) {
        i1 = (i1 << 5);
      }
    } else {
      la[(i0 | i0) & 7] = l0;
    }
    h.d = d0;
    for (int k0 = 0; k0 < 7; k0++) {
      h.l += l0;
      if ((d0 + BitConverter.Int64BitsToDouble(l0)) < ((d0 - d0) * da[i0 & 7])) continue;
      int v2 = ((ia.Length > (i1 << 8) ? (i0 | i0) : (i0 - k0)) + (ia.Length ^ i1));
      v2 += (((f0 * f0) * f0) >= f0 ? ia[(i1 * i0) & 7] : BitConverter.SingleToInt32Bits(5.5f));
      v2 += ((k0 + BitConverter.SingleToInt32Bits(f0)) & (unchecked((int)l0) & (i1 * i1)));
    }
    l0 += unchecked((uint)i0);
    for (int k2 = 3; k2 > 0; k2--) {
      h.d = h.d;
      if (l0 != ((l0 != l0 ? l0 : l0) >> 6)) {
        if (h.l > (la[i0 & 7] << 8)) {
          long v4 = (la[unchecked((short)k2) & 7] ^ l0);
        } else {
          i0 = k2;
          if ((f1 - f0) == f0) {
            int v5 = (ia[ia[i1 & 7] & 7] - ia[(i1 & k2) & 7]);
          }
        }
        double v6 = d0;
      } else {
        fa[9 & 7] = f0;
      }
      fa[unchecked((byte)i0) & 7] = h.f;
      if (((l0 - l0) & (l0 >= l0 ? l0 : l0)) < (l0 ^ la[i0 & 7])) {
        ReadOnlySpan<int> v7 = ia;
        i1 = v7.Length;
        if (v7.Length > 3) i0 = v7[0];
        for (int k7 = 0; k7 < 3 && unchecked((uint)i1) > (l0 << 2); k7++) {
          if (h.l <= ((l0 + l0) & h.l)) continue;
          Span<int> v9 = h.a;
          h.i = v9.Length;
          if (v9.Length > 3) ia[(i1 & i0) & 7] = v9[0];
          if ((ia[i0 & 7] ^ ia.Length) <= (i1 - 95)) {
            int v10 = (((l0 * l0) - l0) != la[ia[k2 & 7] & 7] ? ia[(i1 - i0) & 7] : ((i0 & k2) & ia[i1 & 7]));
            long v11 = unchecked((uint)((k7 ^ v10) << 2));
          }
        }
        if ((fa[k2 & 7] + f1) != ((f0 - f0) * f1)) {
          if (ia[(i0 | i0) & 7] >= ((i1 & i1) >> 2)) {
            if (7.25 <= (double)f0) {
              long v12 = l0;
              int v13 = ia[i0 & 7];
            }
            if (((k2 * i0) != i1 ? (i1 | i1) : unchecked((byte)i1)) != (k2 >> 9)) {
              if (ia[(i1 << 8) & 7] != ((i1 ^ i0) & i1)) {
                if (l0 > ((l0 + l0) >> 3)) {
                  i1 += ((i1 * k2) | ((i0 & i0) | ia[i0 & 7]));
                  if (((l0 & l0) - h.l) != ((l0 <= l0 ? l0 : l0) * l0)) {
                    float v14 = (((f1 - f0) - (f1 * f0)) - ((f1 + f1) * (f1 * f0)));
                  }
                }
                if (((l0 - l0) & (long)i1) != l0) {
                  long v15 = l0;
                  double v16 = d0;
                }
              }
              if ((f0 + fa[k2 & 7]) < (7.5f + f0)) {
                h.l = (((f0 - f1) >= (float)d0 ? l0 : (l0 & l0)) ^ (BitConverter.DoubleToInt64Bits(d0) & l0));
              }
            }
          }
          h.f = (float)da[ia[k2 & 7] & 7];
          fa[(l0 <= l0 ? i1 : i1) & 7] = BitConverter.Int32BitsToSingle(i1);
        }
      }
    }
    int v17 = i0;
    if ((ia[i1 & 7] << 3) > ((i1 & i1) | ia[i0 & 7])) {
      if (la[(v17 >> 8) & 7] < l0) {
        long v18 = (((l0 ^ l0) >> 2) * l0);
        if (h.l == (l0 << 9)) {
          h.d = h.d;
          d0 = ((d0 * (d0 + d0)) + ((d0 + d0) + (d0 + d0)));
        }
        long v19 = l0;
      }
    } else {
      switch ((l0 >= l0 ? i0 : v17) & 3) { case 0: ia[v17 & 7] = (v17 * v17); break; case 1: f1 = f0; goto case 0; case 2: l0 = l0; break; }
    }
    h.r = ia.Length; return d0;
  }
  [MethodImpl(NI)] static long M51(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    double w0 = ((h.l >= l0 ? (d0 * u0.d) : d0) + ((u0.d + u0.d) * BitConverter.Int64BitsToDouble(u0.l)));
    long w1 = u0.l;
    if ((u0.d + da[u0.lo & 7]) <= da[ia[u0.hi & 7] & 7]) {
      Span<int> v1 = n1;
      u0.lo = v1.Length;
      if (v1.Length > 3) i1 = v1[1];
      double v2 = u0.d;
      ReadOnlySpan<int> v3 = n1;
      u0.lo = v3.Length;
      if (v3.Length > 3) i1 = v3[0];
    } else {
      d0 += 5.25;
      double v4 = da[u0.lo & 7];
    }
    switch ((u0.i == u0.lo ? u0.i : u0.lo) & 3) { case 0: u0.hi = (i0 ^ u0.hi); break; case 1: f1 = (f0 - u0.f); goto case 0; case 2: l0 = h.l; break; }
    switch (17 & 3) { case 0: i0 = u0.i; break; case 1: f0 = (u0.l < w1 ? u0.f : u0.f); goto case 0; case 2: l0 = (l0 << 9); break; }
    try {
      float v5 = ((f0 * u0.f) - fa[(i0 >> 3) & 7]);
      int v6 = (u0.hi + ia[(i1 | i1) & 7]);
      if (((d0 - u0.d) * h.d) >= BitConverter.Int64BitsToDouble((l0 | l0))) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      switch (u0.hi & 3) { case 0: i0 = (i0 - u0.i); break; case 1: f1 = h.f; goto case 0; case 2: w1 = u0.l; break; }
    }
    if (fa[u0.i & 7] >= 8.5f) {
      u0.l = l0;
      u0.l += l0;
      double v7 = da[ia.Length & 7];
    } else {
      foreach (int k7 in ia) {
        for (int k8 = 0; k8 < 6 && (u0.f * f1) <= u0.g; k8++) {
          ReadOnlySpan<int> v10 = n1;
          if ((u0.i - BitConverter.SingleToInt32Bits(u0.f)) == ((u0.d <= d0 ? u0.lo : k7) & BitConverter.SingleToInt32Bits(f1))) break;
          ia[23 & 7] = v10.Length;
          if (v10.Length > 3) i1 = v10[1];
          w1 = la[u0.i & 7];
          long v11 = (l0 - la[91 & 7]);
        }
        d0 += w0;
        if (4.25 >= da[u0.i & 7]) {
          if (u0.lo >= ia[u0.i & 7]) {
            float v12 = ((u0.f - (float)i0) * ((u0.f * u0.f) * u0.f));
          }
        }
        double v13 = d0;
        h.i = ia[((u0.hi == u0.i ? u0.i : u0.i) | (u0.hi + u0.i)) & 7];
      }
      for (int k13 = 7; k13 > 0; k13--) {
        if (la[u0.lo & 7] <= (u0.l | (w1 << 3))) {
          if (10 != 16) {
            if (ia[unchecked((short)i0) & 7] > i0) {
              long v15 = w1;
              double v16 = 5.25;
            }
            if (25 <= ((i1 * u0.hi) != (u0.lo - i0) ? (l0 != u0.l ? u0.lo : u0.i) : (u0.hi + u0.hi))) {
              f1 += (((u0.f * f0) * f1) - u0.f);
            }
            if (ia[unchecked((short)i0) & 7] < ((k13 == i0 ? u0.i : i1) >> 9)) {
              ReadOnlySpan<int> v17 = h.a;
              h.i = v17.Length;
              if (v17.Length > 3) i0 = v17[1];
              float v18 = (float)ia[unchecked((byte)u0.i) & 7];
            }
          }
          long v19 = u0.l;
          float v20 = fa[ia[47 & 7] & 7];
        }
        int v21 = k13;
        int v22 = (ia[(u0.i * u0.lo) & 7] - (unchecked((short)u0.lo) >> 9));
        double v23 = u0.d;
      }
      w1 += u0.l;
    }
    try {
      try {
        w0 += da[ia.Length & 7];
        if ((ia[u0.i & 7] | unchecked((short)u0.i)) != ((u0.i & u0.i) ^ u0.i)) throw new Exception();
      } catch (Exception) when (h.i++ > -5) {
        u0.d = w0;
      }
      w1 += -6L;
      if (u0.i <= ia[u0.lo & 7]) throw new Exception();
    } catch (Exception) {
      f1 += BitConverter.Int32BitsToSingle((u0.l > u0.l ? i1 : u0.lo));
    } finally {
      float v24 = h.f;
    }
    try {
      da[u0.hi & 7] += 3.25;
      double v25 = da[ia[i0 & 7] & 7];
      i1 = (u0.hi | ia[u0.i & 7]);
      if (ia.Length >= u0.hi) throw new Exception();
    } catch (Exception) {
      for (int k25 = 0; k25 < 9; k25++) {
        if ((la[i1 & 7] - BitConverter.DoubleToInt64Bits(d0)) <= l0) continue;
        foreach (int k26 in ia) {
          if (u0.i < u0.i) {
            float v28 = f1;
            double v29 = (u0.d + 6.25);
          }
          if (((u0.f * u0.f) * (u0.f * u0.g)) >= (u0.g + (u0.g < f1 ? u0.f : u0.f))) {
            ReadOnlySpan<int> v30 = n1;
            i0 = v30.Length;
            if (v30.Length > 3) i1 = v30[2];
          }
        }
        float v31 = f0;
        la[(u0.i + u0.hi) & 7] = la[k25 & 7];
        int v32 = (u0.f <= ((f1 + u0.g) + (u0.g * v31)) ? 87 : (ia.Length * 28));
        if (la[(u0.i + u0.i) & 7] == l0) {
          ia[(u0.lo | i0) & 7] = i0;
        }
      }
      foreach (int k32 in ia) {
        for (int k33 = 0; k33 < 5 && h.d < (double)u0.lo; k33++) {
          i1 = (45 ^ unchecked((short)94));
          long v35 = 23L;
          f0 += f1;
          if (ia[(i1 - i1) & 7] == 25) continue;
        }
        for (int k35 = 0; k35 < 6; k35++) {
          if (u0.hi <= ia[i1 & 7]) {
            if (da[u0.lo & 7] != u0.d) {
              long v37 = (5L >> 1);
              ReadOnlySpan<int> v38 = n1;
              u0.lo = v38.Length;
              if (v38.Length > 3) h.i = v38[3];
            }
            Span<int> v39 = h.a;
            h.i = v39.Length;
            if (v39.Length > 3) ia[u0.i & 7] = v39[1];
          }
          long v40 = ((u0.d + w0) >= u0.d ? l0 : u0.l);
          if (da[(u0.i >> 1) & 7] != u0.d) {
            if (d0 > (double)(u0.lo > u0.lo ? u0.lo : u0.i)) {
              int v41 = 51;
            }
            f1 = 1.5f;
            long v42 = unchecked((uint)ia.Length);
          }
          double v43 = d0;
          if (u0.l == (h.l >> 2)) {
            double v44 = (((u0.d - v43) * w0) - u0.d);
          }
        }
        long v45 = u0.l;
        try {
          int v46 = (34 + ((i1 | u0.hi) << 4));
          Span<int> v47 = n1;
          u0.i = v47.Length;
          if (v47.Length > 3) i0 = v47[3];
          if (BitConverter.Int64BitsToDouble(w1) != da[(u0.hi - k32) & 7]) throw new Exception();
        } catch (Exception) {
          if (h.f <= (u0.f + (float)u0.lo)) {
            la[u0.hi & 7] += (long)((w1 != v45 ? u0.hi : i1) * (i1 | u0.lo));
            if (8.25 == d0) {
              double v48 = da[(u0.i * 62) & 7];
              i1 = (ia.Length << 4);
              u0.lo = ((u0.lo | (u0.lo + u0.lo)) & ia[ia[u0.hi & 7] & 7]);
            }
            if (u0.l >= (u0.l << 6)) {
              if (((u0.g * u0.g) + (f1 + f0)) != 4.5f) {
                if (u0.lo <= u0.i) {
                  u0.f = u0.f;
                }
                d0 += u0.d;
                if (u0.l != ((w0 < d0 ? w1 : u0.l) * (w1 | u0.l))) {
                  u0.g += (u0.f + u0.g);
                  float v49 = (BitConverter.Int32BitsToSingle(2) * (u0.g + (u0.f - f1)));
                }
              }
            }
          }
        }
        long v50 = (u0.l * u0.l);
      }
    }
    h.r = u0.hi; return l0;
  }
  [MethodImpl(NI)] static int M52(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    float w0 = f1;
    long w1 = la[21 & 7];
    f1 = w0;
    d0 += ((double)(i1 + i0) + da[(i0 & i1) & 7]);
    for (int k0 = 0; k0 < 9 && f0 <= (w0 - f0); k0++) {
      if (unchecked((byte)ia[i0 & 7]) > i1) continue;
      if (f1 == (3.25 < d0 ? (float)d0 : f1)) {
        for (int k1 = 0; k1 < 7 && da[i1 & 7] > h.d; k1++) {
          double v3 = (double)f0;
          int v4 = unchecked((byte)k1);
          long v5 = 54L;
          Span<int> v6 = h.a;
          i0 = v6.Length;
          if (v6.Length > 3) h.i = v6[0];
        }
      }
      i0 = i1;
    }
    fa[ia[i0 & 7] & 7] = (3.5f - (fa[i0 & 7] - 4.5f));
    Span<int> v7 = ia;
    ia[i1 & 7] = v7.Length;
    if (v7.Length > 3) h.i = v7[2];
    int v8 = 80;
    h.r = (f1 <= (f0 - BitConverter.Int32BitsToSingle(i0)) ? i0 : (i1 & (i0 << 5))); return ((i1 << 4) + i0);
  }
  [MethodImpl(NI)] static double M53(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    int w0 = u0.hi;
    try {
      if (95L != u0.l) {
        int v1 = u0.lo;
        foreach (int k1 in ia) {
          if (u0.l == h.l) break;
          u1.lo = u0.i;
          if (93 <= i1) {
            ReadOnlySpan<int> v3 = n1;
            u0.i = v3.Length;
            if (v3.Length > 3) v1 = v3[1];
          }
        }
      }
      long v4 = (u0.d > u1.d ? 47L : (u1.l < (u1.l - l0) ? unchecked((uint)u0.lo) : 59L));
      da[unchecked((byte)u0.i) & 7] = u0.d;
      if ((unchecked((short)u1.lo) & (u0.i - u1.hi)) == ((w0 * u1.i) | (u1.lo ^ u1.i))) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      d0 = da[(unchecked((byte)u1.i) - (u0.i | w0)) & 7];
    }
    float v5 = u0.f;
    h.f = (float)9;
    float v6 = ((17L != (u1.l | u0.l) ? u1.f : (u0.g - u0.g)) + ((u0.f + u1.f) * u0.g));
    try {
      for (int k6 = 0; k6 < 2; k6++) {
        if ((la[w0 & 7] != u0.l ? (u0.d * u0.d) : da[u0.lo & 7]) <= ((u1.d + u0.d) + da[u0.i & 7])) break;
        h.d += u0.d;
        foreach (int k7 in ia) {
          if ((u0.g == (f0 * u1.f) ? u1.lo : (k6 & u0.lo)) < ((u1.i ^ u1.i) + unchecked((short)u0.hi))) break;
          if (BitConverter.Int32BitsToSingle(u1.i) >= ((k7 <= u1.lo ? u1.f : v5) * (u1.g >= f0 ? f1 : v5))) {
            if (u0.l > la[u0.lo & 7]) {
              u1.l = (((u1.f + u0.f) <= (u1.d < u0.d ? u1.f : u0.f) ? u0.l : (l0 & l0)) >> 9);
              h.d = da[-4 & 7];
              double v9 = (4.25 - u1.d);
            }
            float v10 = ((fa[u1.hi & 7] + 2.5f) <= (3.5f * (u1.g + f1)) ? ((u1.f * u0.f) + (u1.f * u0.f)) : (u0.l == u0.l ? h.f : (u1.g * u1.g)));
          }
          if (ia[i1 & 7] > 60) {
            h.d = da[u0.hi & 7];
            if (5.5f <= (float)u0.d) {
              h.i = (u1.lo ^ i1);
              float v11 = fa[((i0 * u1.lo) & u0.i) & 7];
            }
            int v12 = BitConverter.SingleToInt32Bits(u0.f);
          }
        }
      }
      u1.i = 66;
      h.l = la[((u0.hi | u0.lo) ^ u1.lo) & 7];
      if (u0.lo != ia.Length) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      long v13 = (((u1.l & u1.l) * la[u1.lo & 7]) >> 2);
      la[95 & 7] = (13L == u0.l ? (u1.l | (u0.l | u0.l)) : u1.l);
    }
    h.r = u1.hi; return 8.25;
  }
  [MethodImpl(NI)] static double M54(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    i1 = unchecked((int)((u0.l >> 8) - la[i0 & 7]));
    long v1 = ((h.l ^ 62L) >> 1);
    Span<int> v2 = n1;
    i0 = v2.Length;
    if (v2.Length > 3) u0.hi = v2[3];
    f0 += (u0.f == (u0.f + fa[u0.i & 7]) ? fa[u0.hi & 7] : fa[u0.lo & 7]);
    Span<int> v3 = h.a;
    i0 = v3.Length;
    if (v3.Length > 3) u0.hi = v3[0];
    if (3.5f == fa[(u0.hi & u0.i) & 7]) {
      f0 += (u0.hi <= u0.hi ? h.f : u0.g);
      Span<int> v4 = ia;
      h.i = v4.Length;
      if (v4.Length > 3) u0.hi = v4[3];
    }
    l0 += (u0.f == h.f ? ((l0 - l0) | la[u0.lo & 7]) : ((v1 << 6) >> 8));
    h.r = i0; return u0.d;
  }
  [MethodImpl(NI)] static double M55(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    double w0 = (d0 + (da[i0 & 7] + d0));
    ia[(i1 + i1) & 7] = ((unchecked((int)l0) * 8) + (i0 - i1));
    ReadOnlySpan<int> v1 = n1;
    i1 = v1.Length;
    if (v1.Length > 3) h.i = v1[3];
    int v2 = i0;
    Span<int> v3 = n1;
    v2 = v3.Length;
    if (v3.Length > 3) v2 = v3[1];
    if ((l0 + l0) < l0) {
      if (l0 == l0) {
        int v4 = v2;
        f1 += 1.5f;
      }
    }
    if ((5.25 - (d0 - w0)) < (double)f1) {
      f0 += h.f;
      try {
        for (int k4 = 0; k4 < 5; k4++) {
          if ((BitConverter.DoubleToInt64Bits(d0) ^ l0) >= (l0 >> 2)) break;
          long v6 = h.l;
          h.d = d0;
          if (-8 > unchecked((byte)ia[i0 & 7])) {
            float v7 = f0;
          }
          if ((da[v2 & 7] * 1.25) > (w0 != (w0 + d0) ? (w0 + w0) : (w0 - d0))) {
            la[ia[v2 & 7] & 7] = l0;
            int v8 = (((i0 + i1) ^ ia.Length) & unchecked((int)(v6 & v6)));
          }
          Span<int> v9 = ia;
          ia[(i1 + i0) & 7] = v9.Length;
          if (v9.Length > 3) h.i = v9[3];
        }
        if (i1 < ((d0 > w0 ? i0 : v2) | 32)) throw new Exception();
      } catch (Exception) {
        int v10 = v2;
      } finally {
        if (6.25 < w0) {
          h.f = (f1 + ((f0 + f0) - f0));
          int v11 = unchecked((byte)(i0 | v2));
        }
        i0 = v2;
      }
      float v12 = f0;
    }
    h.r = (((i0 ^ i1) - i0) + ia[i1 & 7]); return 6.25;
  }
  [MethodImpl(NI)] static long M56(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    U u1 = default; u1.l = l0 + 1;
    double w0 = (d0 - 5.25);
    int w1 = (((u1.i - u0.i) * (u0.lo + u0.hi)) + ia[i0 & 7]);
    if (u1.f >= fa[u0.i & 7]) {
      if ((ia[u1.hi & 7] << 3) <= unchecked((byte)ia.Length)) {
        h.f = u0.f;
        foreach (int k0 in ia) {
          w0 = u1.d;
          float v2 = f1;
          u0.d = (double)((u1.hi & u0.i) << 2);
          if (h.f >= ((u1.g + u1.f) * fa[u1.hi & 7])) {
            if (ia[ia.Length & 7] != (ia[u0.hi & 7] | 72)) {
              if (fa[(u1.i & u1.lo) & 7] == (u0.g + fa[u0.i & 7])) {
                if (((k0 ^ u0.lo) & ia[i0 & 7]) < ia[36 & 7]) {
                  u1.g = f1;
                }
                u1.d += (unchecked((byte)(u0.lo + w1)) > u1.hi ? u0.d : w0);
                if (9.25 > u0.d) {
                  d0 += (da[(u0.lo >> 6) & 7] + (da[u1.i & 7] - 2.25));
                  long v3 = la[ia[ia.Length & 7] & 7];
                }
              }
              u1.f += BitConverter.Int32BitsToSingle(unchecked((int)u0.l));
              float v4 = 8.5f;
            }
            float v5 = u1.f;
            Span<int> v6 = h.a;
            w1 = v6.Length;
            if (v6.Length > 3) i1 = v6[1];
          }
          if (27L == 88L) {
            ReadOnlySpan<int> v7 = n1;
            i0 = v7.Length;
            if (v7.Length > 3) h.i = v7[3];
            Span<int> v8 = h.a;
            i1 = v8.Length;
            if (v8.Length > 3) h.i = v8[1];
          }
        }
        double v9 = (double)u0.lo;
      }
      if (((u0.f * f1) - (f0 * f1)) < u0.f) {
        if (u0.i != (u0.i + ia.Length)) {
          float v10 = ((f0 - (u1.f - u1.g)) * u0.g);
          Span<int> v11 = n1;
          u0.i = v11.Length;
          if (v11.Length > 3) u1.hi = v11[0];
          double v12 = (u0.d - u0.d);
        }
        double v13 = (((u1.d - u1.d) + 8.25) >= u0.d ? da[u0.lo & 7] : ((u1.d * u1.d) * da[u0.hi & 7]));
      } else {
        float v14 = fa[ia.Length & 7];
        float v15 = u1.g;
        if (u0.l == ((long)u0.hi | l0)) {
          Span<int> v16 = n1;
          i0 = v16.Length;
          if (v16.Length > 3) i0 = v16[2];
          ReadOnlySpan<int> v17 = n1;
          ia[45 & 7] = v17.Length;
          if (v17.Length > 3) i0 = v17[3];
        }
      }
      for (int k17 = 0; k17 < 5 && fa[u1.hi & 7] <= (u1.f - u0.g); k17++) {
        if (h.f >= 3.5f) {
          double v19 = (d0 - h.d);
          d0 += v19;
          if (unchecked((short)i0) <= (unchecked((byte)u0.hi) | 57)) {
            if ((fa[u1.lo & 7] * 4.5f) == BitConverter.Int32BitsToSingle(w1)) {
              long v20 = unchecked((uint)(k17 - ia[u1.i & 7]));
            }
            int v21 = unchecked((byte)((u1.i != u0.hi ? u0.d : d0) > (d0 + u1.d) ? (k17 << 3) : (f0 != u0.g ? u1.hi : u1.hi)));
          }
        }
        switch (w1 & 3) { case 0: u1.hi = unchecked((int)u0.l); break; case 1: f0 = fa[u0.hi & 7]; goto case 0; case 2: la[ia[u0.lo & 7] & 7] = (u0.l + l0); break; }
        long v22 = la[u0.i & 7];
      }
    }
    u0.d = (u0.d + w0);
    long v23 = (ia.Length != 47 ? BitConverter.DoubleToInt64Bits((double)f1) : u1.l);
    w1 = u0.lo;
    w0 += ((u1.l >> 8) >= (BitConverter.DoubleToInt64Bits(u1.d) | (u0.l - l0)) ? 1.25 : u1.d);
    h.r = ia[ia.Length & 7]; return la[ia[9 & 7] & 7];
  }
  [MethodImpl(NI)] static float M57(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    double w0 = 3.25;
    u0.l += ((u0.l ^ (l0 | u0.l)) ^ ((i0 == u0.hi ? u0.l : u0.l) & l0));
    double v1 = da[((u0.lo | u0.i) >> 3) & 7];
    try {
      float v2 = (8.5f - h.f);
      if ((ia[u0.lo & 7] >> 8) == (i0 - (u0.i & u0.lo))) throw new Exception();
    } catch (Exception) when (h.i++ > -5) {
      int v3 = u0.i;
    } finally {
      if ((la[u0.hi & 7] == la[u0.hi & 7] ? (u0.i <= u0.hi ? d0 : d0) : u0.d) != ((u0.l <= u0.l ? u0.d : w0) * 2.25)) {
        if (v1 <= (double)ia[u0.i & 7]) {
          if (2.25 >= 8.25) {
            u0.lo = u0.i;
            ReadOnlySpan<int> v4 = h.a;
            u0.i = v4.Length;
            if (v4.Length > 3) i1 = v4[0];
          }
        }
        if (i0 >= ((f0 + u0.f) > (u0.f - u0.g) ? ia[u0.i & 7] : ia[i1 & 7])) {
          if (ia[unchecked((int)u0.l) & 7] != u0.hi) {
            if ((fa[u0.hi & 7] + BitConverter.Int32BitsToSingle(i1)) < ((u0.g - u0.g) - fa[u0.lo & 7])) {
              int v5 = unchecked((byte)unchecked((short)-4));
              double v6 = da[BitConverter.SingleToInt32Bits((u0.f + f0)) & 7];
              if (u0.d > h.d) {
                ia[u0.i & 7] = (u0.lo << 5);
                if (u0.lo <= ia[ia[u0.i & 7] & 7]) {
                  if (i0 > ((u0.f * u0.g) < fa[i0 & 7] ? (u0.lo * u0.hi) : u0.i)) {
                    double v7 = u0.d;
                    f0 += (((float)v6 - u0.f) - ((f1 - f1) + (f1 + u0.f)));
                  }
                }
                float v8 = (((f1 + u0.g) - (u0.f - u0.f)) + f0);
              }
            }
            if (d0 > h.d) {
              if (((d0 + u0.d) + da[i1 & 7]) < v1) {
                w0 += v1;
                long v9 = ((h.l & 14L) == (h.f > u0.g ? 7L : unchecked((uint)u0.lo)) ? la[(i1 << 6) & 7] : l0);
                if ((76 - unchecked((int)u0.l)) <= ((i1 ^ u0.lo) >> 2)) {
                  if (u0.d > 9.25) {
                    if (h.f == f0) {
                      if (l0 <= ((f0 + u0.f) >= (f1 + u0.f) ? (long)u0.lo : la[i1 & 7])) {
                        u0.i += 97;
                        if (((u0.lo | u0.lo) + unchecked((short)i0)) == u0.hi) {
                          double v10 = da[unchecked((short)ia[u0.lo & 7]) & 7];
                          long v11 = (((u0.l | v9) ^ 37L) & 28L);
                          if ((u0.l >= (u0.l + u0.l) ? 29 : 21) < u0.i) {
                            i1 = ((ia[i1 & 7] - u0.hi) - (u0.i ^ i1));
                            long v12 = la[76 & 7];
                          }
                        }
                      }
                    }
                    fa[u0.lo & 7] = u0.f;
                  }
                }
              }
              long v13 = l0;
            }
          }
          if (f1 > ((u0.f - f1) + (u0.g - f0))) {
            w0 += h.d;
          }
          float v14 = (float)u0.lo;
        }
      }
      long v15 = (u0.l <= (la[u0.hi & 7] << 4) ? la[(i1 + u0.i) & 7] : 95L);
    }
    double v16 = (((u0.d - w0) * v1) - ((u0.d > v1 ? w0 : w0) - (i1 < u0.i ? u0.d : v1)));
    for (int k16 = 0; k16 < 9 && (v16 - d0) != (v16 - v16); k16++) {
      w0 = ((3.25 + (double)u0.lo) * da[(u0.i * i1) & 7]);
      long v18 = (ia.Length >= u0.lo ? (la[i1 & 7] ^ (u0.l + u0.l)) : u0.l);
    }
    float v19 = ((u0.f * BitConverter.Int32BitsToSingle(u0.hi)) * (u0.f - (u0.g + f0)));
    h.r = (u0.lo + ia[u0.lo & 7]); return u0.f;
  }
  [MethodImpl(NI)] static float M58(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    U u0 = default; u0.l = l0 + 0;
    long w0 = (((u0.l - l0) - (l0 - u0.l)) | h.l);
    long w1 = (h.l & (u0.l + BitConverter.DoubleToInt64Bits(d0)));
    if ((float)u0.i >= ((u0.l <= l0 ? u0.f : u0.g) * f0)) {
      u0.l += u0.l;
    }
    float v1 = u0.f;
    if ((double)(float)u0.hi <= BitConverter.Int64BitsToDouble((u0.hi < u0.lo ? w1 : w1))) {
      switch ((u0.d < u0.d ? i0 : u0.lo) & 3) { case 0: i1 = ia[i0 & 7]; break; case 1: f0 = (v1 - v1); goto case 0; case 2: w0 = (u0.d > u0.d ? w0 : l0); break; }
      h.d = da[u0.lo & 7];
    }
    u0.d = u0.d;
    float v2 = fa[(ia.Length + (i1 >> 9)) & 7];
    double v3 = (30L < (u0.l ^ la[u0.lo & 7]) ? (d0 + (u0.d + d0)) : h.d);
    long v4 = (((u0.d * v3) + (u0.d + u0.d)) >= (2.25 - (u0.d - d0)) ? la[i0 & 7] : u0.l);
    h.r = (u0.lo * u0.lo); return (u0.f + f1);
  }
  [MethodImpl(NI)] static int M59(H h, int[] ia, long[] la, float[] fa, double[] da, int[] n1, int i0, int i1, long l0, float f0, float f1, double d0) {
    float w0 = (f0 + (float)(d0 * d0));
    long v1 = ((l0 & unchecked((uint)i0)) * (h.l - unchecked((uint)i0)));
    i0 += (ia[ia[i1 & 7] & 7] + (54 - ia[i1 & 7]));
    if (i1 > BitConverter.SingleToInt32Bits((f0 * f1))) {
      i1 += ia[i0 & 7];
    } else {
      if (l0 > l0) {
        fa[i1 & 7] = f0;
      } else {
        try {
          float v2 = ((float)(i0 << 8) - (w0 + fa[i0 & 7]));
          if ((i0 ^ ia[i0 & 7]) > (ia.Length >> 6)) throw new Exception();
        } catch (Exception) when (h.i++ > -5) {
          double v3 = d0;
        } finally {
          long v4 = 28L;
          h.i = ia[((i0 >> 6) + ia[i1 & 7]) & 7];
        }
        h.i = unchecked((int)v1);
        for (int k4 = 0; k4 < 5 && (i1 * i1) != i1; k4++) {
          f0 = 6.5f;
          fa[(d0 < d0 ? i1 : k4) & 7] = f0;
          if (((long)i0 - l0) >= v1) continue;
        }
      }
      h.i = (i0 >> 9);
      int v6 = i0;
    }
    for (int k6 = 0; k6 < 8; k6++) {
      if ((unchecked((uint)k6) >> 2) >= l0) continue;
      float v8 = f0;
      if ((la[i1 & 7] & 59L) == 52L) {
        int v9 = (i1 & 73);
        int v10 = ia[i0 & 7];
      }
      if ((unchecked((short)k6) >> 8) != (d0 != d0 ? (i1 >> 2) : (i1 + i1))) {
        if (f0 > 7.5f) {
          v1 += la[k6 & 7];
          double v11 = d0;
        }
        float v12 = w0;
        for (int k12 = 0; k12 < 7; k12++) {
          int v14 = k12;
          Span<int> v15 = h.a;
          i0 = v15.Length;
          if (v15.Length > 3) v14 = v15[3];
          double v16 = (d0 * ((d0 + d0) - 3.25));
          la[unchecked((byte)k6) & 7] += l0;
          h.f = (h.f + (v8 - w0));
        }
      } else {
        if (fa[i1 & 7] >= f0) {
          h.d += d0;
        }
        Span<int> v17 = h.a;
        ia[ia[i0 & 7] & 7] = v17.Length;
        if (v17.Length > 3) h.i = v17[0];
        switch (i1 & 3) { case 0: ia[k6 & 7] = ia[i1 & 7]; break; case 1: v8 = (f1 + w0); goto case 0; case 2: v1 = 2L; break; }
      }
    }
    h.r = ia[i0 & 7]; return (((i1 << 3) << 5) & ((l0 + l0) != 44L ? ia[i1 & 7] : (i1 & i1)));
  }
  static void Main() { for (int k = 0; k < 4; k++) {
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M0(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M0 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M1(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M1 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M2(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M2 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M3(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M3 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M4(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M4 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M5(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M5 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M6(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M6 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M7(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M7 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M8(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M8 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M9(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M9 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M10(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M10 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M11(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M11 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M12(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M12 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M13(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M13 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M14(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M14 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M15(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M15 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M16(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M16 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M17(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M17 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M18(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M18 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M19(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M19 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M20(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M20 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M21(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M21 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M22(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M22 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M23(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M23 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M24(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M24 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M25(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M25 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M26(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M26 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M27(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M27 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M28(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M28 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M29(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M29 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M30(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M30 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M31(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M31 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M32(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M32 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M33(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M33 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M34(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M34 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M35(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M35 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M36(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M36 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M37(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M37 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M38(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M38 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M39(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M39 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M40(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M40 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M41(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M41 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M42(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M42 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M43(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M43 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M44(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M44 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M45(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M45 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M46(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M46 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M47(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M47 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M48(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M48 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M49(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M49 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M50(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M50 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M51(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M51 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M52(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M52 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M53(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M53 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M54(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M54 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M55(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M55 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M56(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M56 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M57(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M57 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M58(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M58 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
    { var h = new H(); int[] ia = { 1, 2, 3, 4, 5, 6, 7, k }; long[] la = { 9, 8, 7, 6, 5, 4, 3, k }; float[] fa = { 1.5f, 2, 3, 4, 5, 6, 7, k }; double[] da = { 1, 2, 3.5, 4, 5, 6, 7, k }; string s; try { s = S(M59(h, ia, la, fa, da, k == 1 ? null : ia, k, 3 - k, k * 5L, k + .5f, 2f - k, k * 1.5)); } catch (Exception e) { s = e.GetType().Name; } long c = h.r + h.i * 3L + h.l * 5; foreach (var x in ia) c = c * 31 + x; foreach (var x in la) c = c * 31 + x; foreach (var x in fa) c = c * 31 + S(x).GetHash(); foreach (var x in da) c = c * 31 + S(x).GetHash(); Console.WriteLine($"M59 {k} {s} {c:x} {S(h.f)} {S(h.d)}"); }
  } }
  static int GetHash(this string s) { int h = 7; foreach (char c in s) h = h * 31 + c; return h; }
}
