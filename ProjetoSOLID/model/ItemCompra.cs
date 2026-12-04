using System;

namespace ProjetoSOLID.model
{
    /// <summary>
    /// Item da compra: é a "tabela associativa" da relação n:n entre Compra e Produto.
    /// Guarda o preço do produto no momento da compra (o histórico não muda se o preço mudar depois).
    /// </summary>
    public class ItemCompra
    {
        public Produto Produto { get; }
        public int Quantidade { get; }
        public decimal PrecoUnitario { get; }
        public decimal Subtotal => PrecoUnitario * Quantidade;

        public ItemCompra(Produto produto, int quantidade, decimal precoUnitario)
        {
            if (produto == null)
                throw new ArgumentException("O produto é obrigatório.");
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");
            if (precoUnitario < 0)
                throw new ArgumentException("O preço unitário não pode ser negativo.");

            Produto = produto;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
        }

        public ItemCompra(Produto produto, int quantidade) : this(produto, quantidade, produto?.Preco ?? 0)
        {
        }
    }
}
