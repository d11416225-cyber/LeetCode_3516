namespace LeetCode_3516
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine("Enter x");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter y");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter z");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("The Answer:");
            Console.WriteLine(FindClosest(a, b, c));

            //回傳值 int 1 or 2 or0 gj 輸入 x y z
            int FindClosest(int x, int y, int z)
            {
                //1. 輸入
                //先算 x與y 到z的距離
                int dX = x - z;
                int dY = y - z;

                //2. 處理
                if (dX < 0) dX = -dX;
                if (dY < 0) dY = -dY;

                //3.輸出
                if (dX < dY)
                {
                    return 1;
                }
                else if (dX > dY)
                {
                    return 2;
                }
                else
                {
                    return 0;
                }
            }








        }
    }
}
