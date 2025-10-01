namespace App.MethodOverloading.Task1_SumOverloads
{
    public static class SumUtil
    {
        // Складывает два int
        public static int Sum(int a, int b)
        {
            return a + b;
        }

        // Складывает три int
        public static int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        // Складывает произвольное количество значений через params int[]
        public static int Sum(params int[] values)
        {
            if (values == null || values.Length == 0)
                return 0;

            int sum = 0;
            foreach (var v in values)
            {
                sum += v;
            }
            return sum;
        }
    }
}