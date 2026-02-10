namespace caluculationsAll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            caluculations obj = new caluculations();
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int res1 = obj.Add(a, b);
            Console.WriteLine("Addition result is:" + res1);
            res1 = obj.sub(a, b);
            Console.WriteLine("subraction result is:" + res1);
            res1 = obj.mul(a, b);
            Console.WriteLine("mul result is:" + res1);
            double res2 = obj.div(a, b);
            Console.WriteLine("division result is:" + res2);
            Console.ReadLine();
        }
    }
}
