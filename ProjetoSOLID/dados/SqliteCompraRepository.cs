using ProjetoSOLID.model;
using System;
using System.Collections.Generic;
using System.Data;

namespace ProjetoSOLID.dados
{
    /// <summary>
    /// Persiste Compra e seus itens (tabela associativa CompraProduto) na mesma transação.
    /// </summary>
    public class SqliteCompraRepository : IRepository<Compra>
    {
        private const string SelectBase = @"
            SELECT c.Id, c.Cliente, c.DataCompra,
                   i.ProdutoId, i.Quantidade, i.PrecoUnitario,
                   p.Nome, p.Descricao, p.Preco
            FROM Compra c
            LEFT JOIN CompraProduto i ON i.CompraId = c.Id
            LEFT JOIN Produto p       ON p.Id = i.ProdutoId";

        private readonly IConexaoFactory _factory;

        public SqliteCompraRepository(IConexaoFactory factory)
        {
            _factory = factory;
        }

        public int ProximoId()
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            {
                object r = DbHelper.Escalar(con, null, "SELECT COALESCE(MAX(Id), 0) + 1 FROM Compra");
                return Convert.ToInt32(r);
            }
        }

        public void Adicionar(Compra compra)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            using (IDbTransaction tx = con.BeginTransaction())
            {
                DbHelper.Executar(con, tx,
                    "INSERT INTO Compra (Id, Cliente, DataCompra) VALUES (@id, @cliente, @data)",
                    ("@id", compra.Id),
                    ("@cliente", compra.Cliente),
                    ("@data", DbHelper.DataParaTexto(compra.Data)));

                InserirItens(con, tx, compra);
                tx.Commit();
            }
        }

        public Compra BuscarPorId(int id)
        {
            List<Compra> resultado = Consultar(" WHERE c.Id = @id ORDER BY c.Id, i.ProdutoId", ("@id", id));
            return resultado.Count > 0 ? resultado[0] : null;
        }

        public IEnumerable<Compra> ListarTodos() => Consultar(" ORDER BY c.Id, i.ProdutoId");

        public bool Atualizar(Compra compra)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            using (IDbTransaction tx = con.BeginTransaction())
            {
                int linhas = DbHelper.Executar(con, tx,
                    "UPDATE Compra SET Cliente = @cliente, DataCompra = @data WHERE Id = @id",
                    ("@id", compra.Id),
                    ("@cliente", compra.Cliente),
                    ("@data", DbHelper.DataParaTexto(compra.Data)));

                if (linhas == 0)
                    return false;

                DbHelper.Executar(con, tx, "DELETE FROM CompraProduto WHERE CompraId = @id", ("@id", compra.Id));
                InserirItens(con, tx, compra);
                tx.Commit();
                return true;
            }
        }

        public bool Remover(int id)
        {
            using (IDbConnection con = _factory.CriarConexaoAberta())
            using (IDbTransaction tx = con.BeginTransaction())
            {
                DbHelper.Executar(con, tx, "DELETE FROM CompraProduto WHERE CompraId = @id", ("@id", id));
                int linhas = DbHelper.Executar(con, tx, "DELETE FROM Compra WHERE Id = @id", ("@id", id));
                tx.Commit();
                return linhas > 0;
            }
        }

        private static void InserirItens(IDbConnection con, IDbTransaction tx, Compra compra)
        {
            foreach (ItemCompra item in compra.Itens)
            {
                DbHelper.Executar(con, tx,
                    @"INSERT INTO CompraProduto (CompraId, ProdutoId, Quantidade, PrecoUnitario)
                      VALUES (@compra, @produto, @qtd, @preco)",
                    ("@compra", compra.Id),
                    ("@produto", item.Produto.Id),
                    ("@qtd", item.Quantidade),
                    ("@preco", DbHelper.Texto(item.PrecoUnitario)));
            }
        }

        private List<Compra> Consultar(string complemento, params (string nome, object valor)[] parametros)
        {
            var compras = new List<Compra>();

            using (IDbConnection con = _factory.CriarConexaoAberta())
            using (IDbCommand cmd = DbHelper.Criar(con, null, SelectBase + complemento, parametros))
            using (IDataReader r = cmd.ExecuteReader())
            {
                Compra atual = null;

                while (r.Read())
                {
                    int compraId = r.GetInt32(0);

                    if (atual == null || atual.Id != compraId)
                    {
                        atual = new Compra(compraId, r.GetString(1), DbHelper.TextoParaData(r.GetString(2)));
                        compras.Add(atual);
                    }

                    if (!r.IsDBNull(3))
                    {
                        var produto = new Produto(r.GetInt32(3), r.GetString(6), DbHelper.LerDecimal(r, 8),
                                                  r.IsDBNull(7) ? "" : r.GetString(7));
                        atual.AdicionarItem(new ItemCompra(produto, r.GetInt32(4), DbHelper.LerDecimal(r, 5)));
                    }
                }
            }

            return compras;
        }
    }
}
