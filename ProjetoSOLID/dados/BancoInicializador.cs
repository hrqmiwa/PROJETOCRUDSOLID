using System.Data;

namespace ProjetoSOLID.dados
{
    /// <summary>Cria as tabelas caso ainda não existam.</summary>
    public class BancoInicializador
    {
        private readonly IConexaoFactory _factory;

        public BancoInicializador(IConexaoFactory factory)
        {
            _factory = factory;
        }

        public void Inicializar()
        {
            const string script = @"
                CREATE TABLE IF NOT EXISTS Produto (
                    Id        INTEGER PRIMARY KEY,
                    Nome      TEXT NOT NULL,
                    Preco     TEXT NOT NULL,
                    Descricao TEXT NOT NULL DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS Compra (
                    Id         INTEGER PRIMARY KEY,
                    Cliente    TEXT NOT NULL,
                    DataCompra TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS CompraProduto (
                    CompraId      INTEGER NOT NULL,
                    ProdutoId     INTEGER NOT NULL,
                    Quantidade    INTEGER NOT NULL CHECK (Quantidade > 0),
                    PrecoUnitario TEXT NOT NULL,
                    PRIMARY KEY (CompraId, ProdutoId),
                    FOREIGN KEY (CompraId)  REFERENCES Compra(Id)  ON DELETE CASCADE,
                    FOREIGN KEY (ProdutoId) REFERENCES Produto(Id) ON DELETE RESTRICT
                );";

            using (IDbConnection conexao = _factory.CriarConexaoAberta())
            using (IDbCommand cmd = conexao.CreateCommand())
            {
                cmd.CommandText = script;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
