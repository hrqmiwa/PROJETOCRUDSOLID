using ProjetoSOLID.model;
using System;
using System.Globalization;

namespace ProjetoSOLID.view
{
    public class CadastroProduto : ICadastroView<Produto>
    {
        public Produto ObterDados(int id)
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            decimal preco = LerPreco();

            Console.Write("Descrição: ");
            string descricao = Console.ReadLine();

            return new Produto(id, nome, preco, descricao);
        }

        public void ExibirMensagem(string mensagem) => Console.WriteLine(mensagem);

        private static decimal LerPreco()
        {
            while (true)
            {
                Console.Write("Preço: ");
                string texto = Console.ReadLine();

                if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal preco) ||
                    decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out preco))
                    return preco;

                Console.WriteLine("Preço inválido. Tente novamente.");
            }
        }
    }
}
