namespace OopsStaticConstructor_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("constuctor program is running");
            myclass mc1 = new myclass(10);
            mc1.displaydata();
            myclass mc2 = new myclass(10);
            mc2.displaydata();
            myclass mc3 = new myclass(10);
            mc3.displaydata();
            Console.ReadLine();
        }
    }
}
