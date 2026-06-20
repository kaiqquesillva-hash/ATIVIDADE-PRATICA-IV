using PlataformaCursos.Exceptions;
using PlataformaCursos.Interfaces;

namespace PlataformaCursos.Pagamentos;

public class PagamentoCartao : IMetodoPagamento
{
    public PagamentoCartao(string numeroCartao, decimal limiteDisponivel)
    {
        NumeroCartao = numeroCartao;
        LimiteDisponivel = limiteDisponivel;
    }

    public string NumeroCartao { get; }
    public decimal LimiteDisponivel { get; }

    public void ProcessarTransacao(decimal valor)
    {
        if (string.IsNullOrWhiteSpace(NumeroCartao) || NumeroCartao.Length < 12)
        {
            throw new PagamentoRecusadoException("Cartao invalido.");
        }

        if (LimiteDisponivel < valor)
        {
            throw new PagamentoRecusadoException("Pagamento recusado por falta de limite.");
        }
    }
}

