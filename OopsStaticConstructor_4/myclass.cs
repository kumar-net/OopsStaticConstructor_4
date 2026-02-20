using System;
using System.Collections.Generic;
using System.Text;

namespace OopsStaticConstructor_4
{
    public class myclass
    {
        public int a;
        public static int b;

        public myclass(int c)
        { //instance variable wil change for every object and it will recreated
            a = c;
            b = 10;
            Console.WriteLine("Non static constructor is calling");
        }//here we are assigning values for static variable in nonstatic constructor only and every time object is created static variable is also 
        //recreated in that way it can loose the static nature gradually best is to use static constructor only

        public void displaydata()
        {
            Console.WriteLine("The value of a is " + a);
            Console.WriteLine("The value of b is " + b);
        }
    
    
    }
}
