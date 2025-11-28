using System;
namespace Uppgift3_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Har du gått på gymnasiet Ja/nej");
            string svar = Console.ReadLine();
            Console.WriteLine("Hur gammal är du");
            int age = int.Parse(Console.ReadLine());

            if (svar == "ja" && age <= 22)
            {
                Console.WriteLine("Vi vill gärna anställa dig");
            }
            else
            {
                Console.WriteLine("vi letar tyvär efter någon annan");
            }
        }  
    }
}