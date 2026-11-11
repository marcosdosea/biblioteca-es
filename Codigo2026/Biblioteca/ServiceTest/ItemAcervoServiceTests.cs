using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service.Tests;

[TestClass]
public class ItemAcervoServiceTests
{
    private BibliotecaContext context = null!;
    private IItemAcervoService serviceItemAcervo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var nomeBanco = $"Biblioteca_{Guid.NewGuid()}";

        var opcoes = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseInMemoryDatabase(nomeBanco)
            .Options;

        context = new BibliotecaContext(opcoes);

        context.Itemacervos.AddRange(
            new Itemacervo
            {
                Id = 1,
                IdLivro = 10,
                IdSituacaoItemAcervo = "D",
                IdDoacao = null,
                DataAquisicao = new DateTime(2024, 1, 15),
                IdBiblioteca = 1
            },
            new Itemacervo
            {
                Id = 2,
                IdLivro = 20,
                IdSituacaoItemAcervo = "E",
                IdDoacao = 5,
                DataAquisicao = new DateTime(2024, 2, 20),
                IdBiblioteca = 1
            },
            new Itemacervo
            {
                Id = 3,
                IdLivro = 30,
                IdSituacaoItemAcervo = "D",
                IdDoacao = null,
                DataAquisicao = new DateTime(2024, 3, 10),
                IdBiblioteca = 2
            });

        context.SaveChanges();

        serviceItemAcervo = new ItemAcervoService(context);
    }

    [TestCleanup]
    public void Finalizar()
    {
        context.Dispose();
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveRetornarIdDoItemCriado()
    {
        // Arrange
        var itemAcervo = new Itemacervo
        {
            Id = 4,
            IdLivro = 40,
            IdSituacaoItemAcervo = "D",
            DataAquisicao = new DateTime(2024, 4, 5),
            IdBiblioteca = 2
        };

        // Act
        var idRetornado = serviceItemAcervo.Create(itemAcervo);

        // Assert
        Assert.AreEqual(4u, idRetornado);
    }

    [TestMethod]
    public void Create_QuandoDadosSaoValidos_DeveArmazenarItem()
    {
        // Arrange
        var itemEsperado = new Itemacervo
        {
            Id = 4,
            IdLivro = 40,
            IdSituacaoItemAcervo = "D",
            IdDoacao = 8,
            DataAquisicao = new DateTime(2024, 4, 5),
            IdBiblioteca = 2
        };

        // Act
        serviceItemAcervo.Create(itemEsperado);

        // Assert
        var itemCriado = serviceItemAcervo.Get(itemEsperado.Id);

        Assert.IsNotNull(itemCriado);
        Assert.AreEqual(itemEsperado.Id, itemCriado.Id);
        Assert.AreEqual(itemEsperado.IdLivro, itemCriado.IdLivro);
        Assert.AreEqual(
            itemEsperado.IdSituacaoItemAcervo,
            itemCriado.IdSituacaoItemAcervo);
        Assert.AreEqual(itemEsperado.IdDoacao, itemCriado.IdDoacao);
        Assert.AreEqual(itemEsperado.DataAquisicao, itemCriado.DataAquisicao);
        Assert.AreEqual(itemEsperado.IdBiblioteca, itemCriado.IdBiblioteca);
    }

    [TestMethod]
    public void Delete_QuandoItemExiste_DeveRemoverItem()
    {
        // Act
        serviceItemAcervo.Delete(2);

        // Assert
        var itemExcluido = serviceItemAcervo.Get(2);
        var itensRestantes = serviceItemAcervo.GetAll().ToList();

        Assert.IsNull(itemExcluido);
        Assert.HasCount(2, itensRestantes);
        Assert.IsFalse(itensRestantes.Any(item => item.Id == 2));
    }

    [TestMethod]
    public void Delete_QuandoItemNaoExiste_NaoDeveAlterarOsDados()
    {
        // Arrange
        var itensIniciais = serviceItemAcervo.GetAll().ToList();

        // Act
        serviceItemAcervo.Delete(999);

        // Assert
        var itensFinais = serviceItemAcervo.GetAll().ToList();

        Assert.HasCount(itensIniciais.Count, itensFinais);
        CollectionAssert.AreEquivalent(
            itensIniciais.Select(item => item.Id).ToList(),
            itensFinais.Select(item => item.Id).ToList());
    }

    [TestMethod]
    public void Edit_QuandoItemExiste_DeveAtualizarSeusDados()
    {
        // Arrange
        var item = serviceItemAcervo.Get(3);

        Assert.IsNotNull(item);

        item!.IdLivro = 35;
        item.IdSituacaoItemAcervo = "E";
        item.IdDoacao = 12;
        item.DataAquisicao = new DateTime(2025, 5, 20);
        item.IdBiblioteca = 3;

        // Act
        serviceItemAcervo.Edit(item);

        // Assert
        var itemAtualizado = serviceItemAcervo.Get(3);

        Assert.IsNotNull(itemAtualizado);
        Assert.AreEqual(35u, itemAtualizado.IdLivro);
        Assert.AreEqual(
            "E",
            itemAtualizado.IdSituacaoItemAcervo);
        Assert.AreEqual(12u, itemAtualizado.IdDoacao);
        Assert.AreEqual(
            new DateTime(2025, 5, 20),
            itemAtualizado.DataAquisicao);
        Assert.AreEqual(3u, itemAtualizado.IdBiblioteca);
    }

    [TestMethod]
    public void Get_QuandoIdExiste_DeveRetornarItemCorrespondente()
    {
        // Act
        var item = serviceItemAcervo.Get(1);

        // Assert
        Assert.IsNotNull(item);
        Assert.AreEqual(1u, item.Id);
        Assert.AreEqual(10u, item.IdLivro);
        Assert.AreEqual("D", item.IdSituacaoItemAcervo);
        Assert.IsNull(item.IdDoacao);
        Assert.AreEqual(
            new DateTime(2024, 1, 15),
            item.DataAquisicao);
        Assert.AreEqual(1u, item.IdBiblioteca);
    }

    [TestMethod]
    public void Get_QuandoIdNaoExiste_DeveRetornarNulo()
    {
        // Act
        var item = serviceItemAcervo.Get(999);

        // Assert
        Assert.IsNull(item);
    }

    [TestMethod]
    public void GetAll_QuandoExistemItens_DeveRetornarTodosOsItens()
    {
        // Act
        var itens = serviceItemAcervo.GetAll().ToList();

        // Assert
        Assert.IsNotNull(itens);
        Assert.HasCount(3, itens);

        CollectionAssert.AreEquivalent(
            new uint[] { 1, 2, 3 },
            itens.Select(item => item.Id).ToList());
    }

    [TestMethod]
    public void GetAll_QuandoNaoHaItens_DeveRetornarColecaoVazia()
    {
        // Arrange
        context.Itemacervos.RemoveRange(context.Itemacervos);
        context.SaveChanges();

        // Act
        var itens = serviceItemAcervo.GetAll().ToList();

        // Assert
        Assert.IsNotNull(itens);
        Assert.IsEmpty(itens);
    }
}