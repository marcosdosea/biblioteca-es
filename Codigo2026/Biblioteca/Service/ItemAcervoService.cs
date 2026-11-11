using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    /// <summary>
    /// Serviço para gerenciamento dos itens do acervo da biblioteca.
    /// </summary>
    public class ItemAcervoService : IItemAcervoService
    {
        private readonly BibliotecaContext context;

        public ItemAcervoService(BibliotecaContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Cadastra um item no acervo.
        /// </summary>
        /// <param name="itemAcervo">Item do acervo que será cadastrado.</param>
        /// <returns>Identificador do item cadastrado.</returns>
        public uint Create(Itemacervo itemAcervo)
        {
            context.Add(itemAcervo);
            context.SaveChanges();
            return itemAcervo.Id;
        }

        /// <summary>
        /// Remove um item do acervo.
        /// </summary>
        /// <param name="id">Identificador do item que será removido.</param>
        public void Delete(uint id)
        {
            var itemAcervo = context.Itemacervos.Find(id);

            if (itemAcervo != null)
            {
                context.Remove(itemAcervo);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Atualiza os dados de um item do acervo.
        /// </summary>
        /// <param name="itemAcervo">Item do acervo com os dados atualizados.</param>
        public void Edit(Itemacervo itemAcervo)
        {
            context.Update(itemAcervo);
            context.SaveChanges();
        }

        /// <summary>
        /// Obtém um item do acervo pelo identificador.
        /// </summary>
        /// <param name="id">Identificador do item que será consultado.</param>
        /// <returns>
        /// O item do acervo encontrado ou <see langword="null"/> caso não exista.
        /// </returns>
        public Itemacervo? Get(uint id)
        {
            return context.Itemacervos.Find(id);
        }

        /// <summary>
        /// Obtém todos os itens cadastrados no acervo.
        /// </summary>
        /// <returns>Uma coleção de itens do acervo.</returns>
        public IEnumerable<Itemacervo> GetAll()
        {
            return context.Itemacervos.AsNoTracking();
        }
    }
}
