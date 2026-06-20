namespace PlataformaCursos.Models;

public abstract class Curso
{
    private readonly List<Aula> aulas = new();

    protected Curso(string titulo, string descricao, int cargaHoraria)
    {
        Titulo = titulo;
        Descricao = descricao;
        CargaHoraria = cargaHoraria;
        Ativo = true;
    }

    public string Titulo { get; }
    public string Descricao { get; }
    public int CargaHoraria { get; }
    public bool Ativo { get; private set; }
    public IReadOnlyList<Aula> Aulas => aulas;

    public void AdicionarAula(Aula aula)
    {
        aulas.Add(aula);
    }

    public void Inativar()
    {
        Ativo = false;
    }
}

