using System;
using System.Collections.Generic;
using System.Linq;

namespace CampusLab
{
    public class InventarioLaboratorio
    {
        private readonly Dictionary<string, Usuario> _usuariosPorMatricula =
            new Dictionary<string, Usuario>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, Equipamento> _equipamentosPorPatrimonio =
            new Dictionary<string, Equipamento>(StringComparer.OrdinalIgnoreCase);

        private readonly List<Equipamento> _equipamentos = new List<Equipamento>();
        private readonly List<Emprestimo> _emprestimos = new List<Emprestimo>();

        public static readonly string[] CategoriasPadrao =
        {
            "Notebook",
            "Projetor",
            "Câmera",
            "Áudio",
            "Outros"
        };

        public void AdicionarUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));
            if (_usuariosPorMatricula.ContainsKey(usuario.Matricula))
                throw new InvalidOperationException($"Já existe usuário com matrícula {usuario.Matricula}.");

            _usuariosPorMatricula.Add(usuario.Matricula, usuario);
        }

        public Usuario BuscarUsuario(string matricula)
        {
            if (!_usuariosPorMatricula.TryGetValue(matricula.Trim(), out Usuario? usuario))
                throw new KeyNotFoundException($"Usuário {matricula} não encontrado.");

            return usuario;
        }

        public void AdicionarEquipamento(Equipamento equipamento)
        {
            if (equipamento == null)
                throw new ArgumentNullException(nameof(equipamento));
            if (_equipamentosPorPatrimonio.ContainsKey(equipamento.CodigoPatrimonio))
                throw new InvalidOperationException($"Patrimônio {equipamento.CodigoPatrimonio} já cadastrado.");

            _equipamentosPorPatrimonio.Add(equipamento.CodigoPatrimonio, equipamento);
            _equipamentos.Add(equipamento);
        }

        public Equipamento BuscarEquipamento(string patrimonio)
        {
            if (!_equipamentosPorPatrimonio.TryGetValue(patrimonio.Trim(), out Equipamento? eq))
                throw new KeyNotFoundException($"Equipamento {patrimonio} não encontrado.");

            return eq;
        }

        public IReadOnlyList<Equipamento> ListarEquipamentos() => _equipamentos.AsReadOnly();

        public void RegistrarEmprestimo(Emprestimo emprestimo)
        {
            if (emprestimo == null)
                throw new ArgumentNullException(nameof(emprestimo));
            if (_emprestimos.Any(e => e.Id == emprestimo.Id))
                throw new InvalidOperationException($"Já existe empréstimo com ID {emprestimo.Id}.");

            _emprestimos.Add(emprestimo);
        }

        public Emprestimo BuscarEmprestimo(int id)
        {
            Emprestimo? emp = _emprestimos.FirstOrDefault(e => e.Id == id);
            if (emp == null)
                throw new KeyNotFoundException($"Empréstimo #{id} não encontrado.");

            return emp;
        }

        public List<Emprestimo> ListarEmprestimosDoSolicitante(string matricula)
        {
            return _emprestimos
                .Where(e => e.Solicitante.Matricula.Equals(matricula.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IReadOnlyList<Emprestimo> ListarTodasMovimentacoes() => _emprestimos.AsReadOnly();

        public int ContarPendenciasSimultaneas(string matricula)
        {
            return _emprestimos.Count(e =>
                e.Solicitante.Matricula.Equals(matricula.Trim(), StringComparison.OrdinalIgnoreCase) &&
                (e.Situacao == SituacaoEmprestimo.AguardandoAnalise ||
                 e.Situacao == SituacaoEmprestimo.AprovadaAguardandoRetirada ||
                 e.Situacao == SituacaoEmprestimo.Ativo ||
                 e.Situacao == SituacaoEmprestimo.Atrasado));
        }

        public bool PossuiEmprestimoAtrasado(string matricula, DateTime dataReferencia)
        {
            foreach (Emprestimo emp in _emprestimos)
            {
                if (!emp.Solicitante.Matricula.Equals(matricula.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;

                emp.VerificarAtraso(dataReferencia);
                if (emp.Situacao == SituacaoEmprestimo.Atrasado)
                    return true;
            }

            return false;
        }
    }
}