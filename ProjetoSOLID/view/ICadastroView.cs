namespace ProjetoSOLID.view
{
    public interface ICadastroView<T>
    {
        T ObterDados(int id);
        void ExibirMensagem(string mensagem);
    }
}
