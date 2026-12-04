using ProjetoSOLID.dados;
using ProjetoSOLID.model;
using ProjetoSOLID.view;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoSOLID.controller
{
    public class CompraController
    {
        private readonly ICompraView _compraView;
        private readonly IProdutoView _produtoView;
        private readonly IRepository<Compra> _compras;
        private readonly IRepository<Produto> _produtos;
        private readonly ICadastroView<DadosCompra> _cadastroView;
        private readonly IEntradaView _entrada;

        public CompraController(ICompraView compraView, IProdutoView produtoView,
                                IRepository<Compra> compras, IRepository<Produto> produtos,
                                ICadastroView<DadosCompra> cadastroView, IEntradaView entrada)
        {
            _compraView = compraView;
            _produtoView = produtoView;
            _compras = compras;
            _produtos = produtos;
            _cadastroView = cadastroView;
            _entrada = entrada;
        }

        public void Cadastrar()
        {
            if (!MostrarProdutosDisponiveis())
                return;

            try
            {
                DadosCompra dados = _cadastroView.ObterDados(_compras.ProximoId());
                List<ItemCompra> itens = ConverterItens(dados);

                var compra = new Compra(dados.Id, dados.Cliente, DateTime.Now);
                foreach (ItemCompra item in itens)
                    compra.AdicionarItem(item);

                if (compra.Itens.Count == 0)
                    throw new ArgumentException("A compra deve ter pelo menos um item.");

                _compras.Adicionar(compra);
                _cadastroView.ExibirMensagem("Compra cadastrada com sucesso!");
            }
            catch (ArgumentException ex)
            {
                _cadastroView.ExibirMensagem(ex.Message);
            }
        }

        public void Listar()
        {
            var compras = _compras.ListarTodos().ToList();

            if (compras.Count == 0)
            {
                _cadastroView.ExibirMensagem("Nenhuma compra cadastrada.");
                return;
            }

            foreach (Compra compra in compras)
            {
                _compraView.MostrarCompra(compra);
                Console.WriteLine();
            }
        }

        public void Buscar()
        {
            int? id = _entrada.LerInteiro("Informe o ID da compra: ");

            if (id == null)
            {
                _cadastroView.ExibirMensagem("ID inválido.");
                return;
            }

            Compra compra = _compras.BuscarPorId(id.Value);

            if (compra == null)
                _cadastroView.ExibirMensagem($"Nenhuma compra com id {id} encontrada!");
            else
                _compraView.MostrarCompra(compra);
        }

        public void Atualizar()
        {
            int? id = _entrada.LerInteiro("Informe o ID da compra: ");

            if (id == null)
            {
                _cadastroView.ExibirMensagem("ID inválido.");
                return;
            }

            Compra compra = _compras.BuscarPorId(id.Value);

            if (compra == null)
            {
                _cadastroView.ExibirMensagem($"Nenhuma compra com id {id} encontrada!");
                return;
            }

            _cadastroView.ExibirMensagem("Compra atual:");
            _compraView.MostrarCompra(compra);
            Console.WriteLine();
            _cadastroView.ExibirMensagem("Informe os novos dados (os itens anteriores serão substituídos):");

            if (!MostrarProdutosDisponiveis())
                return;

            try
            {
                DadosCompra dados = _cadastroView.ObterDados(compra.Id);
                compra.Atualizar(dados.Cliente, ConverterItens(dados));
                _compras.Atualizar(compra);
                _cadastroView.ExibirMensagem("Operação de alteração concluída.");
            }
            catch (ArgumentException ex)
            {
                _cadastroView.ExibirMensagem(ex.Message);
            }
        }

        public void Remover()
        {
            int? id = _entrada.LerInteiro("Informe o ID da compra: ");

            if (id == null)
            {
                _cadastroView.ExibirMensagem("ID inválido.");
                return;
            }

            _cadastroView.ExibirMensagem(_compras.Remover(id.Value)
                ? "Operação de exclusão concluída."
                : $"Nenhuma compra com id {id} encontrada!");
        }

        private bool MostrarProdutosDisponiveis()
        {
            var produtos = _produtos.ListarTodos().ToList();

            if (produtos.Count == 0)
            {
                _cadastroView.ExibirMensagem("Cadastre ao menos um produto antes de registrar uma compra.");
                return false;
            }

            _cadastroView.ExibirMensagem("Produtos disponíveis:");
            foreach (Produto produto in produtos)
                _produtoView.MostrarProduto(produto);

            Console.WriteLine();
            return true;
        }

        // Resolve os IDs digitados em Produtos reais (a View não acessa repositório).
        private List<ItemCompra> ConverterItens(DadosCompra dados)
        {
            var itens = new List<ItemCompra>();

            foreach (DadosCompra.ItemSolicitado pedido in dados.Itens)
            {
                Produto produto = _produtos.BuscarPorId(pedido.ProdutoId);

                if (produto == null)
                    throw new ArgumentException($"Nenhum produto com id {pedido.ProdutoId} encontrado!");

                itens.Add(new ItemCompra(produto, pedido.Quantidade));
            }

            return itens;
        }
    }
}
