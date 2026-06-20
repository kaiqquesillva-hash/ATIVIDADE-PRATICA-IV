namespace PlataformaCursos.Models;

public class Aula
{
    public Aula(string titulo, string conteudo, int duracaoEmMinutos)
    {
        Titulo = titulo;
        Conteudo = conteudo;
        DuracaoEmMinutos = duracaoEmMinutos;
    }

    public string Titulo { get; }
    public string Conteudo { get; }
    public int DuracaoEmMinutos { get; }

    public override string ToString()
    {
        return $"{Titulo} ({DuracaoEmMinutos} min)";
    }
}

