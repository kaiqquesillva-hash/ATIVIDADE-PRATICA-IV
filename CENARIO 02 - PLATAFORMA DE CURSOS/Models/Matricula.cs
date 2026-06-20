using PlataformaCursos.Exceptions;
using PlataformaCursos.Interfaces;

namespace PlataformaCursos.Models;

public class Matricula
{
    public Matricula(Aluno aluno, Curso curso)
    {
        Aluno = aluno;
        Curso = curso;
        DataMatricula = DateTime.Now;
        Status = curso is CursoPago ? StatusMatricula.AguardandoPagamento : StatusMatricula.Ativa;
        RegistroProgresso = new RegistroProgresso(this);
    }

    public Aluno Aluno { get; }
    public Curso Curso { get; }
    public DateTime DataMatricula { get; }
    public StatusMatricula Status { get; private set; }
    public RegistroProgresso RegistroProgresso { get; }

    public void EfetivarMatricula()
    {
        if (!Curso.Ativo)
        {
            throw new CursoInativoException($"O curso {Curso.Titulo} nao esta recebendo novos alunos.");
        }

        Status = StatusMatricula.Ativa;
    }

    public void EfetivarMatricula(IMetodoPagamento metodoPagamento)
    {
        if (Curso is not CursoPago cursoPago)
        {
            EfetivarMatricula();
            return;
        }

        if (!Curso.Ativo)
        {
            throw new CursoInativoException($"O curso {Curso.Titulo} nao esta recebendo novos alunos.");
        }

        try
        {
            cursoPago.LiberarMediantePagamento(metodoPagamento);
            Status = StatusMatricula.Ativa;
        }
        catch
        {
            Status = StatusMatricula.AguardandoPagamento;
            throw;
        }
    }

    public decimal CalcularPercentualProgresso()
    {
        if (Curso.Aulas.Count == 0)
        {
            return 0;
        }

        return (decimal)RegistroProgresso.AulasConcluidas.Count / Curso.Aulas.Count * 100;
    }

    public bool PodeAcessarAulas()
    {
        return Status == StatusMatricula.Ativa;
    }

    public void Cancelar()
    {
        Status = StatusMatricula.Cancelada;
    }
}

