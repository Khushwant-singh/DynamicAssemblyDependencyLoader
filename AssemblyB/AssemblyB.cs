using System;
using AssemblyA;

namespace AssemblyB
{
    public class ClassB
    {
        public void Execute()
        {
            Console.WriteLine("ClassB executing...");
            var a = new ClassA();
            a.SayHello();
        }
    }
}
