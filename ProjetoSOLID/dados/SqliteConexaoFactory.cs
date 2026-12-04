using Microsoft.Data.Sqlite;
using System.Data;

namespace ProjetoSOLID.dados
{
    public class SqliteConexaoFactory : IConexaoFactory
    {
        private readonly string _connectionString;

        public SqliteConexaoFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CriarConexaoAberta()
        {
            var conexao = new SqliteConnection(_connectionString);
            conexao.Open();

            using (IDbCommand cmd = conexao.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }

            return conexao;
        }
    }
}
