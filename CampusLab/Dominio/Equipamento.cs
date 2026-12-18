using System;

namespace CampusLab
{
    public class Equipamento
    {
        public string CodigoPatrimonio { get; private set; }
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public string Categoria { get; private set; }
        public SituacaoEquipamento Situacao { get; private set; }

        public Equipamento(string codigoPatrimonio, string nome, string descricao, string categoria)
        {
            if (string.IsNullOrWhiteSpace(codigoPatrimonio))
                throw new ArgumentException("O código de patrimônio é obrigatório.", nameof(codigoPatrimonio));
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do equipamento é obrigatório.", nameof(nome));

            CodigoPatrimonio = codigoPatrimonio.Trim();
            Nome = nome.Trim();
            Descricao = (descricao ?? string.Empty).Trim();
            Categoria = string.IsNullOrWhiteSpace(categoria) ? "Geral" : categoria.Trim();
            Situacao = SituacaoEquipamento.Disponivel;
        }

        public bool EstaDisponivel() => Situacao == SituacaoEquipamento.Disponivel;

        public void Reservar()
        {
            if (!EstaDisponivel())
                throw new InvalidOperationException($"Equipamento {CodigoPatrimonio} não está disponível para reserva (atual: {Situacao}).");
            Situacao = SituacaoEquipamento.Reservado;
        }

        public void MarcarEmprestado()
        {
            if (Situacao != SituacaoEquipamento.Reservado && Situacao != SituacaoEquipamento.Disponivel)
                throw new InvalidOperationException($"Equipamento {CodigoPatrimonio} não pode ser marcado como emprestado (atual: {Situacao}).");
            Situacao = SituacaoEquipamento.Emprestado;
        }

        public void LiberarParaDisponivel()
        {
            if (Situacao == SituacaoEquipamento.EmManutencao)
                throw new InvalidOperationException($"Conclua a manutenção antes de liberar {CodigoPatrimonio}.");
            Situacao = SituacaoEquipamento.Disponivel;
        }

        public void EncaminharManutencao()
        {
            if (!EstaDisponivel())
                throw new InvalidOperationException($"Apenas equipamentos Disponivel podem ir para manutenção (atual: {Situacao}).");
            Situacao = SituacaoEquipamento.EmManutencao;
        }

        public void ConcluirManutencao()
        {
            if (Situacao != SituacaoEquipamento.EmManutencao)
                throw new InvalidOperationException($"Equipamento {CodigoPatrimonio} não está em manutenção.");
            Situacao = SituacaoEquipamento.Disponivel;
        }
    }
}