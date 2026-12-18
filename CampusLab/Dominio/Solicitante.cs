namespace CampusLab
{
    public class Solicitante : Usuario
    {
        public int LimiteSimultaneos { get; private set; }
        public int EmprestimosSimultaneos { get; set; }
        public bool PossuiAtraso { get; set; }

        public Solicitante(string matricula, string nomeCompleto, string email, int limiteSimultaneos = 2, bool ativo = true)
            : base(matricula, nomeCompleto, email, FuncaoUsuario.Solicitante, ativo)
        {
            LimiteSimultaneos = limiteSimultaneos;
            EmprestimosSimultaneos = 0;
            PossuiAtraso = false;
        }

        public bool PodeSolicitar(out string motivoBloqueio)
        {
            if (!Ativo)
            {
                motivoBloqueio = "Cadastro inativo.";
                return false;
            }

            if (PossuiAtraso)
            {
                motivoBloqueio = "Existem empréstimos em atraso.";
                return false;
            }

            if (EmprestimosSimultaneos >= LimiteSimultaneos)
            {
                motivoBloqueio = $"Limite de {LimiteSimultaneos} empréstimos simultâneos atingido.";
                return false;
            }

            motivoBloqueio = string.Empty;
            return true;
        }

        public override string DescreverPapel()
        {
            return $"{base.DescreverPapel()} | Simultâneos: {EmprestimosSimultaneos}/{LimiteSimultaneos} | Atraso: {(PossuiAtraso ? "Sim" : "Não")}";
        }
    }
}
