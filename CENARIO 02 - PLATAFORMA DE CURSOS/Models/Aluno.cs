namespace PlataformaCursos.Models;

public class Aluno
{
    private readonly List<Matricula> matriculas = new();

    public Aluno(string nome, string email, string senha)
    {
        Nome = nome;
        Email = email;
        Senha = senha;
    }

    public string Nome { get; }
    public string Email { get; }
    public string Senha { get; }
    public IReadOnlyList<Matricula> Matriculas => matriculas;

    public Matricula SolicitarMatricula(Curso curso)
    {
        var matricula = new Matricula(this, curso);
        matriculas.Add(matricula);
        return matricula;
    }
}

