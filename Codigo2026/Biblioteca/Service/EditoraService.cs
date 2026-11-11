using Core;
using Core.DTO;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service
{
    public class EditoraService : IEditoraService
    {
        private readonly BibliotecaContext context;

        public EditoraService(BibliotecaContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Adiciona uma nova editora ao banco de dados e retorna o id da editora criada.
        /// </summary>
        /// <param name="editora">A editora a ser adicionada.</param>
        /// <returns>id da editora criada</returns>
        public uint Create(Editora editora)
        {
            context.Add(editora);
            context.SaveChanges();
            return editora.Id;
        }

        /// <summary>
        /// Exclui uma editora do banco de dados com base no id fornecido.
        /// </summary>
        /// <param name="id">O id da editora a ser excluída.</param>    
        public void Delete(uint id)
        {
            var editora = context.Editoras.Find(id);
            if (editora != null)
            {
                context.Remove(editora);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Atualiza as informações de uma editora existente no banco de dados. Se a editora não for encontrada, nenhuma ação será realizada.
        /// </summary>
        /// <param name="editora">A editora a ser atualizada.</param>
        public void Edit(Editora editora)
        {
            context.Update(editora);
            context.SaveChanges();
        }

        /// <summary>
        /// Recupera uma editora pelo id. Se a editora não for encontrada, retorna null.
        /// </summary>
        /// <param name="id">O id da editora a ser recuperada.</param>
        /// <returns>A editora encontrada ou null se não for encontrada.</returns>
        public Editora? Get(uint id)
        {
            return context.Editoras.Find(id);
        }

        /// <summary>
        /// Recupera todas as editoras do banco de dados.
        /// </summary>
        /// <returns>coleção de editoras</returns>
        public IEnumerable<Editora> GetAll()
        {
            return context.Editoras.AsNoTracking();
        }

        public IEnumerable<Editora> GetByNome(string nome)
        {
            return context.Editoras
                               .Where(editora => editora.Nome.Contains(nome))
                               .AsNoTracking();
        }


        public IEnumerable<Editora> GetContainsEditoradeSPeRJ()
        {
            var query = from editora in context.Editoras
                        where editora.Nome.Contains("Editora")
                        && (editora.Estado.Equals("SP") || 
                        editora.Estado.Equals("RJ"))
                        select editora;
            return query.AsNoTracking();


            //return context.Editoras
            //                   .Where(editora => editora.Nome.Contains("Editora")
            //                   && (editora.Estado.Equals("SP") || editora.Estado.Equals("RJ")))
            //                   .AsNoTracking();
        }



        public IEnumerable<EditoraDTO> GetEditoras()
        {
            var query = from editora in context.Editoras
                        select new EditoraDTO
                        {
                            Nome = editora.Nome,
                            Cep = editora.Cep
                        };
            return query.AsNoTracking();
        }
    }
}
