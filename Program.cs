using System;
using Function_test;
using Human_NS;

namespace Program
{
    public class Test
    {
        public static void Main()
        {
            Function_test.Function_test.My_function("Ye Win Hlaing");
            int num = Function_test.Function_test.Addition(4, 5);
            System.Console.WriteLine($"Addition : {num}");
            Human human = new Human("Ye Win Hlaing", 20, "088338923", "Goat");

            System.Console.WriteLine(human.Age);
        }
    }
}