using System;
using System.Data;
using System.Globalization;

namespace ProjetoSOLID.dados
{
    /// <summary>Funções utilitárias de ADO.NET independentes de provedor.</summary>
    internal static class DbHelper
    {
        public static IDbCommand Criar(IDbConnection conexao, IDbTransaction transacao, string sql,
                                       params (string nome, object valor)[] parametros)
        {
            IDbCommand cmd = conexao.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = transacao;

            foreach (var (nome, valor) in parametros)
            {
                IDbDataParameter p = cmd.CreateParameter();
                p.ParameterName = nome;
                p.Value = valor ?? DBNull.Value;
                cmd.Parameters.Add(p);
            }

            return cmd;
        }

        public static int Executar(IDbConnection conexao, IDbTransaction transacao, string sql,
                                   params (string nome, object valor)[] parametros)
        {
            using (IDbCommand cmd = Criar(conexao, transacao, sql, parametros))
                return cmd.ExecuteNonQuery();
        }

        public static object Escalar(IDbConnection conexao, IDbTransaction transacao, string sql,
                                     params (string nome, object valor)[] parametros)
        {
            using (IDbCommand cmd = Criar(conexao, transacao, sql, parametros))
                return cmd.ExecuteScalar();
        }

        // Dinheiro é gravado como TEXT (cultura invariante) para não perder precisão com ponto flutuante.
        public static string Texto(decimal valor) => valor.ToString(CultureInfo.InvariantCulture);

        public static decimal LerDecimal(IDataRecord r, int coluna) =>
            Convert.ToDecimal(r.GetValue(coluna), CultureInfo.InvariantCulture);

        public static string DataParaTexto(DateTime data) =>
            data.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        public static DateTime TextoParaData(string texto) =>
            DateTime.ParseExact(texto, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
