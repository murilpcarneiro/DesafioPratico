using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioPratico
{
    internal class Ex3
    {
        public static void Executar()
        {
            double x;
            string? xtexto = "";
            double y;
            string? ytexto = "";



            while (String.IsNullOrWhiteSpace(xtexto) || !Double.TryParse(xtexto,out x))
            {
                Console.WriteLine("Digite o valor de x: ");
                xtexto = Console.ReadLine();
            }

            while (String.IsNullOrWhiteSpace(ytexto) || !Double.TryParse(ytexto,out y))
            {
                Console.WriteLine("Digite o valor de y: ");
                ytexto = Console.ReadLine();
            }

            Console.WriteLine($"Soma: {Somar(x, y)}");
            Console.WriteLine($"Subtração: {Subtrair(x, y)}");
            Console.WriteLine($"Multiplicação: {Multiplicar(x, y)}");

            if (y == 0)
            {
                Console.WriteLine("Divisão: não é possível dividir por zero.");
            }
            else
            {
                Console.WriteLine($"Divisão: {Dividir(x, y)}");
            }

            Console.WriteLine($"Média: {Media(x, y)}");
        }

        static double Somar(double x, double y)
        {
            return x + y;
        }

        static double Subtrair(double x, double y)
        {
            return x - y;
        }

        static double Multiplicar(double x, double y)
        {
            return x * y;
        }

        static double Dividir(double x, double y)
        {
            return x / y;
        }

        static double Media(double x, double y)
        {
            return (x + y) / 2;
        }
    }
}