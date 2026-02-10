using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o salário atual: ");
        double salarioAntigo = double.Parse(Console.ReadLine());

        Console.Write("Digite o código do cargo: ");
        int codigo = int.Parse(Console.ReadLine());

        string cargo;
        double reajuste;

        if (codigo == 101)
        {
            cargo = "Administrador";
            reajuste = 0.80;
        }
        else if (codigo == 102)
        {
            cargo = "Engenheiro";
            reajuste = 0.65;
        }
        else if (codigo == 103)
        {
            cargo = "Médico";
            reajuste = 0.60;
        }
        else
        {
            cargo = "Outro cargo";
            reajuste = 0.55;
        }

        double diferenca = salarioAntigo * reajuste;
        double novoSalario = salarioAntigo + diferenca;

        Console.WriteLine("Cargo: " + cargo);
        Console.WriteLine("Salário antigo: R$ " + salarioAntigo);
        Console.WriteLine("Novo salário: R$ " + novoSalario);
        Console.WriteLine("Diferença: R$ " + diferenca);
    }
}
