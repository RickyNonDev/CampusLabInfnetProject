using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CampusLab
{
    public class Emprestimo
    {
        private readonly List<RegistroHistorico> _historico = new List<RegistroHistorico>();
        private int _proximoEventoId = 1;

        public int Id { get; private set; }
        public Solicitante Solicitante { get; private set; }
        public Equipamento Equipamento { get; private set; }
        public string? MatriculaResponsavel { get; private set; }
        public DateTime DataSolicitacao { get; private set; }
        public DateTime? DataRetirada { get; private set; }
        public DateTime? DataPrevistaDevolucao { get; private set; }
        public DateTime? DataEfetivaDevolucao { get; private set; }
        public SituacaoEmprestimo Situacao { get; private set; }

        public IReadOnlyCollection<RegistroHistorico> Historico =>
            new ReadOnlyCollection<RegistroHistorico>(_historico);

        public Emprestimo(int id, Solicitante solicitante, Equipamento equipamento, DateTime dataSolicitacao)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "O ID do empréstimo deve ser maior que zero.");

            Solicitante = solicitante ?? throw new ArgumentNullException(nameof(solicitante));
            Equipamento = equipamento ?? throw new ArgumentNullException(nameof(equipamento));

            if (!Solicitante.PodeSolicitar(out string motivo))
                throw new InvalidOperationException($"Solicitação bloqueada: {motivo}");

            Equipamento.Reservar();
            Solicitante.EmprestimosSimultaneos++;

            Id = id;
            DataSolicitacao = dataSolicitacao.Date;
            Situacao = SituacaoEmprestimo.AguardandoAnalise;

            AdicionarEvento(
                "SOLICITACAO_CRIADA",
                $"Aberta por {Solicitante.Matricula} para {Equipamento.CodigoPatrimonio}.",
                DataSolicitacao);
        }

        private void AdicionarEvento(string tipo, string observacao, DateTime data)
        {
            _historico.Add(new RegistroHistorico(_proximoEventoId++, data, tipo, observacao));
        }

        private void DecrementarPendenciaSolicitante()
        {
            if (Solicitante.EmprestimosSimultaneos > 0)
                Solicitante.EmprestimosSimultaneos--;
        }

        private static string ValidarMatriculaResponsavel(string matriculaResponsavel)
        {
            if (string.IsNullOrWhiteSpace(matriculaResponsavel))
                throw new ArgumentException("Matrícula do responsável é obrigatória.", nameof(matriculaResponsavel));
            return matriculaResponsavel.Trim();
        }

        public bool EstaEmAndamento() =>
            Situacao == SituacaoEmprestimo.Ativo || Situacao == SituacaoEmprestimo.Atrasado;

        public void Cancelar()
        {
            if (Situacao != SituacaoEmprestimo.AguardandoAnalise)
                throw new InvalidOperationException($"Cancelamento permitido apenas antes da retirada (atual: {Situacao}).");

            Situacao = SituacaoEmprestimo.Cancelada;
            Equipamento.LiberarParaDisponivel();
            DecrementarPendenciaSolicitante();

            AdicionarEvento("SOLICITACAO_CANCELADA", "Cancelada pelo solicitante antes da retirada.", DateTime.Today);
        }

        public void Autorizar(string matriculaResponsavel)
        {
            string mat = ValidarMatriculaResponsavel(matriculaResponsavel);
            if (Situacao != SituacaoEmprestimo.AguardandoAnalise)
                throw new InvalidOperationException($"Apenas solicitações AguardandoAnalise podem ser autorizadas (atual: {Situacao}).");

            MatriculaResponsavel = mat;
            Situacao = SituacaoEmprestimo.AprovadaAguardandoRetirada;
            AdicionarEvento("SOLICITACAO_APROVADA", $"Autorizada por {mat}.", DateTime.Today);
        }

        public void Rejeitar(string matriculaResponsavel)
        {
            string mat = ValidarMatriculaResponsavel(matriculaResponsavel);
            if (Situacao != SituacaoEmprestimo.AguardandoAnalise)
                throw new InvalidOperationException($"Apenas solicitações AguardandoAnalise podem ser rejeitadas (atual: {Situacao}).");

            MatriculaResponsavel = mat;
            Situacao = SituacaoEmprestimo.Rejeitada;
            Equipamento.LiberarParaDisponivel();
            DecrementarPendenciaSolicitante();

            AdicionarEvento("SOLICITACAO_REJEITADA", $"Rejeitada por {mat}.", DateTime.Today);
        }

        public void ConfirmarRetirada(DateTime dataRetirada, int prazoDiasCorridos, string matriculaResponsavel)
        {
            if (prazoDiasCorridos <= 0)
                throw new ArgumentOutOfRangeException(nameof(prazoDiasCorridos), "O prazo deve ser maior que zero.");

            string mat = ValidarMatriculaResponsavel(matriculaResponsavel);
            if (Situacao != SituacaoEmprestimo.AprovadaAguardandoRetirada)
                throw new InvalidOperationException($"Retirada só pode ser confirmada para solicitação aprovada (atual: {Situacao}).");

            MatriculaResponsavel = mat;
            DataRetirada = dataRetirada.Date;
            DataPrevistaDevolucao = DataRetirada.Value.AddDays(prazoDiasCorridos);
            Situacao = SituacaoEmprestimo.Ativo;
            Equipamento.MarcarEmprestado();

            AdicionarEvento(
                "RETIRADA_CONFIRMADA",
                $"Retirado em {DataRetirada.Value:yyyy-MM-dd}; devolução prevista em {DataPrevistaDevolucao.Value:yyyy-MM-dd}.",
                DataRetirada.Value);
        }

        public bool VerificarAtraso(DateTime dataReferencia)
        {
            if (Situacao == SituacaoEmprestimo.Ativo &&
                DataPrevistaDevolucao.HasValue &&
                dataReferencia.Date > DataPrevistaDevolucao.Value)
            {
                Situacao = SituacaoEmprestimo.Atrasado;
                AdicionarEvento(
                    "EMPRESTIMO_ATRASADO",
                    $"Prazo {DataPrevistaDevolucao.Value:yyyy-MM-dd} ultrapassado.",
                    dataReferencia.Date);
            }

            return Situacao == SituacaoEmprestimo.Atrasado;
        }

        public void Finalizar(DateTime dataEfetiva, string matriculaResponsavel)
        {
            string mat = ValidarMatriculaResponsavel(matriculaResponsavel);
            if (!EstaEmAndamento())
                throw new InvalidOperationException($"Devolução não permitida para situação {Situacao}.");

            MatriculaResponsavel = mat;
            DataEfetivaDevolucao = dataEfetiva.Date;
            Situacao = SituacaoEmprestimo.Finalizado;
            Equipamento.LiberarParaDisponivel();
            DecrementarPendenciaSolicitante();

            AdicionarEvento(
                "DEVOLUCAO_REGISTRADA",
                $"Devolvido em {DataEfetivaDevolucao.Value:yyyy-MM-dd} (histórico preservado).",
                DataEfetivaDevolucao.Value);
        }
    }
}