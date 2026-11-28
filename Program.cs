using System;

namespace CampusLabInicial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string patrimonio = "PAT-1001";
            string nomeEquipamento = "Notebook Dell";
            string situacaoEquipamento = "DISPONIVEL";
            bool cadastroAtivo = true;
            bool possuiAtraso = false;
            int emprestimosSimultaneos = 1;
            int limiteSimultaneos = 2;
            int prazoDiasCorridos = 7;

            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n--- CAMPUSLAB (ESBOÇO INICIAL) ---");
                Console.WriteLine("1 - Consultar equipamento");
                Console.WriteLine("2 - Tentar solicitar empréstimo");
                Console.WriteLine("3 - Confirmar retirada (+7 dias)");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                string opcao = Console.ReadLine() ?? "";

                switch (opcao)
                {
                    case "1":
                        Console.WriteLine($"Item: {nomeEquipamento} ({patrimonio}) | Situação: {situacaoEquipamento}");
                        break;

                    case "2":
                        if (!cadastroAtivo)
                        {
                            Console.WriteLine("Bloqueado: cadastro inativo.");
                        }
                        else if (possuiAtraso)
                        {
                            Console.WriteLine("Bloqueado: existe empréstimo em atraso.");
                        }
                        else if (emprestimosSimultaneos >= limiteSimultaneos)
                        {
                            Console.WriteLine("Bloqueado: limite de 2 empréstimos simultâneos atingido.");
                        }
                        else if (situacaoEquipamento != "DISPONIVEL")
                        {
                            Console.WriteLine($"Bloqueado: equipamento está {situacaoEquipamento}.");
                        }
                        else
                        {
                            situacaoEquipamento = "RESERVADO";
                            emprestimosSimultaneos = emprestimosSimultaneos + 1;
                            Console.WriteLine($"Solicitação registrada! {patrimonio} agora está {situacaoEquipamento}.");
                        }
                        break;

                    case "3":
                        if (situacaoEquipamento == "RESERVADO")
                        {
                            situacaoEquipamento = "EMPRESTADO";
                            DateTime dataRetirada = DateTime.Today;
                            DateTime dataDevolucao = dataRetirada.AddDays(prazoDiasCorridos);
                            Console.WriteLine($"Retirada confirmada em {dataRetirada:dd/MM/yyyy}. Devolver até {dataDevolucao:dd/MM/yyyy}.");
                        }
                        else
                        {
                            Console.WriteLine("Só é possível confirmar retirada de um equipamento RESERVADO.");
                        }
                        break;

                    case "0":
                        executando = false;
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
    }
}
