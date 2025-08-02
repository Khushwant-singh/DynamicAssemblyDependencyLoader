using System;
using System.IO;
using System.Reflection;

namespace AssemblyA
{
    public class ClassA
    {
        public void SayHello()
        {

            Console.WriteLine("Hello from" + nameof(ClassA));
        }


     
    }
}
