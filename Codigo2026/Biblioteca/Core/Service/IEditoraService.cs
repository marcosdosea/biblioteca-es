using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Service
{
    public interface IEditoraService
    {
        uint Create(Editora editora);
        void Edit(Editora editora);
        void Delete(uint id);
        Editora? Get(uint id);
        IEnumerable<Editora> GetAll();
        IEnumerable<Editora> GetByNome(string nome);
    }
}
