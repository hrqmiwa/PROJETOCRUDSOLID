using ProjetoSOLID.model;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoSOLID.dados
{
    /// <summary>Repositório em memória de compras (útil para testes e demonstração).</summary>
    public class ListaCompras : IRepository<Compra>
    {
        private readonly List<Compra> _compras = new List<Compra>();

        public int ProximoId() => _compras.Count == 0 ? 1 : _compras.Max(c => c.Id) + 1;

        public void Adicionar(Compra compra) => _compras.Add(compra);

        public Compra BuscarPorId(int id) => _compras.FirstOrDefault(c => c.Id == id);

        public IEnumerable<Compra> ListarTodos() => _compras.ToList();

        public bool Atualizar(Compra compra)
        {
            int indice = _compras.FindIndex(c => c.Id == compra.Id);
            if (indice < 0) return false;

            _compras[indice] = compra;
            return true;
        }

        public bool Remover(int id) => _compras.RemoveAll(c => c.Id == id) > 0;
    }
}
