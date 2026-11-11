using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service.Tests;

[TestClass]
public class AutorServiceTests
{
    private BibliotecaContext context = null!;
    private IAutorService serviceAutor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var nomeBanco = $"Biblioteca_{Guid.NewGuid()}";

        var opcoes = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseInMemoryDatabase(nomeBanco)
            .Options;

        context = new BibliotecaContext(opcoes);

        context.Autors.AddRange(
            new Autor
            {
                Id = 1,
                Nome = "Machado de Assis",
                DataNascimento = new DateTime(1917, 12, 31)
            },
            new Autor
            {
                Id = 2,
                Nome = "Ian S. Sommervile",
                DataNascimento = new DateTime(1935, 12, 31)
            },
            new Autor
            {
                Id = 3,
                Nome = "Gleford Myers",
                DataNascimento = new DateTime(1900, 11, 20)
            });

        context.SaveChanges();

        serviceAutor = new AutorService(context);
    }

    [TestCleanup]
    public void Finalizar()
    {
        context.Dispose();
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveRetornarIdDoAutorCriado()
    {
        // Arrange
        var autor = new Autor
        {
            Id = 4,
            Nome = "Graciliano Ramos",
            DataNascimento = new DateTime(1900, 12, 25)
        };

        // Act
        var idRetornado = serviceAutor.Create(autor);

        // Assert
        Assert.AreEqual(4u, idRetornado);
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveArmazenarAutor()
    {
        // Arrange
        var autorEsperado = new Autor
        {
            Id = 4,
            Nome = "Graciliano Ramos",
            DataNascimento = new DateTime(1900, 12, 25)
        };

        // Act
        serviceAutor.Create(autorEsperado);

        // Assert
        var autorCriado = serviceAutor.Get(4);

        Assert.IsNotNull(autorCriado);
        Assert.AreEqual(autorEsperado.Id, autorCriado.Id);
        Assert.AreEqual(autorEsperado.Nome, autorCriado.Nome);
        Assert.AreEqual(
            autorEsperado.DataNascimento,
            autorCriado.DataNascimento);
    }

    [TestMethod]
    public void Delete_QuandoAutorExiste_DeveRemoverAutor()
    {
        // Act
        serviceAutor.Delete(2);

        // Assert
        var autorExcluido = serviceAutor.Get(2);
        var autoresRestantes = serviceAutor.GetAll().ToList();

        Assert.IsNull(autorExcluido);
        Assert.HasCount(2, autoresRestantes);
        Assert.IsFalse(autoresRestantes.Any(autor => autor.Id == 2));
    }

    [TestMethod]
    public void Delete_QuandoAutorNaoExiste_NaoDeveAlterarOsDados()
    {
        // Arrange
        var autoresIniciais = serviceAutor.GetAll().ToList();

        // Act
        serviceAutor.Delete(999);

        // Assert
        var autoresFinais = serviceAutor.GetAll().ToList();

        Assert.HasCount(autoresIniciais.Count, autoresFinais);
        CollectionAssert.AreEquivalent(
            autoresIniciais.Select(autor => autor.Id).ToList(),
            autoresFinais.Select(autor => autor.Id).ToList());
    }

    [TestMethod]
    public void Edit_QuandoAutorExiste_DeveAtualizarSeusDados()
    {
        // Arrange
        var autor = serviceAutor.Get(3);

        Assert.IsNotNull(autor);

        autor!.Nome = "Paulo Coelho";
        autor.DataNascimento = new DateTime(1950, 11, 21);

        // Act
        serviceAutor.Edit(autor);

        // Assert
        var autorAtualizado = serviceAutor.Get(3);

        Assert.IsNotNull(autorAtualizado);
        Assert.AreEqual("Paulo Coelho", autorAtualizado.Nome);
        Assert.AreEqual(
            new DateTime(1950, 11, 21),
            autorAtualizado.DataNascimento);
    }

    [TestMethod]
    public void Get_QuandoIdExiste_DeveRetornarAutorCorrespondente()
    {
        // Act
        var autor = serviceAutor.Get(1);

        // Assert
        Assert.IsNotNull(autor);
        Assert.AreEqual(1u, autor.Id);
        Assert.AreEqual("Machado de Assis", autor.Nome);
        Assert.AreEqual(
            new DateTime(1917, 12, 31),
            autor.DataNascimento);
    }

    [TestMethod]
    public void Get_QuandoIdNaoExiste_DeveRetornarNulo()
    {
        // Act
        var autor = serviceAutor.Get(999);

        // Assert
        Assert.IsNull(autor);
    }

    [TestMethod]
    public void GetAll_QuandoExistemAutores_DeveRetornarTodosOsAutores()
    {
        // Act
        var autores = serviceAutor.GetAll().ToList();

        // Assert
        Assert.IsNotNull(autores);
        Assert.HasCount(3, autores);

        CollectionAssert.AreEquivalent(
            new uint[] { 1, 2, 3 },
            autores.Select(autor => autor.Id).ToList());
    }

    [TestMethod]
    public void GetAll_QuandoNaoHaAutores_DeveRetornarColecaoVazia()
    {
        // Arrange
        context.Autors.RemoveRange(context.Autors);
        context.SaveChanges();

        // Act
        var autores = serviceAutor.GetAll().ToList();

        // Assert
        Assert.IsNotNull(autores);
        Assert.IsEmpty(autores);
    }

    [TestMethod]
    public void GetByNome_QuandoExisteCorrespondencia_DeveRetornarAutoresCorrespondentes()
    {
        // Act
        var autores = serviceAutor.GetByNome("Machado").ToList();

        // Assert
        Assert.HasCount(1, autores);
        Assert.AreEqual("Machado de Assis", autores[0].Nome);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeCorrespondeAoInicio_DeveRetornarTodosOsAutoresCorrespondentes()
    {
        // Arrange
        context.Autors.Add(new Autor
        {
            Id = 4,
            Nome = "Machado de Almeida",
            DataNascimento = new DateTime(1980, 1, 1)
        });

        context.SaveChanges();

        // Act
        var autores = serviceAutor.GetByNome("Machado").ToList();

        // Assert
        Assert.HasCount(2, autores);
        Assert.IsTrue(
            autores.All(autor => autor.Nome.StartsWith("Machado")));
    }

    [TestMethod]
    public void GetByNome_QuandoNaoExisteCorrespondencia_DeveRetornarColecaoVazia()
    {
        // Act
        var autores = serviceAutor.GetByNome("José").ToList();

        // Assert
        Assert.IsNotNull(autores);
        Assert.IsEmpty(autores);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeEstaVazio_DeveRetornarTodosOsAutores()
    {
        // Act
        var autores = serviceAutor.GetByNome(string.Empty).ToList();

        // Assert
        Assert.HasCount(3, autores);
    }
}