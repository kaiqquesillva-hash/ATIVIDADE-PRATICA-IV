namespace PlataformaCursos.Interfaces;

public interface IMetodoPagamento
{
    void ProcessarTransacao(decimal valor);
}

