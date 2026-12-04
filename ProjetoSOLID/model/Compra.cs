using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoSOLID.model
{
    public class Compra
    {
        private readonly List<ItemCompra> _itens = new List<ItemCompra>();

        public int Id { get; }
        public string Cliente { get; private set; }
        public DateTime Data { get; }
        public IReadOnlyList<ItemCompra> Itens => _itens;
        public decimal Total => _itens.Sum(i => i.Subtotal);

        public Compra(int id, string cliente, DateTime data)
        {
            if (id <= 0)
                throw new ArgumentException("O ID deve ser positivo.");

            Id = id;
            Data = data;
            DefinirCliente(cliente);
        }

        /// <summary>Adiciona o item; se o produto já existe na compra, soma as quantidades.</summary>
        public void AdicionarItem(ItemCompra item)
        {
            if (item == null)
                throw new ArgumentException("O item é obrigatório.");

            int indice = _itens.FindIndex(i => i.Produto.Id == item.Produto.Id);

            if (indice < 0)
            {
                _itens.Add(item);
            }
            else
            {
                ItemCompra atual = _itens[indice];
                _itens[indice] = new ItemCompra(atual.Produto, atual.Quantidade + item.Quantidade, atual.PrecoUnitario);
            }
        }

        public void Atualizar(string cliente, IEnumerable<ItemCompra> itens)
        {
            var novosItens = itens?.ToList() ?? new List<ItemCompra>();

            if (novosItens.Count == 0)
                throw new ArgumentException("A compra deve ter pelo menos um item.");

            DefinirCliente(cliente);
            _itens.Clear();

            foreach (ItemCompra item in novosItens)
                AdicionarItem(item);
        }

        private void DefinirCliente(string cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente))
                throw new ArgumentException("O nome do cliente não pode ser vazio.");

            Cliente = cliente.Trim();
        }
    }
}
