// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.


namespace Runtime_101731;

using System;


public static class Runtime_101731
{
    public static void TestConvertToInt32NativeDouble(double value)
    {
        Func<double, int> func = double.ConvertToIntegerNative<int>;
        int expectedValue = double.ConvertToIntegerNative<int>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToInt32NativeSingle(float value)
    {
        Func<float, int> func = float.ConvertToIntegerNative<int>;
        int expectedValue = float.ConvertToIntegerNative<int>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToInt64NativeDouble(double value)
    {
        Func<double, long> func = double.ConvertToIntegerNative<long>;
        long expectedValue = double.ConvertToIntegerNative<long>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToInt64NativeSingle(float value)
    {
        Func<float, long> func = float.ConvertToIntegerNative<long>;
        long expectedValue = float.ConvertToIntegerNative<long>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToUInt32NativeDouble(double value)
    {
        Func<double, uint> func = double.ConvertToIntegerNative<uint>;
        uint expectedValue = double.ConvertToIntegerNative<uint>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToUInt32NativeSingle(float value)
    {
        Func<float, uint> func = float.ConvertToIntegerNative<uint>;
        uint expectedValue = float.ConvertToIntegerNative<uint>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToUInt64NativeDouble(double value)
    {
        Func<double, ulong> func = double.ConvertToIntegerNative<ulong>;
        ulong expectedValue = double.ConvertToIntegerNative<ulong>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestConvertToUInt64NativeSingle(float value)
    {
        Func<float, ulong> func = float.ConvertToIntegerNative<ulong>;
        ulong expectedValue = float.ConvertToIntegerNative<ulong>(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestReciprocalEstimateDouble(double value)
    {
        Func<double, double> func = double.ReciprocalEstimate;
        double expectedValue = double.ReciprocalEstimate(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestReciprocalEstimateSingle(float value)
    {
        Func<float, float> func = float.ReciprocalEstimate;
        float expectedValue = float.ReciprocalEstimate(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestReciprocalSqrtEstimateDouble(double value)
    {
        Func<double, double> func = double.ReciprocalSqrtEstimate;
        double expectedValue = double.ReciprocalSqrtEstimate(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestReciprocalSqrtEstimateSingle(float value)
    {
        Func<float, float> func = float.ReciprocalSqrtEstimate;
        float expectedValue = float.ReciprocalSqrtEstimate(value);
        Assert.Equal(expectedValue, func(value));
    }
    public static void TestHalfEstimates(float value, float reciprocal, float reciprocalSqrt, float sqrt)
    {
        Half half = (Half)value;

        Assert.InRange((float)Half.ReciprocalEstimate(half), reciprocal - 0.01f, reciprocal + 0.01f);
        Assert.InRange((float)Half.ReciprocalSqrtEstimate(half), reciprocalSqrt - 0.01f, reciprocalSqrt + 0.01f);
        Assert.Equal((Half)sqrt, Half.Sqrt(half));
    }
    static class Assert { public static void Equal<T>(T a, T b) { Console.Write(a.Equals(b) ? " ok" : $" WRONG {a} {b}"); } public static void InRange(float v, float a, float b) { Console.Write(v >= a && v <= b ? " ok" : " WRONG"); } }
    static int Main() {
        Console.Write("\nTestConvertToInt32NativeDouble"); TestConvertToInt32NativeDouble(double.MaxValue);
        Console.Write("\nTestConvertToInt32NativeSingle"); TestConvertToInt32NativeSingle(float.MaxValue);
        Console.Write("\nTestConvertToInt64NativeDouble"); TestConvertToInt64NativeDouble(double.MaxValue);
        Console.Write("\nTestConvertToInt64NativeSingle"); TestConvertToInt64NativeSingle(float.MaxValue);
        Console.Write("\nTestConvertToUInt32NativeDouble"); TestConvertToUInt32NativeDouble(double.MaxValue);
        Console.Write("\nTestConvertToUInt32NativeSingle"); TestConvertToUInt32NativeSingle(float.MaxValue);
        Console.Write("\nTestConvertToUInt64NativeDouble"); TestConvertToUInt64NativeDouble(double.MaxValue);
        Console.Write("\nTestConvertToUInt64NativeSingle"); TestConvertToUInt64NativeSingle(float.MaxValue);
        Console.Write("\nTestReciprocalEstimateDouble"); TestReciprocalEstimateDouble(5);
        Console.Write("\nTestReciprocalEstimateSingle"); TestReciprocalEstimateSingle(5);
        Console.Write("\nTestReciprocalSqrtEstimateDouble"); TestReciprocalSqrtEstimateDouble(-double.Epsilon);
        Console.Write("\nTestReciprocalSqrtEstimateSingle"); TestReciprocalSqrtEstimateSingle(-float.Epsilon);
        Console.Write("\nTestHalfEstimates"); TestHalfEstimates(4.0f, 0.25f, 0.5f, 2.0f);
        Console.WriteLine(); return 100; }
}
