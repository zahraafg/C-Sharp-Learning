using System;

/* Mövzu: String Methods – Replace() */

namespace MyFirstProgram
{
    internal class Program_32
    {
        public static void Run()
        {
            /* Replace()
            Bir hissəni başqa hissə ilə əvəz edir. */

            string phoneNumber = "+994/077/301/59/14";

            phoneNumber = phoneNumber.Replace("/", "-");

            Console.WriteLine(phoneNumber);

            Console.ReadKey();
        }
    }
}
