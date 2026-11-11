using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service.Tests;

[TestClass]
public class EditoraServiceTests
{
    private BibliotecaContext context = null!;
    private IEditoraService serviceEditora = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var nomeBanco = $"Biblioteca_{Guid.NewGuid()}";

        var opcoes = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseInMemoryDatabase(nomeBanco)
            .Options;

        context = new BibliotecaContext(opcoes);

        context.Editoras.AddRange(
            new Editora
            {
                Id = 1,
                Nome = "Companhia das Letras",
                Rua = "Rua das Flores",
                Bairro = "Centro",
                Numero = "100",
                Cep = "12345678",
                Cidade = "São Paulo",
                Estado = "SP"
            },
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
            });

        context.SaveChanges();

        serviceEditora = new EditoraService(context);
    }

    [TestCleanup]
    public void Finalizar()
    {
        context.Dispose();
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveRetornarIdDaEditoraCriada()
    {
        // Arrange
        var editora = CriarNovaEditora();

        // Act
        var idRetornado = serviceEditora.Create(editora);

        // Assert
        Assert.AreEqual(4u, idRetornado);
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveArmazenarEditora()
    {
        // Arrange
        var editoraEsperada = CriarNovaEditora();

        // Act
        serviceEditora.Create(editoraEsperada);

        // Assert
        var editoraCriada = serviceEditora.Get(editoraEsperada.Id);

        Assert.IsNotNull(editoraCriada);
        Assert.AreEqual(editoraEsperada.Id, editoraCriada.Id);
        Assert.AreEqual(editoraEsperada.Nome, editoraCriada.Nome);
        Assert.AreEqual(editoraEsperada.Rua, editoraCriada.Rua);
        Assert.AreEqual(editoraEsperada.Bairro, editoraCriada.Bairro);
        Assert.AreEqual(editoraEsperada.Numero, editoraCriada.Numero);
        Assert.AreEqual(editoraEsperada.Cep, editoraCriada.Cep);
        Assert.AreEqual(editoraEsperada.Cidade, editoraCriada.Cidade);
        Assert.AreEqual(editoraEsperada.Estado, editoraCriada.Estado);
    }

    [TestMethod]
    public void Delete_QuandoEditoraExiste_DeveRemoverEditora()
    {
        // Act
        serviceEditora.Delete(2);

        // Assert
        var editoraExcluida = serviceEditora.Get(2);
        var editorasRestantes = serviceEditora.GetAll().ToList();

        Assert.IsNull(editoraExcluida);
        Assert.HasCount(2, editorasRestantes);
        Assert.IsFalse(editorasRestantes.Any(editora => editora.Id == 2));
    }

    [TestMethod]
    public void Delete_QuandoEditoraNaoExiste_NaoDeveAlterarOsDados()
    {
        // Arrange
        var editorasIniciais = serviceEditora.GetAll().ToList();

        // Act
        serviceEditora.Delete(999);

        // Assert
        var editorasFinais = serviceEditora.GetAll().ToList();

        Assert.HasCount(editorasIniciais.Count, editorasFinais);

        CollectionAssert.AreEquivalent(
            editorasIniciais.Select(editora => editora.Id).ToList(),
            editorasFinais.Select(editora => editora.Id).ToList());
    }

    [TestMethod]
    public void Edit_QuandoEditoraExiste_DeveAtualizarSeusDados()
    {
        // Arrange
        var editora = serviceEditora.Get(3);

        Assert.IsNotNull(editora);

        editora!.Nome = "Editora Atualizada";
        editora.Rua = "Rua Nova";
        editora.Bairro = "Funcionários";
        editora.Numero = "400";
        editora.Cep = "30140000";
        editora.Cidade = "Belo Horizonte";
        editora.Estado = "MG";

        // Act
        serviceEditora.Edit(editora);

        // Assert
        var editoraAtualizada = serviceEditora.Get(3);

        Assert.IsNotNull(editoraAtualizada);
        Assert.AreEqual("Editora Atualizada", editoraAtualizada.Nome);
        Assert.AreEqual("Rua Nova", editoraAtualizada.Rua);
        Assert.AreEqual("Funcionários", editoraAtualizada.Bairro);
        Assert.AreEqual("400", editoraAtualizada.Numero);
        Assert.AreEqual("30140000", editoraAtualizada.Cep);
        Assert.AreEqual("Belo Horizonte", editoraAtualizada.Cidade);
        Assert.AreEqual("MG", editoraAtualizada.Estado);
    }

    [TestMethod]
    public void Get_QuandoIdExiste_DeveRetornarEditoraCorrespondente()
    {
        // Act
        var editora = serviceEditora.Get(1);

        // Assert
        Assert.IsNotNull(editora);
        Assert.AreEqual(1u, editora.Id);
        Assert.AreEqual("Companhia das Letras", editora.Nome);
        Assert.AreEqual("Rua das Flores", editora.Rua);
        Assert.AreEqual("Centro", editora.Bairro);
        Assert.AreEqual("São Paulo", editora.Cidade);
        Assert.AreEqual("SP", editora.Estado);
    }

    [TestMethod]
    public void Get_QuandoIdNaoExiste_DeveRetornarNulo()
    {
        // Act
        var editora = serviceEditora.Get(999);

        // Assert
        Assert.IsNull(editora);
    }

    [TestMethod]
    public void GetAll_QuandoExistemEditoras_DeveRetornarTodasAsEditoras()
    {
        // Act
        var editoras = serviceEditora.GetAll().ToList();

        // Assert
        Assert.IsNotNull(editoras);
        Assert.HasCount(3, editoras);

        CollectionAssert.AreEquivalent(
            new uint[] { 1, 2, 3 },
            editoras.Select(editora => editora.Id).ToList());
    }

    [TestMethod]
    public void GetAll_QuandoNaoHaEditoras_DeveRetornarColecaoVazia()
    {
        // Arrange
        context.Editoras.RemoveRange(context.Editoras);
        context.SaveChanges();

        // Act
        var editoras = serviceEditora.GetAll().ToList();

        // Assert
        Assert.IsNotNull(editoras);
        Assert.IsEmpty(editoras);
    }

    [TestMethod]
    public void GetByNome_QuandoExisteCorrespondencia_DeveRetornarEditorasCorrespondentes()
    {
        // Act
        var editoras = serviceEditora.GetByNome("Companhia").ToList();

        // Assert
        Assert.HasCount(1, editoras);
        Assert.AreEqual("Companhia das Letras", editoras[0].Nome);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeCorrespondeAoInicio_DeveRetornarTodasAsEditorasCorrespondentes()
    {
        // Arrange
        context.Editoras.Add(new Editora
        {
            Id = 4,
            Nome = "Companhia Editorial",
            Rua = "Rua Nova",
            Bairro = "Centro",
            Numero = "10",
            Cep = "01000000",
            Cidade = "São Paulo",
            Estado = "SP"
        });

        context.SaveChanges();

        // Act
        var editoras = serviceEditora.GetByNome("Companhia").ToList();

        // Assert
        Assert.HasCount(2, editoras);
        Assert.IsTrue(
            editoras.All(editora => editora.Nome.StartsWith("Companhia")));
    }

    [TestMethod]
    public void GetByNome_QuandoNaoExisteCorrespondencia_DeveRetornarColecaoVazia()
    {
        // Act
        var editoras = serviceEditora.GetByNome("Editora Inexistente").ToList();

        // Assert
        Assert.IsNotNull(editoras);
        Assert.IsEmpty(editoras);
    }

    [TestMethod]
    public void GetByNome_QuandoNomeEstaVazio_DeveRetornarTodasAsEditoras()
    {
        // Act
        var editoras = serviceEditora.GetByNome(string.Empty).ToList();

        // Assert
        Assert.HasCount(3, editoras);
    }

    private static Editora CriarNovaEditora()
    {
        return new Editora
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
}