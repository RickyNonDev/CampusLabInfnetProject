namespace CampusLab
{
    public enum FuncaoUsuario
    {
        Solicitante,
        Responsavel
    }

    public enum SituacaoEquipamento
    {
        Disponivel,
        Reservado,
        Emprestado,
        EmManutencao
    }

    public enum SituacaoEmprestimo
    {
        AguardandoAnalise,
        AprovadaAguardandoRetirada,
        Rejeitada,
        Cancelada,
        Ativo,
        Atrasado,
        Finalizado
    }
}