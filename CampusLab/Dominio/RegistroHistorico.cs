using System;
using System.Globalization;

namespace CampusLab
{
    public class RegistroHistorico
    {
        public int Id { get; private set; }
        public DateTime DataEvento { get; private set; }
        public string TipoEvento { get; private set; }
        public string Observacao { get; private set; }

        public RegistroHistorico(int id, DateTime dataEvento, string tipoEvento, string observacao)
        {
            Id = id;
            DataEvento = dataEvento;
            TipoEvento = tipoEvento;
            Observacao = observacao;
        }

        public override string ToString()
        {
            return $"[{DataEvento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}] {TipoEvento} - {Observacao}";
        }
    }
}
