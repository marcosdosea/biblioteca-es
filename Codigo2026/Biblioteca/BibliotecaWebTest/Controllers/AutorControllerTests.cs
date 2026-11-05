using BibliotecaWeb.Models;
using Core;
using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BibliotecaWeb.Controllers.Tests;

[TestClass]
public class AutorControllerTests
{
    private Mock<IAutorService> autorServiceMock = null!;
    private AutorController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        autorServiceMock = new Mock<IAutorService>();

        autorServiceMock
            .Setup(service => service.GetAll())
            .Returns(ObterAutoresDeTeste());

        autorServiceMock
            .Setup(service => service.Get(1))
            .Returns(ObterAutorAlvo());

        autorServiceMock
            .Setup(service => service.Get(999))
            .Returns((Autor?)null);

        controller = new AutorController(autorServiceMock.Object);
    }

    [TestMethod]
    public void Index_QuandoChamado_DeveRetornarViewComTodosOsAutores()
    {
        // Act
        var resultado = controller.Index();

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autores = Assert.IsInstanceOfType<IEnumerable<AutorViewModel>>(
            viewResult.ViewData.Model);

        Assert.HasCount(3, autores);

        var primeiroAutor = autores.First();

        Assert.AreEqual(1u, primeiroAutor.Id);
        Assert.AreEqual("Graciliano Ramos", primeiroAutor.Nome);

        autorServiceMock.Verify(
            service => service.GetAll(),
            Times.Once);
    }

    [TestMethod]
    public void Index_QuandoNaoExistemAutores_DeveRetornarViewComColecaoVazia()
    {
        // Arrange
        autorServiceMock
            .Setup(service => service.GetAll())
            .Returns(Array.Empty<Autor>());

        // Act
        var resultado = controller.Index();

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autores = Assert.IsInstanceOfType<IEnumerable<AutorViewModel>>(
            viewResult.ViewData.Model);

        Assert.IsEmpty(autores);

        autorServiceMock.Verify(
            service => service.GetAll(),
            Times.Once);
    }

    [TestMethod]
    public void Details_QuandoAutorExiste_DeveRetornarViewComAutor()
    {
        // Act
        var resultado = controller.Details(1);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(1u, autor.Id);
        Assert.AreEqual("Machado de Assis", autor.Nome);
        Assert.AreEqual(
            new DateTime(1839, 6, 21),
            autor.DataNascimento);

        autorServiceMock.Verify(
            service => service.Get(1),
            Times.Once);
    }

    [TestMethod]
    public void Details_QuandoAutorNaoExiste_DeveRetornarViewComModeloVazio()
    {
        // Act
        var resultado = controller.Details(999);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, autor.Id);
        Assert.IsTrue(string.IsNullOrEmpty(autor.Nome));

        autorServiceMock.Verify(
            service => service.Get(999),
            Times.Once);
    }

    [TestMethod]
    public void Create_QuandoRequisicaoGet_DeveRetornarViewComModeloInicial()
    {
        // Act
        var resultado = controller.Create();

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, autor.Id);
        Assert.IsFalse(autor.DataNascimento == default);
        Assert.IsTrue(autor.DataNascimento <= DateTime.Now);
    }

    [TestMethod]
    public void Create_QuandoModeloValido_DeveCriarAutorERedirecionarParaIndex()
    {
        // Arrange
        var modelo = CriarModeloDeNovoAutor();
        Autor? autorCriado = null;

        autorServiceMock
            .Setup(service => service.Create(It.IsAny<Autor>()))
            .Callback<Autor>(autor => autorCriado = autor);

        // Act
        var resultado = controller.Create(modelo);

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        Assert.IsNotNull(autorCriado);
        Assert.AreEqual(modelo.Id, autorCriado.Id);
        Assert.AreEqual(modelo.Nome, autorCriado.Nome);
        Assert.AreEqual(
            modelo.DataNascimento,
            autorCriado.DataNascimento);

        autorServiceMock.Verify(
            service => service.Create(It.IsAny<Autor>()),
            Times.Once);
    }

    [TestMethod]
    public void Create_QuandoModeloInvalido_NaoDeveCriarAutor()
    {
        // Arrange
        controller.ModelState.AddModelError(
            nameof(AutorViewModel.Nome),
            "O nome é obrigatório.");

        // Act
        var resultado = controller.Create(CriarModeloDeNovoAutor());

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        autorServiceMock.Verify(
            service => service.Create(It.IsAny<Autor>()),
            Times.Never);
    }

    [TestMethod]
    public void Edit_QuandoRequisicaoGetEAutorExiste_DeveRetornarViewComAutor()
    {
        // Act
        var resultado = controller.Edit(1);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(1u, autor.Id);
        Assert.AreEqual("Machado de Assis", autor.Nome);
        Assert.AreEqual(
            new DateTime(1839, 6, 21),
            autor.DataNascimento);

        autorServiceMock.Verify(
            service => service.Get(1),
            Times.Once);
    }

    [TestMethod]
    public void Edit_QuandoRequisicaoGetEAutorNaoExiste_DeveRetornarViewComModeloVazio()
    {
        // Act
        var resultado = controller.Edit(999);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, autor.Id);
        Assert.IsTrue(string.IsNullOrEmpty(autor.Nome));

        autorServiceMock.Verify(
            service => service.Get(999),
            Times.Once);
    }

    [TestMethod]
    public void Edit_QuandoModeloValido_DeveAtualizarAutorERedirecionarParaIndex()
    {
        // Arrange
        var modelo = CriarModeloDeAutorExistente();
        Autor? autorEditado = null;

        autorServiceMock
            .Setup(service => service.Edit(It.IsAny<Autor>()))
            .Callback<Autor>(autor => autorEditado = autor);

        // Act
        var resultado = controller.Edit(modelo);

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        Assert.IsNotNull(autorEditado);
        Assert.AreEqual(modelo.Id, autorEditado.Id);
        Assert.AreEqual(modelo.Nome, autorEditado.Nome);
        Assert.AreEqual(
            modelo.DataNascimento,
            autorEditado.DataNascimento);

        autorServiceMock.Verify(
            service => service.Edit(It.IsAny<Autor>()),
            Times.Once);
    }

    [TestMethod]
    public void Edit_QuandoModeloInvalido_NaoDeveAtualizarAutor()
    {
        // Arrange
        controller.ModelState.AddModelError(
            nameof(AutorViewModel.Nome),
            "O nome é obrigatório.");

        // Act
        var resultado = controller.Edit(CriarModeloDeAutorExistente());

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        autorServiceMock.Verify(
            service => service.Edit(It.IsAny<Autor>()),
            Times.Never);
    }

    [TestMethod]
    public void Delete_QuandoRequisicaoGetEAutorExiste_DeveRetornarViewComAutor()
    {
        // Act
        var resultado = controller.Delete(1);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(1u, autor.Id);
        Assert.AreEqual("Machado de Assis", autor.Nome);
        Assert.AreEqual(
            new DateTime(1839, 6, 21),
            autor.DataNascimento);

        autorServiceMock.Verify(
            service => service.Get(1),
            Times.Once);
    }

    [TestMethod]
    public void Delete_QuandoRequisicaoGetEAutorNaoExiste_DeveRetornarViewComModeloVazio()
    {
        // Act
        var resultado = controller.Delete(999);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var autor = Assert.IsInstanceOfType<AutorViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, autor.Id);
        Assert.IsTrue(string.IsNullOrEmpty(autor.Nome));

        autorServiceMock.Verify(
            service => service.Get(999),
            Times.Once);
    }

    [TestMethod]
    public void Delete_QuandoRequisicaoPost_DeveExcluirAutorERedirecionarParaIndex()
    {
        // Arrange
        var modelo = CriarModeloDeAutorExistente();

        // Act
        var resultado = controller.Delete(modelo);

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        autorServiceMock.Verify(
            service => service.Delete(modelo.Id),
            Times.Once);
    }

    private static void VerificarRedirecionamentoParaIndex(ActionResult resultado)
    {
        var redirectResult =
            Assert.IsInstanceOfType<RedirectToActionResult>(resultado);

        Assert.IsNull(redirectResult.ControllerName);
        Assert.AreEqual(
            nameof(AutorController.Index),
            redirectResult.ActionName);
    }

    private static AutorViewModel CriarModeloDeNovoAutor()
    {
        return new AutorViewModel
        {
            Id = 4,
            Nome = "Ian Sommerville",
            DataNascimento = new DateTime(1951, 2, 23)
        };
    }

    private static AutorViewModel CriarModeloDeAutorExistente()
    {
        return new AutorViewModel
        {
            Id = 2,
            Nome = "Machado de Assis",
            DataNascimento = new DateTime(1839, 6, 21)
        };
    }

    private static Autor ObterAutorAlvo()
    {
        return new Autor
        {
            Id = 1,
            Nome = "Machado de Assis",
            DataNascimento = new DateTime(1839, 6, 21)
        };
    }

    private static IEnumerable<Autor> ObterAutoresDeTeste()
    {
        return
        [
            new Autor
            {
                Id = 1,
                Nome = "Graciliano Ramos",
                DataNascimento = new DateTime(1892, 10, 27)
            },
            new Autor
            {
                Id = 2,
                Nome = "Machado de Assis",
                DataNascimento = new DateTime(1839, 6, 21)
            },
            new Autor
            {
                Id = 3,
                Nome = "Marcos Dósea",
                DataNascimento = new DateTime(1982, 1, 1)
            }
        ];
    }
}