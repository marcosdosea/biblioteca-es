using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace Service
{
    public class AutorService : IAutorService
    {
        private readonly BibliotecaContext context;

        public AutorService(BibliotecaContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Cria um novo autor no banco de dados e retorna o id do autor criado.
        /// </summary>
        /// <param name="autor"> O autor a ser criado. </param>
        /// <returns> O id do autor criado. </returns>
        public uint Create(Autor autor)
        {
            context.Add(autor);
            context.SaveChanges();
            return autor.Id;
        }

        /// <summary>
        /// Exclui um autor do banco de dados com base no id fornecido. Se o autor não for encontrado, nenhuma ação será realizada.
        /// </summary>
        /// <param name="id"> O id do autor a ser excluído. </param>
        public void Delete(uint id)
        {
            var autor = context.Autors.Find(id);
            if (autor != null)
            {
                context.Remove(autor);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Atualiza as informações de um autor existente no banco de dados. Se o autor não for encontrado, nenhuma ação será realizada.    
        /// </summary>
        /// <param name="autor"> O autor a ser atualizado. </param>
        public void Edit(Autor autor)
        {
            context.Update(autor);
            context.SaveChanges();
        }

        /// <summary>
        /// Obtém um autor pelo id.
        /// </summary>
        /// <param name="id">id do autor</param>
        /// <returns></returns>
        public Autor? Get(uint id)
        {
            return context.Autors.Find(id);
        }

        /// <summary>
        /// Recupera todos os autores do banco de dados.
        /// </summary>
        /// <returns>uma coleção de autores</returns>
        public IEnumerable<Autor> GetAll()
        {
            // usando linq
            var query = from autor in context.Autors
                        select autor;
            return query.AsNoTracking();
            
            //usando query builder methods
            //return context.Autors.AsNoTracking();
        }

        public IEnumerable<Autor> GetByNome(string nome)
        {
            var query = from autor in context.Autors
                        where autor.Nome.StartsWith(nome)
                        select autor;   
            return query.AsNoTracking();

            //return context.Autors.Where(a => a.Nome.StartsWith(nome)).AsNoTracking();
        }

        public IEnumerable<Autor> GetTopAutores(int top)
        {
            var query = from autor in context.Autors
                        select autor;
            return query.Take(top).AsNoTracking();

            //return context.Autors.Take(top).AsNoTracking();
        }

        public int Count()
        {
            var query = from autor in context.Autors
                        select autor;
            return query.Count();

            //return context.Autors.Count();
        }
    }
}
