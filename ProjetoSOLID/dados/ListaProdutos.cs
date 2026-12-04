using ProjetoSOLID.model;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoSOLID.dados
{
    /// <summary>Repositório em memória (útil para testes e demonstração).</summary>
    public class ListaProdutos : IRepository<Produto>
    {
        private readonly List<Produto> _produtos = new List<Produto>();

        public int ProximoId() => _produtos.Count == 0 ? 1 : _produtos.Max(p => p.Id) + 1;

        public void Adicionar(Produto produto) => _produtos.Add(produto);

        public Produto BuscarPorId(int id) => _produtos.FirstOrDefault(p => p.Id == id);

        public IEnumerable<Produto> ListarTodos() => _produtos.ToList();

        public bool Atualizar(Produto produto)
        {
            int indice = _produtos.FindIndex(p => p.Id == produto.Id);
            if (indice < 0) return false;

            _produtos[indice] = produto;
            return true;
        }

        public bool Remover(int id) => _produtos.RemoveAll(p => p.Id == id) > 0;
    }
}
