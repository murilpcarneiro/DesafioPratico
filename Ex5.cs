using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioPratico
{
    internal class Ex5
    {
        public static void Executar()
        {
            string placa = "";
            placa = Console.ReadLine();

            if (placa.Length != 7)
            {
                Console.WriteLine("Falso");
                return;
            }
            bool condicao = (Char.IsAsciiLetter(placa[0]) && Char.IsAsciiLetter(placa[1]) && Char.IsAsciiLetter(placa[2]) && Char.IsAsciiDigit(placa[3]) && Char.IsAsciiDigit(placa[4]) && Char.IsAsciiDigit(placa[5]) && Char.IsAsciiDigit(placa[6]));
            Console.WriteLine(condicao ? "Verdadeiro" : "Falso");
        }
    }
}
