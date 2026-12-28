using System;
class P
{
    static int N;
    static bool Filter(int y)
    {
        N++;
        return y > 5;
    }
    static int A(int x)
    {
        int y = x;
        try
        {
            throw new NullReferenceException();
        }
        catch (NullReferenceException)
            when (Filter(y))
        {
            y++;
        }
        N += y;
        return y;
    }
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("r " + A(1));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.GetType());
        }
    }
}
