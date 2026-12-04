using System;

namespace ProjetoSOLID.controller
{
    public class OpcaoMenu
    {
        public string Titulo { get; }
        public Action Acao { get; }

        public OpcaoMenu(string titulo, Action acao)
        {
            Titulo = titulo;
            Acao = acao;
        }
    }
}
