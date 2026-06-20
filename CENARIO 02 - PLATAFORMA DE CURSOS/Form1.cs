using PlataformaCursos.Exceptions;
using PlataformaCursos.Models;
using PlataformaCursos.Pagamentos;
using PlataformaCursos.Repositories;

namespace PlataformaCursos;

public class Form1 : Form
{
    private readonly PlataformaCursosRepository repository = new();

    private readonly TabControl tabs = new();
    private readonly DataGridView grid = new();

    private TextBox txtAlunoNome = null!;
    private TextBox txtAlunoEmail = null!;
    private TextBox txtAlunoSenha = null!;

    private TextBox txtCursoTitulo = null!;
    private TextBox txtCursoDescricao = null!;
    private NumericUpDown nudCursoCarga = null!;
    private ComboBox cboCursoTipo = null!;
    private NumericUpDown nudCursoValor = null!;

    private ComboBox cboAulaCurso = null!;
    private TextBox txtAulaTitulo = null!;
    private TextBox txtAulaConteudo = null!;
    private NumericUpDown nudAulaDuracao = null!;

    private ComboBox cboMatriculaAluno = null!;
    private ComboBox cboMatriculaCurso = null!;
    private ComboBox cboPagamentoTipo = null!;
    private TextBox txtPagamentoChaveOuCartao = null!;
    private NumericUpDown nudPagamentoLimite = null!;

    private ComboBox cboProgressoMatricula = null!;
    private ComboBox cboProgressoAula = null!;

    public Form1()
    {
        Text = "Plataforma de Cursos";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1180, 760);
        Size = new Size(1180, 760);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        MontarTela();
        AtualizarTudo();
    }

    private void MontarTela()
    {
        Label titulo = new()
        {
            Text = "Cenario 02 - Plataforma de Cursos",
            Dock = DockStyle.Top,
            Height = 58,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.White
        };

        tabs.Dock = DockStyle.Top;
        tabs.Height = 325;

        tabs.TabPages.Add(CriarAbaAluno());
        tabs.TabPages.Add(CriarAbaCurso());
        tabs.TabPages.Add(CriarAbaAula());
        tabs.TabPages.Add(CriarAbaMatricula());
        tabs.TabPages.Add(CriarAbaProgresso());
        tabs.TabPages.Add(CriarAbaConsultas());

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.RowHeadersVisible = false;

        Controls.Add(grid);
        Controls.Add(tabs);
        Controls.Add(titulo);
    }

    private TabPage CriarAbaAluno()
    {
        TabPage page = NovaAba("Alunos");
        txtAlunoNome = AdicionarTextBox(page, "Nome", 35, 35, 360);
        txtAlunoEmail = AdicionarTextBox(page, "Email", 35, 105, 360);
        txtAlunoSenha = AdicionarTextBox(page, "Senha", 35, 175, 360);
        AdicionarBotao(page, "Salvar aluno", 440, 105, CadastrarAluno);
        return page;
    }

    private TabPage CriarAbaCurso()
    {
        TabPage page = NovaAba("Cursos");
        txtCursoTitulo = AdicionarTextBox(page, "Titulo", 35, 35, 350);
        txtCursoDescricao = AdicionarTextBox(page, "Descricao", 35, 105, 350);
        nudCursoCarga = AdicionarNumero(page, "Carga horaria", 420, 35, 160, 1, 1000, 20);
        cboCursoTipo = AdicionarCombo(page, "Tipo", 420, 105, 180);
        cboCursoTipo.Items.AddRange(new object[] { "Gratuito", "Pago" });
        cboCursoTipo.SelectedIndex = 0;
        cboCursoTipo.SelectedIndexChanged += (_, _) => nudCursoValor.Enabled = cboCursoTipo.Text == "Pago";
        nudCursoValor = AdicionarDecimal(page, "Valor", 630, 105, 170);
        nudCursoValor.Enabled = false;
        AdicionarBotao(page, "Salvar curso", 835, 105, CadastrarCurso);
        return page;
    }

    private TabPage CriarAbaAula()
    {
        TabPage page = NovaAba("Aulas");
        cboAulaCurso = AdicionarCombo(page, "Curso", 35, 35, 390);
        txtAulaTitulo = AdicionarTextBox(page, "Titulo da aula", 35, 105, 390);
        txtAulaConteudo = AdicionarTextBox(page, "Conteudo", 455, 35, 390);
        nudAulaDuracao = AdicionarNumero(page, "Duracao", 455, 105, 160, 1, 500, 30);
        AdicionarBotao(page, "Salvar aula", 650, 105, CadastrarAula);
        return page;
    }

    private TabPage CriarAbaMatricula()
    {
        TabPage page = NovaAba("Matriculas");
        cboMatriculaAluno = AdicionarCombo(page, "Aluno", 35, 35, 330);
        cboMatriculaCurso = AdicionarCombo(page, "Curso", 395, 35, 330);
        cboPagamentoTipo = AdicionarCombo(page, "Pagamento", 35, 115, 200);
        cboPagamentoTipo.Items.AddRange(new object[] { "Cartao", "Pix" });
        cboPagamentoTipo.SelectedIndex = 0;
        txtPagamentoChaveOuCartao = AdicionarTextBox(page, "Cartao ou chave Pix", 265, 115, 300);
        nudPagamentoLimite = AdicionarDecimal(page, "Limite cartao", 595, 115, 170);
        AdicionarBotao(page, "Matricular", 800, 115, MatricularAluno);
        return page;
    }

    private TabPage CriarAbaProgresso()
    {
        TabPage page = NovaAba("Progresso");
        cboProgressoMatricula = AdicionarCombo(page, "Matricula", 35, 35, 430);
        cboProgressoAula = AdicionarCombo(page, "Aula concluida", 495, 35, 430);
        AdicionarBotao(page, "Marcar concluida", 35, 120, MarcarAulaConcluida);
        return page;
    }

    private TabPage CriarAbaConsultas()
    {
        TabPage page = NovaAba("Consultas");
        AdicionarBotao(page, "Alunos", 35, 55, () => grid.DataSource = repository.ObterAlunosTabela());
        AdicionarBotao(page, "Cursos", 190, 55, () => grid.DataSource = repository.ObterCursosTabela());
        AdicionarBotao(page, "Aulas", 345, 55, () => grid.DataSource = repository.ObterAulasTabela());
        AdicionarBotao(page, "Matriculas", 500, 55, () => grid.DataSource = repository.ObterMatriculasTabela());
        return page;
    }

    private void CadastrarAluno()
    {
        try
        {
            var aluno = new Aluno(txtAlunoNome.Text, txtAlunoEmail.Text, txtAlunoSenha.Text);
            int id = repository.SalvarAluno(aluno);
            Mensagem($"Aluno cadastrado com ID {id}.");
            LimparTextos(txtAlunoNome, txtAlunoEmail, txtAlunoSenha);
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void CadastrarCurso()
    {
        try
        {
            Curso curso = cboCursoTipo.Text == "Pago"
                ? new CursoPago(txtCursoTitulo.Text, txtCursoDescricao.Text, (int)nudCursoCarga.Value, nudCursoValor.Value)
                : new CursoGratuito(txtCursoTitulo.Text, txtCursoDescricao.Text, (int)nudCursoCarga.Value);

            int id = repository.SalvarCurso(curso);
            Mensagem($"Curso cadastrado com ID {id}.");
            LimparTextos(txtCursoTitulo, txtCursoDescricao);
            nudCursoValor.Value = 0;
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void CadastrarAula()
    {
        try
        {
            int cursoId = IdSelecionado(cboAulaCurso);
            var aula = new Aula(txtAulaTitulo.Text, txtAulaConteudo.Text, (int)nudAulaDuracao.Value);
            int id = repository.SalvarAula(cursoId, aula);
            Mensagem($"Aula cadastrada com ID {id}.");
            LimparTextos(txtAulaTitulo, txtAulaConteudo);
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void MatricularAluno()
    {
        try
        {
            int alunoId = IdSelecionado(cboMatriculaAluno);
            int cursoId = IdSelecionado(cboMatriculaCurso);

            if (repository.ExisteMatricula(alunoId, cursoId))
            {
                throw new MatriculaDuplicadaException("O aluno ja possui matricula ativa ou pendente nesse curso.");
            }

            (string tipo, decimal valor) = repository.ObterTipoEValorCurso(cursoId);
            if (tipo == "Pago")
            {
                if (cboPagamentoTipo.Text == "Pix")
                {
                    new PagamentoPix(txtPagamentoChaveOuCartao.Text).ProcessarTransacao(valor);
                }
                else
                {
                    new PagamentoCartao(txtPagamentoChaveOuCartao.Text, nudPagamentoLimite.Value).ProcessarTransacao(valor);
                }
            }

            int id = repository.SalvarMatricula(alunoId, cursoId, StatusMatricula.Ativa.ToString());
            Mensagem($"Matricula cadastrada com ID {id}.");
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void MarcarAulaConcluida()
    {
        try
        {
            int matriculaId = IdSelecionado(cboProgressoMatricula);
            int aulaId = IdSelecionado(cboProgressoAula);

            if (repository.ObterStatusMatricula(matriculaId) != StatusMatricula.Ativa.ToString())
            {
                throw new AcessoNegadoException("A matricula nao esta ativa.");
            }

            if (!repository.AulaPertenceAoCursoDaMatricula(matriculaId, aulaId))
            {
                throw new AulaNaoEncontradaException("A aula nao pertence ao curso dessa matricula.");
            }

            if (repository.AulaJaConcluida(matriculaId, aulaId))
            {
                Mensagem("Essa aula ja foi concluida.");
                return;
            }

            repository.SalvarAulaConcluida(matriculaId, aulaId);
            Mensagem("Progresso registrado.");
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void AtualizarTudo()
    {
        CarregarCombo(cboAulaCurso, repository.ObterCursosCombo());
        CarregarCombo(cboMatriculaAluno, repository.ObterAlunosCombo());
        CarregarCombo(cboMatriculaCurso, repository.ObterCursosCombo());
        CarregarCombo(cboProgressoMatricula, repository.ObterMatriculasCombo());
        CarregarCombo(cboProgressoAula, repository.ObterAulasCombo());
        grid.DataSource = repository.ObterMatriculasTabela();
    }

    private static TabPage NovaAba(string titulo)
    {
        return new TabPage(titulo) { BackColor = Color.White };
    }

    private static TextBox AdicionarTextBox(Control parent, string label, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true });
        TextBox textBox = new() { Location = new Point(x, y + 25), Width = width, Height = 30 };
        parent.Controls.Add(textBox);
        return textBox;
    }

    private static ComboBox AdicionarCombo(Control parent, string label, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true });
        ComboBox combo = new() { Location = new Point(x, y + 25), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
        parent.Controls.Add(combo);
        return combo;
    }

    private static NumericUpDown AdicionarNumero(Control parent, string label, int x, int y, int width, int min, int max, int value)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true });
        NumericUpDown number = new() { Location = new Point(x, y + 25), Width = width, Minimum = min, Maximum = max, Value = value };
        parent.Controls.Add(number);
        return number;
    }

    private static NumericUpDown AdicionarDecimal(Control parent, string label, int x, int y, int width)
    {
        NumericUpDown number = AdicionarNumero(parent, label, x, y, width, 0, 100000, 0);
        number.DecimalPlaces = 2;
        number.Increment = 10;
        return number;
    }

    private static void AdicionarBotao(Control parent, string text, int x, int y, Action action)
    {
        Button button = new()
        {
            Text = text,
            Location = new Point(x, y),
            Width = 135,
            Height = 42,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
    }

    private static void CarregarCombo(ComboBox combo, List<ComboItem> itens)
    {
        combo.DataSource = null;
        combo.DataSource = itens;
        combo.DisplayMember = nameof(ComboItem.Texto);
        combo.ValueMember = nameof(ComboItem.Id);
    }

    private static int IdSelecionado(ComboBox combo)
    {
        if (combo.SelectedItem is not ComboItem item)
        {
            throw new InvalidOperationException("Selecione um item valido.");
        }

        return item.Id;
    }

    private static void LimparTextos(params TextBox[] textBoxes)
    {
        foreach (TextBox textBox in textBoxes)
        {
            textBox.Clear();
        }
    }

    private static void Mensagem(string message)
    {
        MessageBox.Show(message, "Plataforma de Cursos", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void Erro(Exception ex)
    {
        MessageBox.Show(ex.Message, "Atencao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
