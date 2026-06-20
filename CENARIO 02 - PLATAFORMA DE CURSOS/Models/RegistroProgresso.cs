using PlataformaCursos.Exceptions;

namespace PlataformaCursos.Models;

public class RegistroProgresso
{
    private readonly List<Aula> aulasConcluidas = new();

    public RegistroProgresso(Matricula matricula)
    {
        Matricula = matricula;
    }

    public Matricula Matricula { get; }
    public IReadOnlyList<Aula> AulasConcluidas => aulasConcluidas;

    public void MarcarAulaConcluida(Aula aula)
    {
        if (!Matricula.PodeAcessarAulas())
        {
            throw new AcessoNegadoException("A matricula nao esta ativa para consumir aulas.");
        }

        if (!Matricula.Curso.Aulas.Contains(aula))
        {
            throw new AulaNaoEncontradaException($"A aula {aula.Titulo} nao pertence ao curso {Matricula.Curso.Titulo}.");
        }

        if (!aulasConcluidas.Contains(aula))
        {
            aulasConcluidas.Add(aula);
        }
    }
}

