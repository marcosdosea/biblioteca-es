using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class LivroService : ILivroService
    {
        private readonly BibliotecaContext context;

        public LivroService(BibliotecaContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Cria um novo livro no banco de dados.
        /// </summary>
        /// <param name="livro"> dados do livro </param>
        /// <returns>id do livro criado</returns>
        /// <exception cref="NotImplementedException"></exception>
        public uint Create(Livro livro)
        {
            context.Add(livro);
            context.SaveChanges();
            return livro.Id;
        }

        /// <summary>
        /// Remove um livro do banco de dados pelo seu id.
        /// </summary>
        /// <param name="id">id do livro a ser removido</param>
        public void Delete(uint id)
        {
            var livro = context.Livros.Find(id);
            if (livro != null)
            {
                context.Remove(livro);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// edita os dados de um livro existente no banco de dados.
        /// </summary>
        /// <param name="livro">dados do livro a ser editado</param>
        public void Edit(Livro livro)
        {
            context.Update(livro);
            context.SaveChanges();
        }

        /// <summary>
        /// Obtém os dados de um livro pelo seu id.
        /// </summary>
        /// <param name="id">id do livro</param>
        /// <returns>dados do livro ou null se não encontrado</returns>
        public Livro? Get(uint id)
        {
            return context.Livros.Find(id);
        }

        /// <summary>
        /// Obtém os dados de todos os livros do banco de dados.
        /// </summary>
        /// <returns>enumerable de livros</returns>
        public IEnumerable<Livro> GetAll()
        {
            return context.Livros.AsNoTracking();
        }

        public int GetNumeroItensAcervo(uint idLivro)
        {
           var query = from livro in context.Livros
                       where livro.Id == idLivro
                       select livro.Itemacervos.Count();
            return query.FirstOrDefault();
        }

        public IEnumerable<Livro> GetByAutor(uint autorId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Livro> GetByEditora(uint editoraId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Livro> GetNyNomeEditora(string nome)
        {
            var query = from livro in context.Livros
                        where livro.IdEditoraNavigation.Nome.Contains(nome)
                        select livro;
            return query.AsNoTracking();
            //return context.Livros.Where(l => l.IdEditoraNavigation.Nome.StartsWith(nome)).AsNoTracking();
        }

        public IEnumerable<Livro> GetByNome(string nome)
        {
            //var query = from livro in context.Livros
            //            where livro.Nome.StartsWith(nome)
            //            orderby livro.Nome
            //            select livro;
            //return query.AsNoTracking();

            return context.Livros.
                Where(l => l.Nome.StartsWith(nome)).
                OrderBy(l => l.Nome).
                AsNoTracking();
        }



    }
}
