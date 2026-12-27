using System; using System.Threading.Tasks;
class P
{
    static int N;
    static async Task<int> Leaf(int x)
    {
        if (x > 5) await Task.Yield();
        return x + 1;
    }
    static async Task<int> A(int x)
    {
        int y = 1;
        try
        {
            try
            {
                y = await Leaf(x);
                N += y;
            }
            finally
            {
                N++;
            }
            throw new NullReferenceException();
        }
        catch (ArgumentException) when (y > 0)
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
            Console.WriteLine("r " + A(1).GetAwaiter().GetResult());
        }
        catch (Exception e)
        {
            Console.WriteLine(e.GetType());
        }
    }
}
