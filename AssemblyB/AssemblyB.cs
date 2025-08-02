using System;
using AssemblyA;
using AssemblyC;
namespace AssemblyB
{
    public class ClassB
    {
        public void Execute()
        {
            Console.WriteLine("ClassB executing");
            Console.WriteLine("Hello from" + nameof(ClassB));
            var a = new ClassA();
            a.SayHello();

            var c = new ClassC();
            c.SayHello();
        }
    }
}
