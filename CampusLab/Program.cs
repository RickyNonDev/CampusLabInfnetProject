using System;
using System.Collections.Generic;

namespace CampusLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InventarioLaboratorio inventario = new InventarioLaboratorio();

            Solicitante ana = new Solicitante("2026001", "Ana Silva", "ana.silva@campus.edu.br");
            Solicitante carlos = new Solicitante("2026002", "Carlos Souza", "carlos.souza@campus.edu.br");
            ResponsavelLaboratorio mariana = new ResponsavelLaboratorio("LAB001", "Mariana Costa", "mariana.lab@campus.edu.br");

            inventario.AdicionarUsuario(ana);
            inventario.AdicionarUsuario(carlos);
            inventario.AdicionarUsuario(mariana);

            inventario.AdicionarEquipamento(new Equipamento("PAT-1001", "Notebook Dell Latitude", "i5, 16GB RAM", "Notebook"));
            inventario.AdicionarEquipamento(new Equipamento("PAT-1002", "Projetor Epson X41", "3600 lumens", "Projetor"));
            inventario.AdicionarEquipamento(new Equipamento("PAT-1003", "Câmera Canon EOS Rebel", "DSLR 18-55mm", "Câmera"));

            int proximoId = 1;
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n--- CAMPUSLAB (PAINEL COM COLEÇÕES) ---");
                Console.WriteLine("1 - Consultar equipamentos");
                Console.WriteLine("2 - Solicitar empréstimo");
                Console.WriteLine("3 - Analisar solicitação (autorizar/rejeitar)");
                Console.WriteLine("4 - Confirmar retirada (+7 dias)");
                Console.WriteLine("5 - Registrar devolução");
                Console.WriteLine("6 - Cancelar solicitação (antes da retirada)");
                Console.WriteLine("7 - Manutenção (iniciar / concluir)");
                Console.WriteLine("8 - Ver movimentações gerais / histórico");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                string opcao = (Console.ReadLine() ?? string.Empty).Trim();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            foreach (Equipamento eq in inventario.ListarEquipamentos())
                            {
                                Console.WriteLine($"  [{eq.CodigoPatrimonio}] {eq.Nome} ({eq.Categoria}) -> {eq.Situacao}");
                            }
                            break;

                        case "2":
                            string matSol = LerTexto("Matrícula do solicitante (ex: 2026001): ");
                            string patSol = LerTexto("Patrimônio (ex: PAT-1001): ");

                            Usuario usuarioSol = inventario.BuscarUsuario(matSol);
                            if (usuarioSol is not Solicitante solicitante)
                                throw new InvalidOperationException("A matrícula informada não pertence a um solicitante.");

                            Equipamento eqSol = inventario.BuscarEquipamento(patSol);

                            int pendencias = inventario.ContarPendenciasSimultaneas(solicitante.Matricula);
                            bool atrasado = inventario.PossuiEmprestimoAtrasado(solicitante.Matricula, DateTime.Today);

                            if (!solicitante.Ativo)
                                throw new InvalidOperationException("Cadastro inativo.");
                            if (atrasado)
                                throw new InvalidOperationException("Existem empréstimos em atraso.");
                            if (pendencias >= solicitante.LimiteSimultaneos)
                                throw new InvalidOperationException($"Limite de {solicitante.LimiteSimultaneos} empréstimos/solicitações simultâneos atingido.");

                            Emprestimo novoEmp = new Emprestimo(proximoId++, solicitante, eqSol, DateTime.Today);
                            inventario.RegistrarEmprestimo(novoEmp);
                            Console.WriteLine($"Solicitação #{novoEmp.Id} criada. Equipamento {eqSol.CodigoPatrimonio} -> {eqSol.Situacao}.");
                            break;

                        case "3":
                            string matRespAna = LerTexto("Matrícula do responsável (ex: LAB001): ");
                            int idAna = LerInteiroPositivo("ID da solicitação: ");
                            bool autorizar = LerSimNao("Autorizar? (s/n): ");

                            ResponsavelLaboratorio respAna = ObterResponsavel(inventario, matRespAna);
                            Emprestimo empAna = inventario.BuscarEmprestimo(idAna);
                            respAna.AnalisarSolicitacao(empAna, autorizar);
                            Console.WriteLine($"Solicitação #{empAna.Id} atualizada para {empAna.Situacao}.");
                            break;

                        case "4":
                            string matRespRet = LerTexto("Matrícula do responsável: ");
                            int idRet = LerInteiroPositivo("ID da solicitação aprovada: ");

                            ResponsavelLaboratorio respRet = ObterResponsavel(inventario, matRespRet);
                            Emprestimo empRet = inventario.BuscarEmprestimo(idRet);
                            respRet.ConfirmarRetirada(empRet, DateTime.Today);
                            Console.WriteLine($"Retirada confirmada. Devolução prevista: {empRet.DataPrevistaDevolucao:dd/MM/yyyy}.");
                            break;

                        case "5":
                            string matRespDev = LerTexto("Matrícula do responsável: ");
                            int idDev = LerInteiroPositivo("ID do empréstimo: ");

                            ResponsavelLaboratorio respDev = ObterResponsavel(inventario, matRespDev);
                            Emprestimo empDev = inventario.BuscarEmprestimo(idDev);
                            respDev.RegistrarDevolucao(empDev, DateTime.Today);
                            Console.WriteLine($"Devolução registrada. Empréstimo #{empDev.Id} -> {empDev.Situacao}.");
                            break;

                        case "6":
                            string matCanc = LerTexto("Matrícula do solicitante: ");
                            int idCanc = LerInteiroPositivo("ID da solicitação: ");

                            Emprestimo empCanc = inventario.BuscarEmprestimo(idCanc);
                            if (!empCanc.Solicitante.Matricula.Equals(matCanc, StringComparison.OrdinalIgnoreCase))
                                throw new InvalidOperationException("Você só pode cancelar suas próprias solicitações.");

                            empCanc.Cancelar();
                            Console.WriteLine($"Solicitação #{empCanc.Id} cancelada.");
                            break;

                        case "7":
                            string matRespMan = LerTexto("Matrícula do responsável: ");
                            string patMan = LerTexto("Patrimônio: ");
                            bool iniciar = LerSimNao("Iniciar manutenção? (s = iniciar / n = concluir): ");

                            ResponsavelLaboratorio respMan = ObterResponsavel(inventario, matRespMan);
                            Equipamento eqMan = inventario.BuscarEquipamento(patMan);

                            if (iniciar) respMan.EncaminharParaManutencao(eqMan);
                            else respMan.ConcluirManutencao(eqMan);

                            Console.WriteLine($"Equipamento {eqMan.CodigoPatrimonio} -> {eqMan.Situacao}.");
                            break;

                        case "8":
                            IReadOnlyList<Emprestimo> movs = inventario.ListarTodasMovimentacoes();
                            if (movs.Count == 0)
                            {
                                Console.WriteLine("Nenhuma movimentação registrada.");
                                break;
                            }

                            foreach (Emprestimo emp in movs)
                            {
                                Console.WriteLine($"  #{emp.Id} | {emp.Solicitante.Matricula} | {emp.Equipamento.CodigoPatrimonio} | {emp.Situacao}");
                                foreach (RegistroHistorico ev in emp.Historico)
                                    Console.WriteLine("     " + ev);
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
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine($"Não encontrado: {ex.Message}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Entrada inválida: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Dados inválidos: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Operação bloqueada: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro inesperado: {ex.Message}");
                }
            }
        }

        private static ResponsavelLaboratorio ObterResponsavel(InventarioLaboratorio inventario, string matricula)
        {
            Usuario usuario = inventario.BuscarUsuario(matricula);
            if (usuario is not ResponsavelLaboratorio resp)
                throw new InvalidOperationException("Apenas responsável pelo laboratório pode executar esta ação.");
            return resp;
        }

        private static string LerTexto(string rotulo)
        {
            Console.Write(rotulo);
            string valor = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("O campo não pode ficar vazio.");
            return valor;
        }

        private static int LerInteiroPositivo(string rotulo)
        {
            string valor = LerTexto(rotulo);
            if (!int.TryParse(valor, out int numero) || numero <= 0)
                throw new FormatException("Informe um número inteiro maior que zero.");
            return numero;
        }

        private static bool LerSimNao(string rotulo)
        {
            string valor = LerTexto(rotulo).ToLowerInvariant();
            if (valor == "s" || valor == "sim") return true;
            if (valor == "n" || valor == "nao" || valor == "não") return false;
            throw new FormatException("Responda apenas com 's' ou 'n'.");
        }
    }
}
