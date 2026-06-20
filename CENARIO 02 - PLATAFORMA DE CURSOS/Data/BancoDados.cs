using Microsoft.Data.SqlClient;

namespace PlataformaCursos.Data;

public class BancoDados
{
    private readonly Conexao conexao = new();

    public void CriarBancoETabelas()
    {
        CriarBanco();
        CriarTabelas();
    }

    private void CriarBanco()
    {
        const string sql = @"
IF DB_ID('PlataformaCursosDb') IS NULL
BEGIN
    CREATE DATABASE PlataformaCursosDb;
END";

        using SqlConnection conn = conexao.ObterConexaoMaster();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.ExecuteNonQuery();
    }

    private void CriarTabelas()
    {
        const string sql = @"
IF OBJECT_ID('Alunos', 'U') IS NULL
BEGIN
    CREATE TABLE Alunos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome VARCHAR(100) NOT NULL,
        Email VARCHAR(120) NOT NULL,
        Senha VARCHAR(50) NOT NULL
    );
END;

IF OBJECT_ID('Cursos', 'U') IS NULL
BEGIN
    CREATE TABLE Cursos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Titulo VARCHAR(150) NOT NULL,
        Descricao VARCHAR(300) NOT NULL,
        CargaHoraria INT NOT NULL,
        Tipo VARCHAR(20) NOT NULL,
        Valor DECIMAL(10,2) NULL,
        Ativo BIT NOT NULL
    );
END;

IF OBJECT_ID('Aulas', 'U') IS NULL
BEGIN
    CREATE TABLE Aulas
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CursoId INT NOT NULL,
        Titulo VARCHAR(150) NOT NULL,
        Conteudo VARCHAR(300) NOT NULL,
        DuracaoEmMinutos INT NOT NULL,
        FOREIGN KEY (CursoId) REFERENCES Cursos(Id)
    );
END;

IF OBJECT_ID('Matriculas', 'U') IS NULL
BEGIN
    CREATE TABLE Matriculas
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        AlunoId INT NOT NULL,
        CursoId INT NOT NULL,
        DataMatricula DATETIME2 NOT NULL,
        Status VARCHAR(40) NOT NULL,
        FOREIGN KEY (AlunoId) REFERENCES Alunos(Id),
        FOREIGN KEY (CursoId) REFERENCES Cursos(Id)
    );
END;

IF OBJECT_ID('AulasConcluidas', 'U') IS NULL
BEGIN
    CREATE TABLE AulasConcluidas
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        MatriculaId INT NOT NULL,
        AulaId INT NOT NULL,
        FOREIGN KEY (MatriculaId) REFERENCES Matriculas(Id),
        FOREIGN KEY (AulaId) REFERENCES Aulas(Id)
    );
END;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
