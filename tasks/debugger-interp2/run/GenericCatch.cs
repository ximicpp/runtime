// Catches an exception of a generic type after a rethrow, a nested exception and a throw from a finally. The clause has the type parameter of the method or its type.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class E<T> : Exception { }
public static class P
{
    static int s_failed;
    static void Check(string name, bool ok) { if (!ok) { s_failed++; } Console.WriteLine($"{(ok ? "right" : "WRONG")} {name}"); }

    class OfType<T>
    {
        public int Instance(bool nested)
        {
            int r = 0;
            try { try { throw new E<T>(); } catch (E<T>) { r++; if (nested) { throw new E<T>(); } throw; } } catch (E<T>) { r += 10; }
            return r;
        }
        public static int Static(bool nested)
        {
            int r = 0;
            try { try { throw new E<T>(); } catch (E<T>) { r++; if (nested) { throw new E<T>(); } throw; } } catch (E<T>) { r += 10; }
            return r;
        }
    }
    struct OfStruct<T>
    {
        int _r;
        public int Instance(bool nested)
        {
            _r = 0;
            try { try { throw new E<T>(); } catch (E<T>) { _r++; if (nested) { throw new E<T>(); } throw; } } catch (E<T>) { _r += 10; }
            return _r;
        }
    }
    static int Method<T>(bool nested)
    {
        int r = 0;
        try { try { throw new E<T>(); } catch (E<T>) { r++; if (nested) { throw new E<T>(); } throw; } } catch (E<T>) { r += 10; }
        return r;
    }
    static int FromFinally<T>()
    {
        int r = 0;
        try { try { try { throw new InvalidOperationException(); } finally { r++; throw new E<T>(); } } catch (E<T>) { r += 10; } } catch (InvalidOperationException) { r = -1; }
        return r;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw<T>() => throw new E<T>();
    static int Callee<T>()
    {
        int r = 0;
        try { try { Throw<T>(); } catch (E<T>) { r++; Throw<T>(); } finally { r += 100; } } catch (E<T>) { r += 10; }
        return r;
    }
    static int Deep<T>(int n)
    {
        try { if (n == 0) { Throw<T>(); } return Deep<T>(n - 1); }
        catch (E<T>) when (n % 2 == 0) { if (n == 6) { return n; } throw; }
    }
    // A collection while a filter of a shared generic method runs
    static bool Collect<T>(int n) { GC.Collect(); GC.KeepAlive(typeof(T)); return new T[n].Length == n; }
    static int Filter<T>(int n)
    {
        int r = 0; string text = typeof(T).Name;
        try { Throw<T>(); } catch (E<T>) when (Collect<T>(n) && Collect<List<T>>(n)) { r = n + text.Length - typeof(T).Name.Length; }
        return r;
    }
    class Filters<T>
    {
        public int Instance(int n) { try { Throw<T>(); } catch (E<T>) when (Collect<T>(n)) { return n; } return 0; }
        public static int Static(int n) { try { Throw<T>(); } catch (E<T>) when (Collect<T>(n)) { return n; } return 0; }
    }
    static int Nested<T>(int n)
    {
        try { Throw<T>(); }
        catch (E<T>) when (Inner<T>() && Collect<T>(n)) { return n; }
        return 0;
    }
    static bool Inner<T>() { try { try { Throw<T>(); } catch (E<T>) { throw; } } catch (E<T>) { return true; } return false; }

    static void All<T>()
    {
        string t = typeof(T).Name;
        foreach (bool nested in new[] { false, true })
        {
            Check($"type {t} {nested}", new OfType<T>().Instance(nested) == 11); Check($"static {t} {nested}", OfType<T>.Static(nested) == 11);
            Check($"struct {t} {nested}", new OfStruct<T>().Instance(nested) == 11); Check($"method {t} {nested}", Method<T>(nested) == 11);
        }
        Check($"finally {t}", FromFinally<T>() == 11); Check($"callee {t}", Callee<T>() == 111); Check($"deep {t}", Deep<T>(9) == 6);
        Check($"filter {t}", Filter<T>(5) == 5); Check($"filter in type {t}", new Filters<T>().Instance(5) == 5); Check($"filter in static {t}", Filters<T>.Static(5) == 5);
        Check($"nested in filter {t}", Nested<T>(5) == 5);
    }
    public static int Main()
    {
        All<string>(); All<int>(); All<object>(); All<List<string>>(); All<KeyValuePair<string, int>>();
        return s_failed == 0 ? 100 : 101;
    }
}
