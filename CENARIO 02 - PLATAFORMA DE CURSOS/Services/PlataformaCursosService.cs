using PlataformaCursos.Exceptions;
using PlataformaCursos.Models;

namespace PlataformaCursos.Services;

public class PlataformaCursosService
{
    private readonly List<Matricula> matriculas = new();

    public IReadOnlyList<Matricula> Matriculas => matriculas;

    public Matricula SolicitarMatricula(Aluno aluno, Curso curso)
    {
        if (!curso.Ativo)
        {
            throw new CursoInativoException($"O curso {curso.Titulo} nao esta recebendo novos alunos.");
        }

        bool jaPossuiMatriculaAtiva = matriculas.Any(matricula =>
            matricula.Aluno == aluno &&
            matricula.Curso == curso &&
            matricula.Status != StatusMatricula.Cancelada);

        if (jaPossuiMatriculaAtiva)
        {
            throw new MatriculaDuplicadaException($"{aluno.Nome} ja possui matricula ativa ou pendente no curso {curso.Titulo}.");
        }

        Matricula novaMatricula = aluno.SolicitarMatricula(curso);
        matriculas.Add(novaMatricula);
        return novaMatricula;
    }
}

