using System.Data;

namespace ProjetoSOLID.dados
{
    /// <summary>
    /// Abstrai a criação da conexão. Os repositórios dependem só desta interface (DIP):
    /// trocar SQLite por SQL Server exige apenas outra implementação.
    /// </summary>
    public interface IConexaoFactory
    {
        IDbConnection CriarConexaoAberta();
    }
}
