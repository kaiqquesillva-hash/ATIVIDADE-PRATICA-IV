using PlataformaCursos.Interfaces;

namespace PlataformaCursos.Models;

public class CursoPago : Curso
{
    public CursoPago(string titulo, string descricao, int cargaHoraria, decimal valor)
        : base(titulo, descricao, cargaHoraria)
    {
        Valor = valor;
    }

    public decimal Valor { get; }

    public void LiberarMediantePagamento(IMetodoPagamento metodoPagamento)
    {
        metodoPagamento.ProcessarTransacao(Valor);
    }
}

