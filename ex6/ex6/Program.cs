using System;

class Program
{
    static void Main()
    {
        string resposta;

        do
        {
            Console.Write("Digite o número de horas trabalhadas: ");
            int N = int.Parse(Console.ReadLine());

            double salario;
            double E;

            if (N > 50)
            {
                E = (N - 50) * 20.0;
                salario = (50 * 10.0) + E;
            }
            else
            {
                E = 0;
                salario = N * 10.0;
            }

            Console.WriteLine("Salário total: R$ " + salario);
            Console.WriteLine("Salário excedente: R$ " + E);

            Console.Write("Deseja encerrar o programa? (S/N): ");
            resposta = Console.ReadLine().ToUpper();

            Console.WriteLine();

        } while (resposta != "S");
    }
}
