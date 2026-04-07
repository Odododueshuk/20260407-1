using System;

namespace _20260407_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Student s=new Student(1234,"東東",98);
            Console.WriteLine(s.GetName());
            Console.WriteLine(s.Info());
        }
    }


    
}
