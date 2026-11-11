using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service.Tests;

[TestClass]
public class LivroServiceTests
{
    private BibliotecaContext context = null!;
    private LivroService serviceLivro = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var nomeBanco = $"Biblioteca_{Guid.NewGuid()}";

        var opcoes = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseInMemoryDatabase(nomeBanco)
            .Options;

        context = new BibliotecaContext(opcoes);

        var editoraCompanhia = new Editora
        {
            Id = 1,
            Nome = "Companhia das Letras"
        };

        var editoraModerna = new Editora
        {
            Id = 2,
            Nome = "Editora Moderna"
        };

        context.Editoras.AddRange(editoraCompanhia, editoraModerna);

        context.Livros.AddRange(
            new Livro
            {
                Id = 1,
                Isbn = "9788535914849",
                IdEditora = editoraCompanhia.Id,
                IdEditoraNavigation = editoraCompanhia,
                Nome = "Dom Casmurro",
                DataPublicacao = new DateTime(1899, 1, 1),
                Resumo = "Romance de Machado de Assis."
            },
            new Livro
            {
                Id = 2,
                Isbn = "9788535902778",
                IdEditora = editoraModerna.Id,
                IdEditoraNavigation = editoraModerna,
                Nome = "A Moreninha",
                DataPublicacao = new DateTime(1844, 1, 1),
                Resumo = "Romance de Joaquim Manuel de Macedo."
            },
            new Livro
            {
                Id = 3,
                Isbn = "9788535914849",
                IdEditora = editoraCompanhia.Id,
                IdEditoraNavigation = editoraCompanhia,
                Nome = "Memórias Póstumas de Brás Cubas",
                DataPublicacao = new DateTime(1881, 1, 1),
                Resumo = "Romance de Machado de Assis."
            });

        context.SaveChanges();

        serviceLivro = new LivroService(context);
    }

    [TestCleanup]
    public void Finalizar()
    {
        context.Dispose();
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveRetornarIdDoLivroCriado()
    {
        // Arrange
        var livro = CriarNovoLivro();

        // Act
        var idRetornado = serviceLivro.Create(livro);

        // Assert
        Assert.AreEqual(4u, idRetornado);
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveArmazenarLivro()
    {
        // Arrange
        var livroEsperado = CriarNovoLivro();

        // Act
        serviceLivro.Create(livroEsperado);

        // Assert
        var livroCriado = serviceLivro.Get(livroEsperado.Id);

        Assert.IsNotNull(livroCriado);
        Assert.AreEqual(livroEsperado.Id, livroCriado.Id);
        Assert.AreEqual(livroEsperado.Isbn, livroCriado.Isbn);
        Assert.AreEqual(livroEsperado.IdEditora, livroCriado.IdEditora);
        Assert.AreEqual(livroEsperado.Nome, livroCriado.Nome);
        Assert.AreEqual(
            livroEsperado.DataPublicacao,
            livroCriado.DataPublicacao);
        Assert.AreEqual(livroEsperado.Resumo, livroCriado.Resumo);
    }

    [TestMethod]
    public void Delete_QuandoLivroExiste_DeveRemoverLivro()
    {
        // Act
        serviceLivro.Delete(2);

        // Assert
        var livroExcluido = serviceLivro.Get(2);
        var livrosRestantes = serviceLivro.GetAll().ToList();

        Assert.IsNull(livroExcluido);
        Assert.HasCount(2, livrosRestantes);
        Assert.IsFalse(livrosRestantes.Any(livro => livro.Id == 2));
    }

    [TestMethod]
    public void Delete_QuandoLivroNaoExiste_NaoDeveAlterarOsDados()
    {
        // Arrange
        var livrosIniciais = serviceLivro.GetAll().ToList();

        // Act
        serviceLivro.Delete(999);

        // Assert
        var livrosFinais = serviceLivro.GetAll().ToList();

        Assert.HasCount(livrosIniciais.Count, livrosFinais);
        CollectionAssert.AreEquivalent(
            livrosIniciais.Select(livro => livro.Id).ToList(),
            livrosFinais.Select(livro => livro.Id).ToList());
    }

    [TestMethod]
    public void Edit_QuandoLivroExiste_DeveAtualizarSeusDados()
    {
        // Arrange
        var livro = serviceLivro.Get(3);

        Assert.IsNotNull(livro);

        livro!.Nome = "Livro Atualizado";
        livro.Isbn = "9780000000000";
        livro.DataPublicacao = new DateTime(2026, 1, 1);
        livro.Resumo = "Resumo atualizado.";

        // Act
        serviceLivro.Edit(livro);

        // Assert
        var livroAtualizado = serviceLivro.Get(3);

        Assert.IsNotNull(livroAtualizado);
        Assert.AreEqual("Livro Atualizado", livroAtualizado.Nome);
        Assert.AreEqual("9780000000000", livroAtualizado.Isbn);
        Assert.AreEqual(
            new DateTime(2026, 1, 1),
            livroAtualizado.DataPublicacao);
        Assert.AreEqual("Resumo atualizado.", livroAtualizado.Resumo);
    }

    [TestMethod]
    public void Get_QuandoIdExiste_DeveRetornarLivroCorrespondente()
    {
        // Act
        var livro = serviceLivro.Get(1);

        // Assert
        Assert.IsNotNull(livro);
        Assert.AreEqual(1u, livro.Id);
        Assert.AreEqual("9788535914849", livro.Isbn);
        Assert.AreEqual(1u, livro.IdEditora);
        Assert.AreEqual("Dom Casmurro", livro.Nome);
        Assert.AreEqual(
            new DateTime(1899, 1, 1),
            livro.DataPublicacao);
    }

    [TestMethod]
    public void Get_QuandoIdNaoExiste_DeveRetornarNulo()
    {
        // Act
        var livro = serviceLivro.Get(999);

        // Assert
        Assert.IsNull(livro);
    }

    [TestMethod]
    public void GetAll_QuandoExistemLivros_DeveRetornarTodosOsLivros()
    {
        // Act
        var livros = serviceLivro.GetAll().ToList();

        // Assert
        Assert.HasCount(3, livros);
        CollectionAssert.AreEquivalent(
            new uint[] { 1, 2, 3 },
            livros.Select(livro => livro.Id).ToList());
    }

    [TestMethod]
    public void GetAll_QuandoNaoHaLivros_DeveRetornarColecaoVazia()
    {
        // Arrange
        context.Livros.RemoveRange(context.Livros);
        context.SaveChanges();

        // Act
        var livros = serviceLivro.GetAll().ToList();

        // Assert
        Assert.IsEmpty(livros);
    }

    [TestMethod]
    public void GetByNome_QuandoExisteCorrespondencia_DeveRetornarLivrosCorrespondentes()
    {
        // Act
        var livros = serviceLivro.GetByNome("Dom").ToList();

        // Assert
        Assert.HasCount(1, livros);
        Assert.AreEqual("Dom Casmurro", livros[0].Nome);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeCorrespondeAoInicio_DeveRetornarLivrosOrdenados()
    {
        // Act
        var livros = serviceLivro.GetByNome("M").ToList();

        // Assert
        Assert.HasCount(1, livros);
        Assert.AreEqual("Memórias Póstumas de Brás Cubas", livros[0].Nome);
    }

    [TestMethod]
    public void GetByNome_QuandoNaoExisteCorrespondencia_DeveRetornarColecaoVazia()
    {
        // Act
        var livros = serviceLivro.GetByNome("Livro inexistente").ToList();

        // Assert
        Assert.IsEmpty(livros);
    }

    [TestMethod]
    public void GetNyNomeEditora_QuandoExisteCorrespondencia_DeveRetornarLivrosDaEditora()
    {
        // Act
        var livros = serviceLivro.GetNyNomeEditora("Companhia").ToList();

        // Assert
        Assert.HasCount(2, livros);
        CollectionAssert.AreEquivalent(
            new uint[] { 1, 3 },
            livros.Select(livro => livro.Id).ToList());
    }

    private static Livro CriarNovoLivro()
    {
        return new Livro
        {
            Id = 4,
            Isbn = "9780000000000",
            IdEditora = 1,
            Nome = "Grande Sertão: Veredas",
            DataPublicacao = new DateTime(1956, 1, 1),
            Resumo = "Romance de João Guimarães Rosa."
        };
    }
}