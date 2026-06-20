namespace PlataformaCursos.Models;

public class ComboItem
{
    public ComboItem(int id, string texto)
    {
        Id = id;
        Texto = texto;
    }

    public int Id { get; }
    public string Texto { get; }

    public override string ToString()
    {
        return Texto;
    }
}
