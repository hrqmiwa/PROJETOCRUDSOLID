using ProjetoSOLID.controller;
using ProjetoSOLID.dados;
using ProjetoSOLID.model;
using ProjetoSOLID.view;
using System;
using System.Linq;
using System.Text;

namespace ProjetoSOLID
{
    internal class Program
    {
        // Composition root: único lugar que conhece as implementações concretas.
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            IRepository<Produto> produtos;
            IRepository<Compra> compras;

            if (args.Contains("--memoria"))
            {
                produtos = new ListaProdutos();
                compras = new ListaCompras();
            }
            else
            {
                string arquivo = Environment.GetEnvironmentVariable("PROJETOSOLID_DB") ?? "loja.db";
                IConexaoFactory factory = new SqliteConexaoFactory($"Data Source={arquivo}");

                new BancoInicializador(factory).Inicializar();

                produtos = new SqliteProdutoRepository(factory);
                compras = new SqliteCompraRepository(factory);
            }

            IEntradaView entrada = new EntradaConsoleView();
            IProdutoView produtoView = new ProdutoView();

            var produtoController = new ProdutoController(produtoView, produtos, new CadastroProduto(), entrada);
            var compraController = new CompraController(new CompraView(), produtoView, compras, produtos,
                                                        new CadastroCompra(), entrada);

            new MenuController(new MenuConsoleView(), entrada, produtoController, compraController).Executar();
        }
    }
}
