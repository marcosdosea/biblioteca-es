using BibliotecaWeb.Models;
using Core;
using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BibliotecaWeb.Controllers.Tests;

[TestClass]
public class EditoraControllerTests
{
    private Mock<IEditoraService> editoraServiceMock = null!;
    private EditoraController controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        editoraServiceMock = new Mock<IEditoraService>();

        editoraServiceMock
            .Setup(service => service.GetAll())
            .Returns(ObterEditorasDeTeste());

        editoraServiceMock
            .Setup(service => service.Get(1))
            .Returns(ObterEditoraAlvo());

        editoraServiceMock
            .Setup(service => service.Get(999))
            .Returns((Editora?)null);

        controller = new EditoraController(editoraServiceMock.Object);
    }

    [TestMethod]
    public void Index_QuandoChamado_DeveRetornarViewComTodasAsEditoras()
    {
        // Act
        var resultado = controller.Index();

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editoras = Assert.IsInstanceOfType<IEnumerable<EditoraViewModel>>(
            viewResult.ViewData.Model);

        Assert.HasCount(3, editoras);

        var primeiraEditora = editoras.First();

        Assert.AreEqual(1u, primeiraEditora.Id);
        Assert.AreEqual("Companhia das Letras", primeiraEditora.Nome);
        Assert.AreEqual("Rua das Flores", primeiraEditora.Rua);
        Assert.AreEqual("Centro", primeiraEditora.Bairro);
        Assert.AreEqual("100", primeiraEditora.Numero);
        Assert.AreEqual("12345678", primeiraEditora.Cep);
        Assert.AreEqual("São Paulo", primeiraEditora.Cidade);
        Assert.AreEqual("SP", primeiraEditora.Estado);

        editoraServiceMock.Verify(
            service => service.GetAll(),
            Times.Once);
    }

    [TestMethod]
    public void Index_QuandoNaoExistemEditoras_DeveRetornarViewComColecaoVazia()
    {
        // Arrange
        editoraServiceMock
            .Setup(service => service.GetAll())
            .Returns(Array.Empty<Editora>());

        // Act
        var resultado = controller.Index();

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editoras = Assert.IsInstanceOfType<IEnumerable<EditoraViewModel>>(
            viewResult.ViewData.Model);

        Assert.IsEmpty(editoras);

        editoraServiceMock.Verify(
            service => service.GetAll(),
            Times.Once);
    }

    [TestMethod]
    public void Details_QuandoEditoraExiste_DeveRetornarViewComEditora()
    {
        // Act
        var resultado = controller.Details(1);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editora = Assert.IsInstanceOfType<EditoraViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(1u, editora.Id);
        Assert.AreEqual("Companhia das Letras", editora.Nome);
        Assert.AreEqual("Rua das Flores", editora.Rua);
        Assert.AreEqual("Centro", editora.Bairro);
        Assert.AreEqual("100", editora.Numero);
        Assert.AreEqual("12345678", editora.Cep);
        Assert.AreEqual("São Paulo", editora.Cidade);
        Assert.AreEqual("SP", editora.Estado);

        editoraServiceMock.Verify(
            service => service.Get(1),
            Times.Once);
    }

    [TestMethod]
    public void Details_QuandoEditoraNaoExiste_DeveRetornarViewComModeloVazio()
    {
        // Act
        var resultado = controller.Details(999);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editora = Assert.IsInstanceOfType<EditoraViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, editora.Id);
        Assert.IsTrue(string.IsNullOrEmpty(editora.Nome));

        editoraServiceMock.Verify(
            service => service.Get(999),
            Times.Once);
    }

    [TestMethod]
    public void Create_QuandoRequisicaoGet_DeveRetornarViewSemModelo()
    {
        // Act
        var resultado = controller.Create();

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);

        Assert.IsNull(viewResult.ViewData.Model);
    }

    [TestMethod]
    public void Create_QuandoModeloValido_DeveCriarEditoraERedirecionarParaIndex()
    {
        // Arrange
        var modelo = CriarModeloDeNovaEditora();
        Editora? editoraCriada = null;

        editoraServiceMock
            .Setup(service => service.Create(It.IsAny<Editora>()))
            .Callback<Editora>(editora => editoraCriada = editora);

        // Act
        var resultado = controller.Create(modelo);

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        Assert.IsNotNull(editoraCriada);
        Assert.AreEqual(modelo.Id, editoraCriada.Id);
        Assert.AreEqual(modelo.Nome, editoraCriada.Nome);
        Assert.AreEqual(modelo.Rua, editoraCriada.Rua);
        Assert.AreEqual(modelo.Bairro, editoraCriada.Bairro);
        Assert.AreEqual(modelo.Numero, editoraCriada.Numero);
        Assert.AreEqual(modelo.Cep, editoraCriada.Cep);
        Assert.AreEqual(modelo.Cidade, editoraCriada.Cidade);
        Assert.AreEqual(modelo.Estado, editoraCriada.Estado);

        editoraServiceMock.Verify(
            service => service.Create(It.IsAny<Editora>()),
            Times.Once);
    }

    [TestMethod]
    public void Create_QuandoModeloInvalido_NaoDeveCriarEditora()
    {
        // Arrange
        controller.ModelState.AddModelError(
            nameof(EditoraViewModel.Nome),
            "O nome é obrigatório.");

        // Act
        var resultado = controller.Create(CriarModeloDeNovaEditora());

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        editoraServiceMock.Verify(
            service => service.Create(It.IsAny<Editora>()),
            Times.Never);
    }

    [TestMethod]
    public void Edit_QuandoRequisicaoGetEEditoraExiste_DeveRetornarViewComEditora()
    {
        // Act
        var resultado = controller.Edit(1);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editora = Assert.IsInstanceOfType<EditoraViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(1u, editora.Id);
        Assert.AreEqual("Companhia das Letras", editora.Nome);
        Assert.AreEqual("São Paulo", editora.Cidade);
        Assert.AreEqual("SP", editora.Estado);

        editoraServiceMock.Verify(
            service => service.Get(1),
            Times.Once);
    }

    [TestMethod]
    public void Edit_QuandoRequisicaoGetEEditoraNaoExiste_DeveRetornarViewComModeloVazio()
    {
        // Act
        var resultado = controller.Edit(999);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editora = Assert.IsInstanceOfType<EditoraViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, editora.Id);
        Assert.IsTrue(string.IsNullOrEmpty(editora.Nome));

        editoraServiceMock.Verify(
            service => service.Get(999),
            Times.Once);
    }

    [TestMethod]
    public void Edit_QuandoModeloValido_DeveAtualizarEditoraERedirecionarParaIndex()
    {
        // Arrange
        var modelo = CriarModeloDeEditoraExistente();
        Editora? editoraEditada = null;

        editoraServiceMock
            .Setup(service => service.Edit(It.IsAny<Editora>()))
            .Callback<Editora>(editora => editoraEditada = editora);

        // Act
        var resultado = controller.Edit(modelo);

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        Assert.IsNotNull(editoraEditada);
        Assert.AreEqual(modelo.Id, editoraEditada.Id);
        Assert.AreEqual(modelo.Nome, editoraEditada.Nome);
        Assert.AreEqual(modelo.Rua, editoraEditada.Rua);
        Assert.AreEqual(modelo.Bairro, editoraEditada.Bairro);
        Assert.AreEqual(modelo.Numero, editoraEditada.Numero);
        Assert.AreEqual(modelo.Cep, editoraEditada.Cep);
        Assert.AreEqual(modelo.Cidade, editoraEditada.Cidade);
        Assert.AreEqual(modelo.Estado, editoraEditada.Estado);

        editoraServiceMock.Verify(
            service => service.Edit(It.IsAny<Editora>()),
            Times.Once);
    }

    [TestMethod]
    public void Edit_QuandoModeloInvalido_NaoDeveAtualizarEditora()
    {
        // Arrange
        controller.ModelState.AddModelError(
            nameof(EditoraViewModel.Nome),
            "O nome é obrigatório.");

        // Act
        var resultado = controller.Edit(CriarModeloDeEditoraExistente());

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        editoraServiceMock.Verify(
            service => service.Edit(It.IsAny<Editora>()),
            Times.Never);
    }

    [TestMethod]
    public void Delete_QuandoRequisicaoGetEEditoraExiste_DeveRetornarViewComEditora()
    {
        // Act
        var resultado = controller.Delete(1);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editora = Assert.IsInstanceOfType<EditoraViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(1u, editora.Id);
        Assert.AreEqual("Companhia das Letras", editora.Nome);

        editoraServiceMock.Verify(
            service => service.Get(1),
            Times.Once);
    }

    [TestMethod]
    public void Delete_QuandoRequisicaoGetEEditoraNaoExiste_DeveRetornarViewComModeloVazio()
    {
        // Act
        var resultado = controller.Delete(999);

        // Assert
        var viewResult = Assert.IsInstanceOfType<ViewResult>(resultado);
        var editora = Assert.IsInstanceOfType<EditoraViewModel>(
            viewResult.ViewData.Model);

        Assert.AreEqual(0u, editora.Id);
        Assert.IsTrue(string.IsNullOrEmpty(editora.Nome));

        editoraServiceMock.Verify(
            service => service.Get(999),
            Times.Once);
    }

    [TestMethod]
    public void Delete_QuandoRequisicaoPost_DeveExcluirEditoraERedirecionarParaIndex()
    {
        // Arrange
        var modelo = CriarModeloDeEditoraExistente();

        // Act
        var resultado = controller.Delete(modelo);

        // Assert
        VerificarRedirecionamentoParaIndex(resultado);

        editoraServiceMock.Verify(
            service => service.Delete(modelo.Id),
            Times.Once);
    }

    private static void VerificarRedirecionamentoParaIndex(ActionResult resultado)
    {
        var redirectResult =
            Assert.IsInstanceOfType<RedirectToActionResult>(resultado);

        Assert.IsNull(redirectResult.ControllerName);
        Assert.AreEqual(
            nameof(EditoraController.Index),
            redirectResult.ActionName);
    }

    private static EditoraViewModel CriarModeloDeNovaEditora()
    {
        return new EditoraViewModel
        {
            Id = 4,
            Nome = "Editora Horizonte",
            Rua = "Rua Nova",
            Bairro = "Jardins",
            Numero = "200",
            Cep = "87654321",
            Cidade = "Rio de Janeiro",
            Estado = "RJ"
        };
    }

    private static EditoraViewModel CriarModeloDeEditoraExistente()
    {
        return new EditoraViewModel
        {
            Id = 2,
            Nome = "Editora Atualizada",
            Rua = "Avenida Central",
            Bairro = "Botafogo",
            Numero = "300",
            Cep = "22222222",
            Cidade = "Rio de Janeiro",
            Estado = "RJ"
        };
    }

    private static Editora ObterEditoraAlvo()
    {
        return new Editora
        {
            Id = 1,
            Nome = "Companhia das Letras",
            Rua = "Rua das Flores",
            Bairro = "Centro",
            Numero = "100",
            Cep = "12345678",
            Cidade = "São Paulo",
            Estado = "SP"
        };
    }

    private static IEnumerable<Editora> ObterEditorasDeTeste()
    {
        return
        [
            ObterEditoraAlvo(),

            new Editora
            {
                Id = 2,
                Nome = "Editora Moderna",
                Rua = "Avenida Brasil",
                Bairro = "Botafogo",
                Numero = "250",
                Cep = "22222222",
                Cidade = "Rio de Janeiro",
                Estado = "RJ"
            },

            new Editora
            {
                Id = 3,
                Nome = "Editora Saraiva",
                Rua = "Rua dos Livros",
                Bairro = "Centro",
                Numero = "50",
                Cep = "30123456",
                Cidade = "Belo Horizonte",
                Estado = "MG"
            }
        ];
    }
}