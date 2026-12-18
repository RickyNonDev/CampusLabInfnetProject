using System;

namespace CampusLab
{
    public abstract class Usuario
    {
        public string Matricula { get; private set; }
        public string NomeCompleto { get; private set; }
        public string Email { get; private set; }
        public FuncaoUsuario Funcao { get; protected set; }
        public bool Ativo { get; private set; }

        protected Usuario(string matricula, string nomeCompleto, string email, FuncaoUsuario funcao, bool ativo = true)
        {
            Matricula = matricula;
            NomeCompleto = nomeCompleto;
            Email = email;
            Funcao = funcao;
            Ativo = ativo;
        }

        public bool EstaAtivo() => Ativo;

        public void AlterarSituacaoCadastral(bool ativo)
        {
            Ativo = ativo;
        }

        public virtual string DescreverPapel()
        {
            return $"{NomeCompleto} ({Matricula}) - {Funcao} | Ativo: {(Ativo ? "Sim" : "Não")}";
        }
    }
}