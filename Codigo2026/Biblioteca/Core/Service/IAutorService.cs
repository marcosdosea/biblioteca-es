using Core.Datatables;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Service
{
    public interface IAutorService
    {
        uint Create(Autor autor);
        void Edit(Autor autor);
        void Delete(uint id);
        Autor? Get(uint id);
        IEnumerable<Autor> GetAll();
        IEnumerable<Autor> GetByNome(string nome);
        DatatableResponse<Autor> GetDataPage(DatatableRequest request);

    }
}
