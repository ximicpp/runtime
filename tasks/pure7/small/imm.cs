using System; using System.Runtime.CompilerServices;
static class P { const MethodImplOptions N=MethodImplOptions.NoInlining;
 [MethodImpl(N)] static long A0(long x)=>unchecked(x + (int.MinValue));
 [MethodImpl(N)] static long A1(long x)=>unchecked((int)x + (int.MinValue));
 [MethodImpl(N)] static long A2(long x)=>unchecked((int.MinValue) + x);
 [MethodImpl(N)] static long A3(long x)=>unchecked((int.MinValue) + (int)x);
 [MethodImpl(N)] static long A4(long x){ long y=x*3; if(x>5) y=unchecked(y + (int.MinValue)); return y; }
 [MethodImpl(N)] static long A5(long x){ long k=int.MinValue; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A6(long x)=>unchecked(x + (int.MaxValue));
 [MethodImpl(N)] static long A7(long x)=>unchecked((int)x + (int.MaxValue));
 [MethodImpl(N)] static long A8(long x)=>unchecked((int.MaxValue) + x);
 [MethodImpl(N)] static long A9(long x)=>unchecked((int.MaxValue) + (int)x);
 [MethodImpl(N)] static long A10(long x){ long y=x*3; if(x>5) y=unchecked(y + (int.MaxValue)); return y; }
 [MethodImpl(N)] static long A11(long x){ long k=int.MaxValue; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A12(long x)=>unchecked(x + (-1));
 [MethodImpl(N)] static long A13(long x)=>unchecked((int)x + (-1));
 [MethodImpl(N)] static long A14(long x)=>unchecked((-1) + x);
 [MethodImpl(N)] static long A15(long x)=>unchecked((-1) + (int)x);
 [MethodImpl(N)] static long A16(long x){ long y=x*3; if(x>5) y=unchecked(y + (-1)); return y; }
 [MethodImpl(N)] static long A17(long x){ long k=-1; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A18(long x)=>unchecked(x + (1));
 [MethodImpl(N)] static long A19(long x)=>unchecked((int)x + (1));
 [MethodImpl(N)] static long A20(long x)=>unchecked((1) + x);
 [MethodImpl(N)] static long A21(long x)=>unchecked((1) + (int)x);
 [MethodImpl(N)] static long A22(long x){ long y=x*3; if(x>5) y=unchecked(y + (1)); return y; }
 [MethodImpl(N)] static long A23(long x){ long k=1; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A24(long x)=>unchecked(x + (0x80000000L));
 [MethodImpl(N)] static long A25(long x)=>unchecked((0x80000000L) + x);
 [MethodImpl(N)] static long A26(long x){ long y=x*3; if(x>5) y=unchecked(y + (0x80000000L)); return y; }
 [MethodImpl(N)] static long A27(long x){ long k=0x80000000L; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A28(long x)=>unchecked(x + (-0x80000001L));
 [MethodImpl(N)] static long A29(long x)=>unchecked((-0x80000001L) + x);
 [MethodImpl(N)] static long A30(long x){ long y=x*3; if(x>5) y=unchecked(y + (-0x80000001L)); return y; }
 [MethodImpl(N)] static long A31(long x){ long k=-0x80000001L; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A32(long x)=>unchecked(x + (short.MinValue));
 [MethodImpl(N)] static long A33(long x)=>unchecked((int)x + (short.MinValue));
 [MethodImpl(N)] static long A34(long x)=>unchecked((short.MinValue) + x);
 [MethodImpl(N)] static long A35(long x)=>unchecked((short.MinValue) + (int)x);
 [MethodImpl(N)] static long A36(long x){ long y=x*3; if(x>5) y=unchecked(y + (short.MinValue)); return y; }
 [MethodImpl(N)] static long A37(long x){ long k=short.MinValue; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A38(long x)=>unchecked(x + (0x7FFFFFFF00000000L));
 [MethodImpl(N)] static long A39(long x)=>unchecked((0x7FFFFFFF00000000L) + x);
 [MethodImpl(N)] static long A40(long x){ long y=x*3; if(x>5) y=unchecked(y + (0x7FFFFFFF00000000L)); return y; }
 [MethodImpl(N)] static long A41(long x){ long k=0x7FFFFFFF00000000L; for(int i=0;i<3;i++) x=unchecked(x + k); return x; }
 [MethodImpl(N)] static long A42(long x)=>unchecked(x - (int.MinValue));
 [MethodImpl(N)] static long A43(long x)=>unchecked((int)x - (int.MinValue));
 [MethodImpl(N)] static long A44(long x)=>unchecked((int.MinValue) - x);
 [MethodImpl(N)] static long A45(long x)=>unchecked((int.MinValue) - (int)x);
 [MethodImpl(N)] static long A46(long x){ long y=x*3; if(x>5) y=unchecked(y - (int.MinValue)); return y; }
 [MethodImpl(N)] static long A47(long x){ long k=int.MinValue; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A48(long x)=>unchecked(x - (int.MaxValue));
 [MethodImpl(N)] static long A49(long x)=>unchecked((int)x - (int.MaxValue));
 [MethodImpl(N)] static long A50(long x)=>unchecked((int.MaxValue) - x);
 [MethodImpl(N)] static long A51(long x)=>unchecked((int.MaxValue) - (int)x);
 [MethodImpl(N)] static long A52(long x){ long y=x*3; if(x>5) y=unchecked(y - (int.MaxValue)); return y; }
 [MethodImpl(N)] static long A53(long x){ long k=int.MaxValue; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A54(long x)=>unchecked(x - (-1));
 [MethodImpl(N)] static long A55(long x)=>unchecked((int)x - (-1));
 [MethodImpl(N)] static long A56(long x)=>unchecked((-1) - x);
 [MethodImpl(N)] static long A57(long x)=>unchecked((-1) - (int)x);
 [MethodImpl(N)] static long A58(long x){ long y=x*3; if(x>5) y=unchecked(y - (-1)); return y; }
 [MethodImpl(N)] static long A59(long x){ long k=-1; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A60(long x)=>unchecked(x - (1));
 [MethodImpl(N)] static long A61(long x)=>unchecked((int)x - (1));
 [MethodImpl(N)] static long A62(long x)=>unchecked((1) - x);
 [MethodImpl(N)] static long A63(long x)=>unchecked((1) - (int)x);
 [MethodImpl(N)] static long A64(long x){ long y=x*3; if(x>5) y=unchecked(y - (1)); return y; }
 [MethodImpl(N)] static long A65(long x){ long k=1; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A66(long x)=>unchecked(x - (0x80000000L));
 [MethodImpl(N)] static long A67(long x)=>unchecked((0x80000000L) - x);
 [MethodImpl(N)] static long A68(long x){ long y=x*3; if(x>5) y=unchecked(y - (0x80000000L)); return y; }
 [MethodImpl(N)] static long A69(long x){ long k=0x80000000L; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A70(long x)=>unchecked(x - (-0x80000001L));
 [MethodImpl(N)] static long A71(long x)=>unchecked((-0x80000001L) - x);
 [MethodImpl(N)] static long A72(long x){ long y=x*3; if(x>5) y=unchecked(y - (-0x80000001L)); return y; }
 [MethodImpl(N)] static long A73(long x){ long k=-0x80000001L; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A74(long x)=>unchecked(x - (short.MinValue));
 [MethodImpl(N)] static long A75(long x)=>unchecked((int)x - (short.MinValue));
 [MethodImpl(N)] static long A76(long x)=>unchecked((short.MinValue) - x);
 [MethodImpl(N)] static long A77(long x)=>unchecked((short.MinValue) - (int)x);
 [MethodImpl(N)] static long A78(long x){ long y=x*3; if(x>5) y=unchecked(y - (short.MinValue)); return y; }
 [MethodImpl(N)] static long A79(long x){ long k=short.MinValue; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A80(long x)=>unchecked(x - (0x7FFFFFFF00000000L));
 [MethodImpl(N)] static long A81(long x)=>unchecked((0x7FFFFFFF00000000L) - x);
 [MethodImpl(N)] static long A82(long x){ long y=x*3; if(x>5) y=unchecked(y - (0x7FFFFFFF00000000L)); return y; }
 [MethodImpl(N)] static long A83(long x){ long k=0x7FFFFFFF00000000L; for(int i=0;i<3;i++) x=unchecked(x - k); return x; }
 [MethodImpl(N)] static long A84(long x)=>unchecked(x * (int.MinValue));
 [MethodImpl(N)] static long A85(long x)=>unchecked((int)x * (int.MinValue));
 [MethodImpl(N)] static long A86(long x)=>unchecked((int.MinValue) * x);
 [MethodImpl(N)] static long A87(long x)=>unchecked((int.MinValue) * (int)x);
 [MethodImpl(N)] static long A88(long x){ long y=x*3; if(x>5) y=unchecked(y * (int.MinValue)); return y; }
 [MethodImpl(N)] static long A89(long x){ long k=int.MinValue; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A90(long x)=>unchecked(x * (int.MaxValue));
 [MethodImpl(N)] static long A91(long x)=>unchecked((int)x * (int.MaxValue));
 [MethodImpl(N)] static long A92(long x)=>unchecked((int.MaxValue) * x);
 [MethodImpl(N)] static long A93(long x)=>unchecked((int.MaxValue) * (int)x);
 [MethodImpl(N)] static long A94(long x){ long y=x*3; if(x>5) y=unchecked(y * (int.MaxValue)); return y; }
 [MethodImpl(N)] static long A95(long x){ long k=int.MaxValue; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A96(long x)=>unchecked(x * (-1));
 [MethodImpl(N)] static long A97(long x)=>unchecked((int)x * (-1));
 [MethodImpl(N)] static long A98(long x)=>unchecked((-1) * x);
 [MethodImpl(N)] static long A99(long x)=>unchecked((-1) * (int)x);
 [MethodImpl(N)] static long A100(long x){ long y=x*3; if(x>5) y=unchecked(y * (-1)); return y; }
 [MethodImpl(N)] static long A101(long x){ long k=-1; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A102(long x)=>unchecked(x * (1));
 [MethodImpl(N)] static long A103(long x)=>unchecked((int)x * (1));
 [MethodImpl(N)] static long A104(long x)=>unchecked((1) * x);
 [MethodImpl(N)] static long A105(long x)=>unchecked((1) * (int)x);
 [MethodImpl(N)] static long A106(long x){ long y=x*3; if(x>5) y=unchecked(y * (1)); return y; }
 [MethodImpl(N)] static long A107(long x){ long k=1; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A108(long x)=>unchecked(x * (0x80000000L));
 [MethodImpl(N)] static long A109(long x)=>unchecked((0x80000000L) * x);
 [MethodImpl(N)] static long A110(long x){ long y=x*3; if(x>5) y=unchecked(y * (0x80000000L)); return y; }
 [MethodImpl(N)] static long A111(long x){ long k=0x80000000L; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A112(long x)=>unchecked(x * (-0x80000001L));
 [MethodImpl(N)] static long A113(long x)=>unchecked((-0x80000001L) * x);
 [MethodImpl(N)] static long A114(long x){ long y=x*3; if(x>5) y=unchecked(y * (-0x80000001L)); return y; }
 [MethodImpl(N)] static long A115(long x){ long k=-0x80000001L; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A116(long x)=>unchecked(x * (short.MinValue));
 [MethodImpl(N)] static long A117(long x)=>unchecked((int)x * (short.MinValue));
 [MethodImpl(N)] static long A118(long x)=>unchecked((short.MinValue) * x);
 [MethodImpl(N)] static long A119(long x)=>unchecked((short.MinValue) * (int)x);
 [MethodImpl(N)] static long A120(long x){ long y=x*3; if(x>5) y=unchecked(y * (short.MinValue)); return y; }
 [MethodImpl(N)] static long A121(long x){ long k=short.MinValue; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A122(long x)=>unchecked(x * (0x7FFFFFFF00000000L));
 [MethodImpl(N)] static long A123(long x)=>unchecked((0x7FFFFFFF00000000L) * x);
 [MethodImpl(N)] static long A124(long x){ long y=x*3; if(x>5) y=unchecked(y * (0x7FFFFFFF00000000L)); return y; }
 [MethodImpl(N)] static long A125(long x){ long k=0x7FFFFFFF00000000L; for(int i=0;i<3;i++) x=unchecked(x * k); return x; }
 [MethodImpl(N)] static long A126(long x)=>unchecked(x & (int.MinValue));
 [MethodImpl(N)] static long A127(long x)=>unchecked((int)x & (int.MinValue));
 [MethodImpl(N)] static long A128(long x)=>unchecked((int.MinValue) & x);
 [MethodImpl(N)] static long A129(long x)=>unchecked((int.MinValue) & (int)x);
 [MethodImpl(N)] static long A130(long x){ long y=x*3; if(x>5) y=unchecked(y & (int.MinValue)); return y; }
 [MethodImpl(N)] static long A131(long x){ long k=int.MinValue; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A132(long x)=>unchecked(x & (int.MaxValue));
 [MethodImpl(N)] static long A133(long x)=>unchecked((int)x & (int.MaxValue));
 [MethodImpl(N)] static long A134(long x)=>unchecked((int.MaxValue) & x);
 [MethodImpl(N)] static long A135(long x)=>unchecked((int.MaxValue) & (int)x);
 [MethodImpl(N)] static long A136(long x){ long y=x*3; if(x>5) y=unchecked(y & (int.MaxValue)); return y; }
 [MethodImpl(N)] static long A137(long x){ long k=int.MaxValue; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A138(long x)=>unchecked(x & (-1));
 [MethodImpl(N)] static long A139(long x)=>unchecked((int)x & (-1));
 [MethodImpl(N)] static long A140(long x)=>unchecked((-1) & x);
 [MethodImpl(N)] static long A141(long x)=>unchecked((-1) & (int)x);
 [MethodImpl(N)] static long A142(long x){ long y=x*3; if(x>5) y=unchecked(y & (-1)); return y; }
 [MethodImpl(N)] static long A143(long x){ long k=-1; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A144(long x)=>unchecked(x & (1));
 [MethodImpl(N)] static long A145(long x)=>unchecked((int)x & (1));
 [MethodImpl(N)] static long A146(long x)=>unchecked((1) & x);
 [MethodImpl(N)] static long A147(long x)=>unchecked((1) & (int)x);
 [MethodImpl(N)] static long A148(long x){ long y=x*3; if(x>5) y=unchecked(y & (1)); return y; }
 [MethodImpl(N)] static long A149(long x){ long k=1; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A150(long x)=>unchecked(x & (0x80000000L));
 [MethodImpl(N)] static long A151(long x)=>unchecked((0x80000000L) & x);
 [MethodImpl(N)] static long A152(long x){ long y=x*3; if(x>5) y=unchecked(y & (0x80000000L)); return y; }
 [MethodImpl(N)] static long A153(long x){ long k=0x80000000L; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A154(long x)=>unchecked(x & (-0x80000001L));
 [MethodImpl(N)] static long A155(long x)=>unchecked((-0x80000001L) & x);
 [MethodImpl(N)] static long A156(long x){ long y=x*3; if(x>5) y=unchecked(y & (-0x80000001L)); return y; }
 [MethodImpl(N)] static long A157(long x){ long k=-0x80000001L; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A158(long x)=>unchecked(x & (short.MinValue));
 [MethodImpl(N)] static long A159(long x)=>unchecked((int)x & (short.MinValue));
 [MethodImpl(N)] static long A160(long x)=>unchecked((short.MinValue) & x);
 [MethodImpl(N)] static long A161(long x)=>unchecked((short.MinValue) & (int)x);
 [MethodImpl(N)] static long A162(long x){ long y=x*3; if(x>5) y=unchecked(y & (short.MinValue)); return y; }
 [MethodImpl(N)] static long A163(long x){ long k=short.MinValue; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A164(long x)=>unchecked(x & (0x7FFFFFFF00000000L));
 [MethodImpl(N)] static long A165(long x)=>unchecked((0x7FFFFFFF00000000L) & x);
 [MethodImpl(N)] static long A166(long x){ long y=x*3; if(x>5) y=unchecked(y & (0x7FFFFFFF00000000L)); return y; }
 [MethodImpl(N)] static long A167(long x){ long k=0x7FFFFFFF00000000L; for(int i=0;i<3;i++) x=unchecked(x & k); return x; }
 [MethodImpl(N)] static long A168(long x)=>unchecked(x | (int.MinValue));
 [MethodImpl(N)] static long A169(long x)=>unchecked((int)x | (int.MinValue));
 [MethodImpl(N)] static long A170(long x)=>unchecked((int.MinValue) | x);
 [MethodImpl(N)] static long A171(long x)=>unchecked((int.MinValue) | (int)x);
 [MethodImpl(N)] static long A172(long x){ long y=x*3; if(x>5) y=unchecked(y | (int.MinValue)); return y; }
 [MethodImpl(N)] static long A173(long x){ long k=int.MinValue; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A174(long x)=>unchecked(x | (int.MaxValue));
 [MethodImpl(N)] static long A175(long x)=>unchecked((int)x | (int.MaxValue));
 [MethodImpl(N)] static long A176(long x)=>unchecked((int.MaxValue) | x);
 [MethodImpl(N)] static long A177(long x)=>unchecked((int.MaxValue) | (int)x);
 [MethodImpl(N)] static long A178(long x){ long y=x*3; if(x>5) y=unchecked(y | (int.MaxValue)); return y; }
 [MethodImpl(N)] static long A179(long x){ long k=int.MaxValue; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A180(long x)=>unchecked(x | (-1));
 [MethodImpl(N)] static long A181(long x)=>unchecked((int)x | (-1));
 [MethodImpl(N)] static long A182(long x)=>unchecked((-1) | x);
 [MethodImpl(N)] static long A183(long x)=>unchecked((-1) | (int)x);
 [MethodImpl(N)] static long A184(long x){ long y=x*3; if(x>5) y=unchecked(y | (-1)); return y; }
 [MethodImpl(N)] static long A185(long x){ long k=-1; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A186(long x)=>unchecked(x | (1));
 [MethodImpl(N)] static long A187(long x)=>unchecked((int)x | (1));
 [MethodImpl(N)] static long A188(long x)=>unchecked((1) | x);
 [MethodImpl(N)] static long A189(long x)=>unchecked((1) | (int)x);
 [MethodImpl(N)] static long A190(long x){ long y=x*3; if(x>5) y=unchecked(y | (1)); return y; }
 [MethodImpl(N)] static long A191(long x){ long k=1; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A192(long x)=>unchecked(x | (0x80000000L));
 [MethodImpl(N)] static long A193(long x)=>unchecked((0x80000000L) | x);
 [MethodImpl(N)] static long A194(long x){ long y=x*3; if(x>5) y=unchecked(y | (0x80000000L)); return y; }
 [MethodImpl(N)] static long A195(long x){ long k=0x80000000L; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A196(long x)=>unchecked(x | (-0x80000001L));
 [MethodImpl(N)] static long A197(long x)=>unchecked((-0x80000001L) | x);
 [MethodImpl(N)] static long A198(long x){ long y=x*3; if(x>5) y=unchecked(y | (-0x80000001L)); return y; }
 [MethodImpl(N)] static long A199(long x){ long k=-0x80000001L; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A200(long x)=>unchecked(x | (short.MinValue));
 [MethodImpl(N)] static long A201(long x)=>unchecked((int)x | (short.MinValue));
 [MethodImpl(N)] static long A202(long x)=>unchecked((short.MinValue) | x);
 [MethodImpl(N)] static long A203(long x)=>unchecked((short.MinValue) | (int)x);
 [MethodImpl(N)] static long A204(long x){ long y=x*3; if(x>5) y=unchecked(y | (short.MinValue)); return y; }
 [MethodImpl(N)] static long A205(long x){ long k=short.MinValue; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A206(long x)=>unchecked(x | (0x7FFFFFFF00000000L));
 [MethodImpl(N)] static long A207(long x)=>unchecked((0x7FFFFFFF00000000L) | x);
 [MethodImpl(N)] static long A208(long x){ long y=x*3; if(x>5) y=unchecked(y | (0x7FFFFFFF00000000L)); return y; }
 [MethodImpl(N)] static long A209(long x){ long k=0x7FFFFFFF00000000L; for(int i=0;i<3;i++) x=unchecked(x | k); return x; }
 [MethodImpl(N)] static long A210(long x)=>unchecked(x ^ (int.MinValue));
 [MethodImpl(N)] static long A211(long x)=>unchecked((int)x ^ (int.MinValue));
 [MethodImpl(N)] static long A212(long x)=>unchecked((int.MinValue) ^ x);
 [MethodImpl(N)] static long A213(long x)=>unchecked((int.MinValue) ^ (int)x);
 [MethodImpl(N)] static long A214(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (int.MinValue)); return y; }
 [MethodImpl(N)] static long A215(long x){ long k=int.MinValue; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A216(long x)=>unchecked(x ^ (int.MaxValue));
 [MethodImpl(N)] static long A217(long x)=>unchecked((int)x ^ (int.MaxValue));
 [MethodImpl(N)] static long A218(long x)=>unchecked((int.MaxValue) ^ x);
 [MethodImpl(N)] static long A219(long x)=>unchecked((int.MaxValue) ^ (int)x);
 [MethodImpl(N)] static long A220(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (int.MaxValue)); return y; }
 [MethodImpl(N)] static long A221(long x){ long k=int.MaxValue; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A222(long x)=>unchecked(x ^ (-1));
 [MethodImpl(N)] static long A223(long x)=>unchecked((int)x ^ (-1));
 [MethodImpl(N)] static long A224(long x)=>unchecked((-1) ^ x);
 [MethodImpl(N)] static long A225(long x)=>unchecked((-1) ^ (int)x);
 [MethodImpl(N)] static long A226(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (-1)); return y; }
 [MethodImpl(N)] static long A227(long x){ long k=-1; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A228(long x)=>unchecked(x ^ (1));
 [MethodImpl(N)] static long A229(long x)=>unchecked((int)x ^ (1));
 [MethodImpl(N)] static long A230(long x)=>unchecked((1) ^ x);
 [MethodImpl(N)] static long A231(long x)=>unchecked((1) ^ (int)x);
 [MethodImpl(N)] static long A232(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (1)); return y; }
 [MethodImpl(N)] static long A233(long x){ long k=1; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A234(long x)=>unchecked(x ^ (0x80000000L));
 [MethodImpl(N)] static long A235(long x)=>unchecked((0x80000000L) ^ x);
 [MethodImpl(N)] static long A236(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (0x80000000L)); return y; }
 [MethodImpl(N)] static long A237(long x){ long k=0x80000000L; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A238(long x)=>unchecked(x ^ (-0x80000001L));
 [MethodImpl(N)] static long A239(long x)=>unchecked((-0x80000001L) ^ x);
 [MethodImpl(N)] static long A240(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (-0x80000001L)); return y; }
 [MethodImpl(N)] static long A241(long x){ long k=-0x80000001L; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A242(long x)=>unchecked(x ^ (short.MinValue));
 [MethodImpl(N)] static long A243(long x)=>unchecked((int)x ^ (short.MinValue));
 [MethodImpl(N)] static long A244(long x)=>unchecked((short.MinValue) ^ x);
 [MethodImpl(N)] static long A245(long x)=>unchecked((short.MinValue) ^ (int)x);
 [MethodImpl(N)] static long A246(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (short.MinValue)); return y; }
 [MethodImpl(N)] static long A247(long x){ long k=short.MinValue; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 [MethodImpl(N)] static long A248(long x)=>unchecked(x ^ (0x7FFFFFFF00000000L));
 [MethodImpl(N)] static long A249(long x)=>unchecked((0x7FFFFFFF00000000L) ^ x);
 [MethodImpl(N)] static long A250(long x){ long y=x*3; if(x>5) y=unchecked(y ^ (0x7FFFFFFF00000000L)); return y; }
 [MethodImpl(N)] static long A251(long x){ long k=0x7FFFFFFF00000000L; for(int i=0;i<3;i++) x=unchecked(x ^ k); return x; }
 static int Main(){ Func<long,long>[] F={A0,A1,A2,A3,A4,A5,A6,A7,A8,A9,A10,A11,A12,A13,A14,A15,A16,A17,A18,A19,A20,A21,A22,A23,A24,A25,A26,A27,A28,A29,A30,A31,A32,A33,A34,A35,A36,A37,A38,A39,A40,A41,A42,A43,A44,A45,A46,A47,A48,A49,A50,A51,A52,A53,A54,A55,A56,A57,A58,A59,A60,A61,A62,A63,A64,A65,A66,A67,A68,A69,A70,A71,A72,A73,A74,A75,A76,A77,A78,A79,A80,A81,A82,A83,A84,A85,A86,A87,A88,A89,A90,A91,A92,A93,A94,A95,A96,A97,A98,A99,A100,A101,A102,A103,A104,A105,A106,A107,A108,A109,A110,A111,A112,A113,A114,A115,A116,A117,A118,A119,A120,A121,A122,A123,A124,A125,A126,A127,A128,A129,A130,A131,A132,A133,A134,A135,A136,A137,A138,A139,A140,A141,A142,A143,A144,A145,A146,A147,A148,A149,A150,A151,A152,A153,A154,A155,A156,A157,A158,A159,A160,A161,A162,A163,A164,A165,A166,A167,A168,A169,A170,A171,A172,A173,A174,A175,A176,A177,A178,A179,A180,A181,A182,A183,A184,A185,A186,A187,A188,A189,A190,A191,A192,A193,A194,A195,A196,A197,A198,A199,A200,A201,A202,A203,A204,A205,A206,A207,A208,A209,A210,A211,A212,A213,A214,A215,A216,A217,A218,A219,A220,A221,A222,A223,A224,A225,A226,A227,A228,A229,A230,A231,A232,A233,A234,A235,A236,A237,A238,A239,A240,A241,A242,A243,A244,A245,A246,A247,A248,A249,A250,A251}; long[] V={0,1,-1,7,int.MinValue,int.MaxValue,long.MinValue,long.MaxValue,0x123456789ABCDEF};
 for(int i=0;i<F.Length;i++) foreach(long v in V) Console.WriteLine("A"+i+" "+v+" "+F[i](v)); return 100; } }