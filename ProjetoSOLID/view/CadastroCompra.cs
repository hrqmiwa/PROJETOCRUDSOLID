using ProjetoSOLID.model;
using System;

namespace ProjetoSOLID.view
{
    public class CadastroCompra : ICadastroView<DadosCompra>
    {
        public DadosCompra ObterDados(int id)
        {
            var dados = new DadosCompra { Id = id };

            Console.Write("Cliente: ");
            dados.Cliente = Console.ReadLine();

            Console.WriteLine("Informe os produtos (ID 0 para finalizar):");

            while (true)
            {
                int produtoId = LerInteiro("  ID do produto: ");
                if (produtoId == 0)
                    break;

                int quantidade = LerInteiro("  Quantidade: ");

                dados.Itens.Add(new DadosCompra.ItemSolicitado
                {
                    ProdutoId = produtoId,
                    Quantidade = quantidade
                });
            }

            return dados;
        }

        public void ExibirMensagem(string mensagem) => Console.WriteLine(mensagem);

        private static int LerInteiro(string rotulo)
        {
            while (true)
            {
                Console.Write(rotulo);

                if (int.TryParse(Console.ReadLine(), out int valor))
                    return valor;

                Console.WriteLine("Valor inválido. Digite um número inteiro.");
            }
        }
    }
}
