using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu(); 
        }

        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("--------------------------------------------");

            Console.WriteLine("Olá, qual operação deseja realizar?");
            Console.WriteLine("1-Soma");
            Console.WriteLine("2-Subtração");
            Console.WriteLine("3-Multiplicação");
            Console.WriteLine("4-Divsão");
            Console.WriteLine("5-Sair");
            
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("Selecione uma opção:");
            short res = short.Parse(Console.ReadLine());

            switch(res)
            {
                case 1: Soma(); break;
                case 2: Subtracao(); break;
                case 3: Multiplicacao(); break;
                case 4: Divisao(); break;
                case 5: System.Environment.Exit(0); break;
                default: Menu(); break;
            }
        }


        static void Soma()
        {
            Console.Clear();

            Console.WriteLine("Digite o Primeiro Valor:");
            float primeiroN = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Segundo Valor");
            float segundoN = float.Parse(Console.ReadLine());

            float resultado = primeiroN + segundoN;

            Console.WriteLine($"O resultado da operação é {resultado}");
            Console.WriteLine("Tecle qualquer tecla para fechar...");
            Console.ReadKey();
            Menu();

        }

        static void Subtracao()
        {
            Console.Clear();

            Console.WriteLine("Digite o Primeiro Valor:");
            float primeiroN = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Segundo Valor");
            float segundoN = float.Parse(Console.ReadLine());

            float resultado = primeiroN - segundoN;

            Console.WriteLine($"O resultado da operação é {resultado}");
            Console.WriteLine("Tecle qualquer tecla para fechar...");
            Console.ReadKey();
            Menu();
        }

        static void Multiplicacao()
        {
            Console.Clear();

            Console.WriteLine("Digite o Primeiro Valor:");
            float primeiroN = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Segundo Valor");
            float segundoN = float.Parse(Console.ReadLine());

            float resultado = primeiroN * segundoN;

            Console.WriteLine($"O resultado da operação é {resultado}");
            Console.WriteLine("Tecle qualquer tecla para fechar...");
            Console.ReadKey();
            Menu();
        }

        static void Divisao()
        {
            Console.Clear();

            Console.WriteLine("Digite o Primeiro Valor:");
            float primeiroN = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Segundo Valor");
            float segundoN = float.Parse(Console.ReadLine());

            float resultado = primeiroN / segundoN;

            Console.WriteLine($"O resultado da operação é {resultado}");
            Console.WriteLine("Tecle qualquer tecla para fechar...");
            Console.ReadKey();
            Menu();
        }


    }


}