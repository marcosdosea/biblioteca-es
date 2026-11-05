using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service.Tests;

[TestClass]
public class AutorServiceTests
{
    private BibliotecaContext contexto = null!;
    private IAutorService servicoAutor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var nomeBanco = $"Biblioteca_{Guid.NewGuid()}";

        var opcoes = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseInMemoryDatabase(nomeBanco)
            .Options;

        contexto = new BibliotecaContext(opcoes);

        contexto.Autors.AddRange(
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

        contexto.SaveChanges();

        servicoAutor = new AutorService(contexto);
    }

    [TestCleanup]
    public void Finalizar()
    {
        contexto.Dispose();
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
        var idRetornado = servicoAutor.Create(autor);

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
        servicoAutor.Create(autorEsperado);

        // Assert
        var autorCriado = servicoAutor.Get(4);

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
        servicoAutor.Delete(2);

        // Assert
        var autorExcluido = servicoAutor.Get(2);
        var autoresRestantes = servicoAutor.GetAll().ToList();

        Assert.IsNull(autorExcluido);
        Assert.HasCount(2, autoresRestantes);
        Assert.IsFalse(autoresRestantes.Any(autor => autor.Id == 2));
    }

    [TestMethod]
    public void Delete_QuandoAutorNaoExiste_NaoDeveAlterarOsDados()
    {
        // Arrange
        var autoresIniciais = servicoAutor.GetAll().ToList();

        // Act
        servicoAutor.Delete(999);

        // Assert
        var autoresFinais = servicoAutor.GetAll().ToList();

        Assert.HasCount(autoresIniciais.Count, autoresFinais);
        CollectionAssert.AreEquivalent(
            autoresIniciais.Select(autor => autor.Id).ToList(),
            autoresFinais.Select(autor => autor.Id).ToList());
    }

    [TestMethod]
    public void Edit_QuandoAutorExiste_DeveAtualizarSeusDados()
    {
        // Arrange
        var autor = servicoAutor.Get(3);

        Assert.IsNotNull(autor);

        autor!.Nome = "Paulo Coelho";
        autor.DataNascimento = new DateTime(1950, 11, 21);

        // Act
        servicoAutor.Edit(autor);

        // Assert
        var autorAtualizado = servicoAutor.Get(3);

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
        var autor = servicoAutor.Get(1);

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
        var autor = servicoAutor.Get(999);

        // Assert
        Assert.IsNull(autor);
    }

    [TestMethod]
    public void GetAll_QuandoExistemAutores_DeveRetornarTodosOsAutores()
    {
        // Act
        var autores = servicoAutor.GetAll().ToList();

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
        contexto.Autors.RemoveRange(contexto.Autors);
        contexto.SaveChanges();

        // Act
        var autores = servicoAutor.GetAll().ToList();

        // Assert
        Assert.IsNotNull(autores);
        Assert.IsEmpty(autores);
    }

    [TestMethod]
    public void GetByNome_QuandoExisteCorrespondencia_DeveRetornarAutoresCorrespondentes()
    {
        // Act
        var autores = servicoAutor.GetByNome("Machado").ToList();

        // Assert
        Assert.HasCount(1, autores);
        Assert.AreEqual("Machado de Assis", autores[0].Nome);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeCorrespondeAoInicio_DeveRetornarTodosOsAutoresCorrespondentes()
    {
        // Arrange
        contexto.Autors.Add(new Autor
        {
            Id = 4,
            Nome = "Machado de Almeida",
            DataNascimento = new DateTime(1980, 1, 1)
        });

        contexto.SaveChanges();

        // Act
        var autores = servicoAutor.GetByNome("Machado").ToList();

        // Assert
        Assert.HasCount(2, autores);
        Assert.IsTrue(
            autores.All(autor => autor.Nome.StartsWith("Machado")));
    }

    [TestMethod]
    public void GetByNome_QuandoNaoExisteCorrespondencia_DeveRetornarColecaoVazia()
    {
        // Act
        var autores = servicoAutor.GetByNome("José").ToList();

        // Assert
        Assert.IsNotNull(autores);
        Assert.IsEmpty(autores);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeEstaVazio_DeveRetornarTodosOsAutores()
    {
        // Act
        var autores = servicoAutor.GetByNome(string.Empty).ToList();

        // Assert
        Assert.HasCount(3, autores);
    }
}