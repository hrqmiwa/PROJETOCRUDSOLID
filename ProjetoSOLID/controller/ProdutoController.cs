using ProjetoSOLID.dados;
using ProjetoSOLID.model;
using ProjetoSOLID.view;
using System;
using System.Linq;

namespace ProjetoSOLID.controller
{
    public class ProdutoController
    {
        private readonly IProdutoView _produtoView;
        private readonly IRepository<Produto> _repository;
        private readonly ICadastroView<Produto> _cadastroView;
        private readonly IEntradaView _entrada;

        public ProdutoController(IProdutoView produtoView, IRepository<Produto> repository,
                                 ICadastroView<Produto> cadastroView, IEntradaView entrada)
        {
            _produtoView = produtoView;
            _repository = repository;
            _cadastroView = cadastroView;
            _entrada = entrada;
        }

        public void Cadastrar()
        {
            try
            {
                Produto produto = _cadastroView.ObterDados(_repository.ProximoId());
                _repository.Adicionar(produto);
                _cadastroView.ExibirMensagem("Produto cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                _cadastroView.ExibirMensagem(ex.Message);
            }
        }

        public void Listar()
        {
            var produtos = _repository.ListarTodos().ToList();

            if (produtos.Count == 0)
            {
                _cadastroView.ExibirMensagem("Nenhum produto cadastrado.");
                return;
            }

            foreach (Produto produto in produtos)
            {
                _produtoView.MostrarProduto(produto);
                Console.WriteLine();
            }
        }

        public void Buscar()
        {
            int? id = _entrada.LerInteiro("Informe o ID: ");

            if (id == null)
            {
                _cadastroView.ExibirMensagem("ID inválido.");
                return;
            }

            Produto produto = _repository.BuscarPorId(id.Value);

            if (produto == null)
                _cadastroView.ExibirMensagem($"Nenhum produto com id {id} encontrado!");
            else
                _produtoView.MostrarProduto(produto);
        }

        public void Atualizar()
        {
            int? id = _entrada.LerInteiro("Informe o ID: ");

            if (id == null)
            {
                _cadastroView.ExibirMensagem("ID inválido.");
                return;
            }

            if (_repository.BuscarPorId(id.Value) == null)
            {
                _cadastroView.ExibirMensagem($"Nenhum produto com id {id} encontrado!");
                return;
            }

            try
            {
                Produto atualizado = _cadastroView.ObterDados(id.Value);
                _repository.Atualizar(atualizado);
                _cadastroView.ExibirMensagem("Operação de alteração concluída.");
            }
            catch (ArgumentException ex)
            {
                _cadastroView.ExibirMensagem(ex.Message);
            }
        }

        public void Remover()
        {
            int? id = _entrada.LerInteiro("Informe o ID: ");

            if (id == null)
            {
                _cadastroView.ExibirMensagem("ID inválido.");
                return;
            }

            try
            {
                bool removido = _repository.Remover(id.Value);

                _cadastroView.ExibirMensagem(removido
                    ? "Operação de exclusão concluída."
                    : $"Nenhum produto com id {id} encontrado!");
            }
            catch (InvalidOperationException ex)
            {
                _cadastroView.ExibirMensagem(ex.Message);
            }
        }
    }
}
