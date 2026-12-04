using System;
using System.Collections.Generic;

namespace ProjetoSOLID.view
{
    public class MenuConsoleView : IMenuView
    {
        public int ExibirMenu(string titulo, IReadOnlyList<string> opcoes, string rotuloZero)
        {
            Console.WriteLine(titulo);

            for (int i = 0; i < opcoes.Count; i++)
                Console.WriteLine($"{i + 1} - {opcoes[i]}");

            Console.WriteLine($"0 - {rotuloZero}");
            Console.Write("Escolha uma opção: ");

            return int.TryParse(Console.ReadLine(), out int opcao) ? opcao : -1;
        }
    }
}
