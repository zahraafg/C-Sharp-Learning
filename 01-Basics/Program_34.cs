using System;

/* Mövzu: String Methods – Substring() */

namespace MyFirstProgram
{
    internal class Program_34
    {
        public static void Run()
        {
            /* Substring()
            Mətnin müəyyən hissəsini götürür. */

            string fullName = "Zahra Yaghoubi";

            string firstName = fullName.Substring(0, 5);

            string lastName = fullName.Substring(6, 7);

            Console.WriteLine(fullName);
            Console.WriteLine(firstName);
            Console.WriteLine(lastName);

            Console.ReadKey();
        }
    }
}
