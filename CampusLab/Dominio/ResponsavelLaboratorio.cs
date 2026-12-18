using System;

namespace CampusLab
{
    public class ResponsavelLaboratorio : Usuario
    {
        public ResponsavelLaboratorio(string matricula, string nomeCompleto, string email, bool ativo = true)
            : base(matricula, nomeCompleto, email, FuncaoUsuario.Responsavel, ativo)
        {
        }

        public Equipamento CadastrarEquipamento(string patrimonio, string nome, string descricao, string categoria)
        {
            if (!Ativo)
                throw new InvalidOperationException("Responsável inativo não pode cadastrar equipamentos.");

            return new Equipamento(patrimonio, nome, descricao, categoria);
        }

        public void EncaminharParaManutencao(Equipamento equipamento)
        {
            equipamento.EncaminharManutencao();
        }

        public void ConcluirManutencao(Equipamento equipamento)
        {
            equipamento.ConcluirManutencao();
        }

        public void AnalisarSolicitacao(Emprestimo emprestimo, bool autorizar)
        {
            if (autorizar)
                emprestimo.Autorizar(Matricula);
            else
                emprestimo.Rejeitar(Matricula);
        }

        public void ConfirmarRetirada(Emprestimo emprestimo, DateTime dataRetirada)
        {
            emprestimo.ConfirmarRetirada(dataRetirada, 7, Matricula);
        }

        public void RegistrarDevolucao(Emprestimo emprestimo, DateTime dataEfetiva)
        {
            emprestimo.Finalizar(dataEfetiva, Matricula);
        }

        public override string DescreverPapel()
        {
            return $"{base.DescreverPapel()} | Administra laboratório";
        }
    }
}