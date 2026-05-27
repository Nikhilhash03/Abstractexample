using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstractexample
{
   
    abstract class Nikhil
    {
        public void MyName()
        {
            Console.WriteLine("My Name is Nikhil");
        }
        public abstract void display();
    }
    class Razz : Nikhil
    {
        public override void display()
        {
            Console.WriteLine("This is a Abstract class method invoked in derived class");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Nikhil obj = new Razz();
            obj.MyName();
            obj.display();
        }
    }
}
