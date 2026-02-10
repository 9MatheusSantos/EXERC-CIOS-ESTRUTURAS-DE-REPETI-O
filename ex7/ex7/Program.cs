using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o dia do aniversário do usuário 1: ");
        int d1 = int.Parse(Console.ReadLine());
        Console.Write("Digite o mês do aniversário do usuário 1: ");
        int m1 = int.Parse(Console.ReadLine());

        Console.Write("Digite o dia do aniversário do usuário 2: ");
        int d2 = int.Parse(Console.ReadLine());
        Console.Write("Digite o mês do aniversário do usuário 2: ");
        int m2 = int.Parse(Console.ReadLine());

        if (m1 < m2 || (m1 == m2 && d1 < d2))
        {
            Console.WriteLine("O usuário 1 faz aniversário primeiro.");
        }
        else if (m2 < m1 || (m1 == m2 && d2 < d1))
        {
            Console.WriteLine("O usuário 2 faz aniversário primeiro.");
        }
        else
        {
            Console.WriteLine("Os dois fazem aniversário no mesmo dia.");
        }
    }
}
