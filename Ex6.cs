using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioPratico
{
    internal class Ex6
    {
        public static void Executar()
        {
            DateTime data = DateTime.Now;

            Console.WriteLine(data.ToString("dddd, dd 'de' MMMM 'de' yyyy, HH:mm:ss"));
            Console.WriteLine(data.ToString("dd/MM/yyyy"));
            Console.WriteLine(data.ToString("HH:mm"));
            Console.WriteLine(data.ToString("dd 'de' MMMM 'de' yyyy"));
        }
    }
}
