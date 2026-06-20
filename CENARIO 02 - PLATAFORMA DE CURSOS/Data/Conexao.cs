using Microsoft.Data.SqlClient;

namespace PlataformaCursos.Data;

public class Conexao
{
    private const string Servidor = @"(localdb)\MSSQLLocalDB";
    private const string Banco = "PlataformaCursosDb";

    public SqlConnection ObterConexaoMaster()
    {
        return new SqlConnection($"Server={Servidor};Database=master;Trusted_Connection=True;Encrypt=False;");
    }

    public SqlConnection ObterConexao()
    {
        return new SqlConnection($"Server={Servidor};Database={Banco};Trusted_Connection=True;Encrypt=False;");
    }
}
