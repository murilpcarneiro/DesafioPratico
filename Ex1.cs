using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioPratico
{
    internal class Ex1
    {
        public static void Executar()
        {
            String? name = "";
            while (String.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Digite seu nome: ");
                name = Console.ReadLine();
            }
            Console.WriteLine($"Olá, {name}! Seja muito bem-vindo!");
        }
    }
}
