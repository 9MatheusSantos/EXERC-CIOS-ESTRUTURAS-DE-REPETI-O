using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o primeiro número: ");
        int n1 = int.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        int n2 = int.Parse(Console.ReadLine());

        int inicio = Math.Min(n1, n2);
        int fim = Math.Max(n1, n2);
        int contador = 0;

        for (int i = inicio; i <= fim; i++)
        {
            if (i % 2 != 0)
            {
                contador++;
            }
        }

        Console.WriteLine("Quantidade de números ímpares: " + contador);
    }
}

