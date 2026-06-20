using PlataformaCursos.Data;
using PlataformaCursos.Models;
using PlataformaCursos.Repositories;

namespace PlataformaCursos;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var bancoDados = new BancoDados();
        bancoDados.CriarBancoETabelas();

        var repository = new PlataformaCursosRepository();
        if (!repository.ExisteAlunoComNome("Kaique Lemes"))
        {
            repository.SalvarAluno(new Aluno("Kaique Lemes", "kaique@email.com", "123456"));
        }

        Application.Run(new Form1());
    }
}
