namespace App.MethodOverloading.Task1_SumOverloads;

public static class SumUtil
{
    public static int Sum(int a, int b)
    {
        return a + b;
    }

    public static int Sum(int a, int b, int c)
    {
        return a + b + c;
    }

    public static int Sum(params int[]? values)
    {
        if (values == null || values.Length == 0)
            return 0;

        int total = 0;
        foreach (var v in values)
        {
            total += v;
        }
        return total;
    }
}