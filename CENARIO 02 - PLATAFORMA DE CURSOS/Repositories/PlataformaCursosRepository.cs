using Microsoft.Data.SqlClient;
using System.Data;
using PlataformaCursos.Data;
using PlataformaCursos.Models;

namespace PlataformaCursos.Repositories;

public class PlataformaCursosRepository
{
    private readonly Conexao conexao = new();

    public int SalvarAluno(Aluno aluno)
    {
        const string sql = @"
INSERT INTO Alunos (Nome, Email, Senha)
OUTPUT INSERTED.Id
VALUES (@Nome, @Email, @Senha);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
        cmd.Parameters.AddWithValue("@Email", aluno.Email);
        cmd.Parameters.AddWithValue("@Senha", aluno.Senha);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int SalvarCurso(Curso curso)
    {
        const string sql = @"
INSERT INTO Cursos (Titulo, Descricao, CargaHoraria, Tipo, Valor, Ativo)
OUTPUT INSERTED.Id
VALUES (@Titulo, @Descricao, @CargaHoraria, @Tipo, @Valor, @Ativo);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Titulo", curso.Titulo);
        cmd.Parameters.AddWithValue("@Descricao", curso.Descricao);
        cmd.Parameters.AddWithValue("@CargaHoraria", curso.CargaHoraria);
        cmd.Parameters.AddWithValue("@Tipo", curso is CursoPago ? "Pago" : "Gratuito");
        cmd.Parameters.AddWithValue("@Valor", curso is CursoPago pago ? pago.Valor : DBNull.Value);
        cmd.Parameters.AddWithValue("@Ativo", curso.Ativo);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int SalvarAula(int cursoId, Aula aula)
    {
        const string sql = @"
INSERT INTO Aulas (CursoId, Titulo, Conteudo, DuracaoEmMinutos)
OUTPUT INSERTED.Id
VALUES (@CursoId, @Titulo, @Conteudo, @DuracaoEmMinutos);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@CursoId", cursoId);
        cmd.Parameters.AddWithValue("@Titulo", aula.Titulo);
        cmd.Parameters.AddWithValue("@Conteudo", aula.Conteudo);
        cmd.Parameters.AddWithValue("@DuracaoEmMinutos", aula.DuracaoEmMinutos);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int SalvarMatricula(int alunoId, int cursoId, string status)
    {
        const string sql = @"
INSERT INTO Matriculas (AlunoId, CursoId, DataMatricula, Status)
OUTPUT INSERTED.Id
VALUES (@AlunoId, @CursoId, @DataMatricula, @Status);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@AlunoId", alunoId);
        cmd.Parameters.AddWithValue("@CursoId", cursoId);
        cmd.Parameters.AddWithValue("@DataMatricula", DateTime.Now);
        cmd.Parameters.AddWithValue("@Status", status);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void SalvarAulaConcluida(int matriculaId, int aulaId)
    {
        const string sql = @"
INSERT INTO AulasConcluidas (MatriculaId, AulaId)
VALUES (@MatriculaId, @AulaId);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@MatriculaId", matriculaId);
        cmd.Parameters.AddWithValue("@AulaId", aulaId);
        cmd.ExecuteNonQuery();
    }

    public bool ExisteMatricula(int alunoId, int cursoId)
    {
        const string sql = @"
SELECT COUNT(*)
FROM Matriculas
WHERE AlunoId = @AlunoId
  AND CursoId = @CursoId
  AND Status <> 'Cancelada';";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@AlunoId", alunoId);
        cmd.Parameters.AddWithValue("@CursoId", cursoId);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool AulaPertenceAoCursoDaMatricula(int matriculaId, int aulaId)
    {
        const string sql = @"
SELECT COUNT(*)
FROM Matriculas m
INNER JOIN Aulas a ON a.CursoId = m.CursoId
WHERE m.Id = @MatriculaId
  AND a.Id = @AulaId;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@MatriculaId", matriculaId);
        cmd.Parameters.AddWithValue("@AulaId", aulaId);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool AulaJaConcluida(int matriculaId, int aulaId)
    {
        const string sql = @"
SELECT COUNT(*)
FROM AulasConcluidas
WHERE MatriculaId = @MatriculaId
  AND AulaId = @AulaId;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@MatriculaId", matriculaId);
        cmd.Parameters.AddWithValue("@AulaId", aulaId);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public (string Tipo, decimal Valor) ObterTipoEValorCurso(int cursoId)
    {
        const string sql = "SELECT Tipo, ISNULL(Valor, 0) AS Valor FROM Cursos WHERE Id = @Id;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Id", cursoId);

        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("Curso nao encontrado.");
        }

        return (reader.GetString(0), reader.GetDecimal(1));
    }

    public string ObterStatusMatricula(int matriculaId)
    {
        const string sql = "SELECT Status FROM Matriculas WHERE Id = @Id;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Id", matriculaId);

        object? status = cmd.ExecuteScalar();
        return status?.ToString() ?? string.Empty;
    }

    public int ContarMatriculas()
    {
        const string sql = "SELECT COUNT(*) FROM Matriculas;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public bool ExisteAlunoComNome(string nome)
    {
        const string sql = "SELECT COUNT(*) FROM Alunos WHERE Nome = @Nome;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Nome", nome);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public List<string> ListarAlunos()
    {
        const string sql = "SELECT Id, Nome, Email FROM Alunos ORDER BY Id;";
        return Listar(sql, reader => $"{reader.GetInt32(0)} - {reader.GetString(1)} ({reader.GetString(2)})");
    }

    public List<string> ListarCursos()
    {
        const string sql = @"
SELECT Id, Titulo, Tipo, ISNULL(Valor, 0) AS Valor
FROM Cursos
ORDER BY Id;";

        return Listar(sql, reader =>
        {
            decimal valor = reader.GetDecimal(3);
            string detalheValor = reader.GetString(2) == "Pago" ? $" - R$ {valor:F2}" : string.Empty;
            return $"{reader.GetInt32(0)} - {reader.GetString(1)} [{reader.GetString(2)}]{detalheValor}";
        });
    }

    public List<string> ListarAulas()
    {
        const string sql = @"
SELECT a.Id, a.Titulo, c.Titulo, a.DuracaoEmMinutos
FROM Aulas a
INNER JOIN Cursos c ON c.Id = a.CursoId
ORDER BY c.Titulo, a.Id;";

        return Listar(sql, reader => $"{reader.GetInt32(0)} - {reader.GetString(1)} | Curso: {reader.GetString(2)} | {reader.GetInt32(3)} min");
    }

    public List<string> ListarMatriculas()
    {
        const string sql = @"
SELECT
    m.Id,
    al.Nome,
    c.Titulo,
    m.Status,
    COUNT(ac.Id) AS AulasConcluidas,
    COUNT(a.Id) AS TotalAulas
FROM Matriculas m
INNER JOIN Alunos al ON al.Id = m.AlunoId
INNER JOIN Cursos c ON c.Id = m.CursoId
LEFT JOIN Aulas a ON a.CursoId = c.Id
LEFT JOIN AulasConcluidas ac ON ac.MatriculaId = m.Id AND ac.AulaId = a.Id
GROUP BY m.Id, al.Nome, c.Titulo, m.Status
ORDER BY m.Id;";

        return Listar(sql, reader =>
        {
            int concluidas = reader.GetInt32(4);
            int total = reader.GetInt32(5);
            decimal progresso = total == 0 ? 0 : (decimal)concluidas / total * 100;
            return $"{reader.GetInt32(0)} - {reader.GetString(1)} | {reader.GetString(2)} | {reader.GetString(3)} | Progresso: {progresso:F2}%";
        });
    }

    public DataTable ObterAlunosTabela()
    {
        return ConsultarTabela("SELECT Id, Nome, Email FROM Alunos ORDER BY Id;");
    }

    public DataTable ObterCursosTabela()
    {
        return ConsultarTabela(@"
SELECT Id, Titulo, Descricao, CargaHoraria, Tipo, Valor, Ativo
FROM Cursos
ORDER BY Id;");
    }

    public DataTable ObterAulasTabela()
    {
        return ConsultarTabela(@"
SELECT a.Id, c.Titulo AS Curso, a.Titulo, a.Conteudo, a.DuracaoEmMinutos
FROM Aulas a
INNER JOIN Cursos c ON c.Id = a.CursoId
ORDER BY a.Id;");
    }

    public DataTable ObterMatriculasTabela()
    {
        return ConsultarTabela(@"
SELECT
    m.Id,
    al.Nome AS Aluno,
    c.Titulo AS Curso,
    m.DataMatricula,
    m.Status,
    COUNT(ac.Id) AS AulasConcluidas,
    COUNT(a.Id) AS TotalAulas,
    CASE
        WHEN COUNT(a.Id) = 0 THEN 0
        ELSE CAST(COUNT(ac.Id) AS DECIMAL(10,2)) / COUNT(a.Id) * 100
    END AS Progresso
FROM Matriculas m
INNER JOIN Alunos al ON al.Id = m.AlunoId
INNER JOIN Cursos c ON c.Id = m.CursoId
LEFT JOIN Aulas a ON a.CursoId = c.Id
LEFT JOIN AulasConcluidas ac ON ac.MatriculaId = m.Id AND ac.AulaId = a.Id
GROUP BY m.Id, al.Nome, c.Titulo, m.DataMatricula, m.Status
ORDER BY m.Id;");
    }

    public List<ComboItem> ObterAlunosCombo()
    {
        return ObterCombo("SELECT Id, Nome FROM Alunos ORDER BY Nome;");
    }

    public List<ComboItem> ObterCursosCombo()
    {
        return ObterCombo("SELECT Id, Titulo FROM Cursos ORDER BY Titulo;");
    }

    public List<ComboItem> ObterAulasCombo()
    {
        return ObterCombo(@"
SELECT a.Id, a.Titulo + ' - ' + c.Titulo
FROM Aulas a
INNER JOIN Cursos c ON c.Id = a.CursoId
ORDER BY c.Titulo, a.Titulo;");
    }

    public List<ComboItem> ObterMatriculasCombo()
    {
        return ObterCombo(@"
SELECT m.Id, al.Nome + ' - ' + c.Titulo
FROM Matriculas m
INNER JOIN Alunos al ON al.Id = m.AlunoId
INNER JOIN Cursos c ON c.Id = m.CursoId
ORDER BY m.Id;");
    }

    private List<string> Listar(string sql, Func<SqlDataReader, string> mapear)
    {
        List<string> itens = new();

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            itens.Add(mapear(reader));
        }

        return itens;
    }

    private DataTable ConsultarTabela(string sql)
    {
        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        using SqlDataAdapter adapter = new(cmd);

        DataTable tabela = new();
        adapter.Fill(tabela);
        return tabela;
    }

    private List<ComboItem> ObterCombo(string sql)
    {
        List<ComboItem> itens = new();

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            itens.Add(new ComboItem(reader.GetInt32(0), reader.GetString(1)));
        }

        return itens;
    }
}
