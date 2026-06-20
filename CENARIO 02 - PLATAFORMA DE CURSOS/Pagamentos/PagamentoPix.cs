using PlataformaCursos.Exceptions;
using PlataformaCursos.Interfaces;

namespace PlataformaCursos.Pagamentos;

public class PagamentoPix : IMetodoPagamento
{
    public PagamentoPix(string chavePix)
    {
        ChavePix = chavePix;
    }

    public string ChavePix { get; }

    public void ProcessarTransacao(decimal valor)
    {
        if (string.IsNullOrWhiteSpace(ChavePix) || !ChavePix.Contains('@'))
        {
            throw new ChavePixInvalidaException("A chave Pix informada e invalida.");
        }
    }
}

