using System.Collections.Generic;

namespace ProjetoSOLID.view
{
    public interface IMenuView
    {
        /// <summary>Exibe o menu e devolve a opção escolhida (0 = sair/voltar, -1 = entrada inválida).</summary>
        int ExibirMenu(string titulo, IReadOnlyList<string> opcoes, string rotuloZero);
    }
}
