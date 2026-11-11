using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Service
{
    public interface IItemAcervoService
    {
        uint Create(Itemacervo itemAcervo);
        void Delete(uint id);
        void Edit(Itemacervo itemAcervo);
        Itemacervo? Get(uint id);
        IEnumerable<Itemacervo> GetAll();    
    }
}
