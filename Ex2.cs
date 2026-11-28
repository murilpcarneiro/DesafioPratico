using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioPratico
{
    internal class Ex2
    {
        public static void Executar()
        {
            string? nome = "";
            string? sobrenome = "";

            while (String.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("Digite Seu Nome: ");
                nome = Console.ReadLine();
            }
            while (String.IsNullOrWhiteSpace(sobrenome))
            {
                Console.WriteLine("Digite Seu Sobrenome: ");
                sobrenome = Console.ReadLine();
            }
            
            Console.WriteLine($"{nome} {sobrenome}");
        }
    }
}
