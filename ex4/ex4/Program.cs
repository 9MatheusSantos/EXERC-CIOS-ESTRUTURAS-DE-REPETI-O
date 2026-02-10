using System;

class Program
{
    static void Main()
    {
        double soma = 0;
        int contador = 0;

        while (contador < 10)
        {
            Console.Write($"Digite a {contador + 1}ª nota (0 a 10): ");
            double nota = double.Parse(Console.ReadLine());

            if (nota >= 0 && nota <= 10)
            {
                soma += nota;
                contador++;
            }
            else
            {
                Console.WriteLine("Nota inválida! Digite um valor entre 0 e 10.\n");
            }
        }

        double media = soma / 10;
        Console.WriteLine($"\nMédia das notas: {media:F2}");
    }
}
