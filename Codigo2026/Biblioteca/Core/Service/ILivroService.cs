using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Service
{
    public interface ILivroService
    {
        uint Create(Livro livro);
        void Edit(Livro livro);
        void Delete(uint id);
        Livro? Get(uint id);
        IEnumerable<Livro> GetAll();
        IEnumerable<Livro> GetByNome(string nome);
        IEnumerable<Livro> GetByAutor(uint autorId);
        IEnumerable<Livro> GetByEditora(uint editoraId);
    }
}
