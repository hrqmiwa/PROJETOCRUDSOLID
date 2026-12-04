using ProjetoSOLID.view;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoSOLID.controller
{
    /// <summary>
    /// Navegação dos menus. Cada opção é um item de lista (OpcaoMenu): para adicionar
    /// uma funcionalidade basta incluir uma opção, sem alterar a lógica de repetição/despacho (OCP).
    /// </summary>
    public class MenuController
    {
        private readonly IMenuView _menuView;
        private readonly IEntradaView _entrada;
        private readonly ProdutoController _produtos;
        private readonly CompraController _compras;

        public MenuController(IMenuView menuView, IEntradaView entrada,
                              ProdutoController produtos, CompraController compras)
        {
            _menuView = menuView;
            _entrada = entrada;
            _produtos = produtos;
            _compras = compras;
        }

        public void Executar()
        {
            var principal = new List<OpcaoMenu>
            {
                new OpcaoMenu("Gerenciar produtos", MenuProdutos),
                new OpcaoMenu("Gerenciar compras", MenuCompras)
            };

            Navegar("=== SISTEMA DE VENDAS ===", principal, "Sair", pausar: false);
            Console.WriteLine("Encerrando o sistema...");
        }

        private void MenuProdutos()
        {
            Navegar("=== GERENCIAMENTO DE PRODUTOS ===", new List<OpcaoMenu>
            {
                new OpcaoMenu("Cadastrar produto", _produtos.Cadastrar),
                new OpcaoMenu("Listar produtos", _produtos.Listar),
                new OpcaoMenu("Buscar produto", _produtos.Buscar),
                new OpcaoMenu("Atualizar produto", _produtos.Atualizar),
                new OpcaoMenu("Excluir produto", _produtos.Remover)
            }, "Voltar", pausar: true);
        }

        private void MenuCompras()
        {
            Navegar("=== GERENCIAMENTO DE COMPRAS ===", new List<OpcaoMenu>
            {
                new OpcaoMenu("Registrar compra", _compras.Cadastrar),
                new OpcaoMenu("Listar compras", _compras.Listar),
                new OpcaoMenu("Buscar compra", _compras.Buscar),
                new OpcaoMenu("Atualizar compra", _compras.Atualizar),
                new OpcaoMenu("Excluir compra", _compras.Remover)
            }, "Voltar", pausar: true);
        }

        private void Navegar(string titulo, IReadOnlyList<OpcaoMenu> opcoes, string rotuloZero, bool pausar)
        {
            int escolha;

            do
            {
                _entrada.Limpar();
                escolha = _menuView.ExibirMenu(titulo, opcoes.Select(o => o.Titulo).ToList(), rotuloZero);

                if (escolha == 0)
                    break;

                _entrada.Limpar();

                if (escolha >= 1 && escolha <= opcoes.Count)
                    opcoes[escolha - 1].Acao();
                else
                    Console.WriteLine("Opção inválida!");

                if (pausar || escolha < 1 || escolha > opcoes.Count)
                    _entrada.Pausar();

            } while (true);
        }
    }
}
