using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioPratico
{
    internal class Ex4
    {
        public static void Executar()
        {
            Console.WriteLine("Escreva um texto");
            string? texto = Console.ReadLine();

            if (texto == null)
            {
                Console.WriteLine("Texto Inválido");
                return;
            }

            Console.WriteLine($"Qtd: {texto.Length}");
        }
    }
}
