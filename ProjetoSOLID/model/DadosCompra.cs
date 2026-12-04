using System.Collections.Generic;

namespace ProjetoSOLID.model
{
    /// <summary>
    /// Dados brutos digitados na tela de compra. A View não conhece repositórios:
    /// ela só devolve os IDs informados e o Controller resolve os produtos.
    /// </summary>
    public class DadosCompra
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public List<ItemSolicitado> Itens { get; } = new List<ItemSolicitado>();

        public class ItemSolicitado
        {
            public int ProdutoId { get; set; }
            public int Quantidade { get; set; }
        }
    }
}
