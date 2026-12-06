using System;

/* Mövzu: String Methods – Insert() */

namespace MyFirstProgram
{
    internal class Program_33
    {
        public static void Run()
        {
            string fullName = "Zahra Yaghoubi";

            string userName = fullName.Insert(0, "@");
            // string userName = fullName.Insert(0, "Ms.");

            Console.WriteLine(userName);

            Console.ReadKey();
        }
    }
}
