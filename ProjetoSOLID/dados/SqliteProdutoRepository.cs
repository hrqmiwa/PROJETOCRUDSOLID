using ProjetoSOLID.model;
using System;
using System.Collections.Generic;
using System.Data;

namespace ProjetoSOLID.dados
{
    public class SqliteProdutoRepository : IRepository<Produto>
    {
        private readonly IConexaoFactory _factory;

        public SqliteProdutoRepository(IConexaoFactory factory)
        {
            _factory = factory;
        }

        public int ProximoId()
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            {
                object r = DbHelper.Escalar(con, null, "SELECT COALESCE(MAX(Id), 0) + 1 FROM Produto");
                return Convert.ToInt32(r);
            }
        }

        public void Adicionar(Produto produto)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            {
                DbHelper.Executar(con, null,
                    "INSERT INTO Produto (Id, Nome, Preco, Descricao) VALUES (@id, @nome, @preco, @descricao)",
                    ("@id", produto.Id),
                    ("@nome", produto.Nome),
                    ("@preco", DbHelper.Texto(produto.Preco)),
                    ("@descricao", produto.Descricao));
            }
        }

        public Produto BuscarPorId(int id)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            using (IDbCommand cmd = DbHelper.Criar(con, null,
                "SELECT Id, Nome, Preco, Descricao FROM Produto WHERE Id = @id", ("@id", id)))
            using (IDataReader r = cmd.ExecuteReader())
            {
                return r.Read() ? Mapear(r) : null;
            }
        }

        public IEnumerable<Produto> ListarTodos()
        {
            var lista = new List<Produto>();

            using (IDbConnection con = _factory.CriarConexaoAberta())
            using (IDbCommand cmd = DbHelper.Criar(con, null,
                "SELECT Id, Nome, Preco, Descricao FROM Produto ORDER BY Id"))
            using (IDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                    lista.Add(Mapear(r));
            }

            return lista;
        }

        public bool Atualizar(Produto produto)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            {
                int linhas = DbHelper.Executar(con, null,
                    "UPDATE Produto SET Nome = @nome, Preco = @preco, Descricao = @descricao WHERE Id = @id",
                    ("@id", produto.Id),
                    ("@nome", produto.Nome),
                    ("@preco", DbHelper.Texto(produto.Preco)),
                    ("@descricao", produto.Descricao));

                return linhas > 0;
            }
        }

        public bool Remover(int id)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            {
                object usos = DbHelper.Escalar(con, null,
                    "SELECT COUNT(*) FROM CompraProduto WHERE ProdutoId = @id", ("@id", id));

                if (Convert.ToInt32(usos) > 0)
                    throw new InvalidOperationException(
                        "Não é possível excluir: o produto está vinculado a uma ou mais compras.");

                return DbHelper.Executar(con, null, "DELETE FROM Produto WHERE Id = @id", ("@id", id)) > 0;
            }
        }

        private static Produto Mapear(IDataRecord r) =>
            new Produto(r.GetInt32(0), r.GetString(1), DbHelper.LerDecimal(r, 2), r.GetString(3));
    }
}
