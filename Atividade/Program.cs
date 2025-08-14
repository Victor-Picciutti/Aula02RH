using System;
using Aula02Rh.Models;
using Aula02Rh.Models.Enuns;


//um outro comentario qualquer

namespace Aula02Rh
{
    public class Program
    {
        static void Main(string[] args)
        {
            /*Funcionario f = new Funcionario();
            f.Id = 10;
            f.Nome = "Robsu";
            f.Cpf = "12345678910";
            f.DataAdmissao = DateTime.Parse("01/01/2000");
            f.Salario = 1000.00M;
            f.TipoFuncionario = TipoFuncionarioEnum.Aprendiz;

            string mensagem = f.ExibirPeriodoExperiencia();
            System.Console.WriteLine(mensagem);*/

            Funcionario func = new Funcionario();

            System.Console.Write("Digiteo seu ID: ");
            func.Id = int.Parse(System.Console.ReadLine());

            System.Console.Write("Digite seu nome: ");
            func.Nome = System.Console.ReadLine();

            System.Console.Write("Digite o CPF: ");
            func.Cpf = System.Console.ReadLine();

            System.Console.Write("Digite a data de admissao: ");
            func.DataAdmissao = DateTime.Parse(System.Console.ReadLine());

            System.Console.Write("Digite o salario: ");
            func.Salario = decimal.Parse(System.Console.ReadLine());

            System.Console.WriteLine("Escolha o tipo de funcionario -- 1-CLT / 2-Aprendiz");
            int opcao = int.Parse(System.Console.ReadLine());

            func.TipoFuncionario = (opcao == 1) ? TipoFuncionarioEnum.CLT  : TipoFuncionarioEnum.Aprendiz;

            func.ReajustarSalario();
            decimal ValorDescontoVt = func.CalcularDecontoVT(6);

            System.Console.WriteLine("=========================");
            System.Console.WriteLine($"O salario reajustado é: {func.Salario}");
            System.Console.WriteLine($"O Desconto de VT é: {ValorDescontoVt}");
            System.Console.WriteLine("========================="); 

            
        }

    }
}