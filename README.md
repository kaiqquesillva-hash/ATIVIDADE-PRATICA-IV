# Atividade Pratica IV - Programacao Orientada a Objetos II

Projeto em C# com Windows Forms e banco de dados para o cenario **Plataforma de Cursos**.

## Cenario escolhido

Uma plataforma de cursos possui alunos, cursos, aulas, matriculas, registro de progresso e formas de pagamento para cursos pagos.

O projeto demonstra:

- Heranca entre `Curso`, `CursoGratuito` e `CursoPago`;
- Composicao entre `Curso` e `Aula`;
- Composicao entre `Matricula` e `RegistroProgresso`;
- Associacao entre `Aluno`, `Curso` e `Matricula`;
- Interface `IMetodoPagamento`;
- Implementacoes de pagamento por cartao e Pix;
- Conexao com banco SQL Server LocalDB;
- Tratamento de excecoes para matricula duplicada, curso inativo, pagamento recusado, chave Pix invalida, aula inexistente e acesso negado.

## Estrutura

```text
ATIVIDADE PRATICA IV
|-- README.md
|-- ATIVIDADE PRATICA IV.slnx
|-- CENARIO 02 - PLATAFORMA DE CURSOS
    |-- PlataformaCursos.csproj
    |-- PlataformaCursos.sln
    |-- Program.cs
    |-- Form1.cs
    |-- Data
    |-- Models
    |-- Interfaces
    |-- Pagamentos
    |-- Exceptions
    |-- Repositories
    |-- Services
```

## Como executar

Entre na pasta do projeto:

```bash
cd "CENARIO 02 - PLATAFORMA DE CURSOS"
```

Compile:

```bash
dotnet build
```

Execute:

```bash
dotnet run
```

## Como abrir no Visual Studio

Abra o arquivo:

```text
CENARIO 02 - PLATAFORMA DE CURSOS/PlataformaCursos.sln
```

Depois, no botao verde de executar, selecione o projeto `PlataformaCursos`.

Se aparecer a opcao `Documento Atual (Program.cs)`, troque para `PlataformaCursos`.

Caso apareca erro sobre `project.assets.json`, use:

```bash
dotnet restore
```

ou clique com o botao direito no projeto no Visual Studio e escolha **Restaurar Pacotes NuGet**.

## Funcionalidades do sistema

Ao executar, a tela do Windows Forms permite:

1. Cadastrar aluno;
2. Cadastrar curso gratuito ou pago;
3. Cadastrar aula em um curso;
4. Matricular aluno em curso;
5. Processar pagamento de curso pago por cartao ou Pix;
6. Marcar aula como concluida;
7. Listar alunos, cursos, aulas e matriculas;
8. Visualizar o progresso do aluno.

## Banco de dados

O sistema usa SQL Server LocalDB com o banco:

```text
PlataformaCursosDb
```

Ao iniciar o programa, o banco e as tabelas sao criados automaticamente se ainda nao existirem.

Tabelas criadas:

- `Alunos`
- `Cursos`
- `Aulas`
- `Matriculas`
- `AulasConcluidas`

## Tecnologias

- C#
- .NET 10
- Windows Forms
- SQL Server LocalDB
