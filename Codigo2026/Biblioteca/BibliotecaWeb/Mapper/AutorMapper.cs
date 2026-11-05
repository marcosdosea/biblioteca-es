using BibliotecaWeb.Models;
using Core;
using Mapster;

namespace BibliotecaWeb.Mapper
{
    public class AutorMapper
    {
        public static AutorViewModel ToViewModel(Autor autor)
        {
            return autor.Adapt<AutorViewModel>();
        }

        public static Autor ToEntity(AutorViewModel autorViewModel)
        {
            return autorViewModel.Adapt<Autor>();
        }

        public static IEnumerable<AutorViewModel> ToViewModel(IEnumerable<Autor> autores)
        {
            return autores.Adapt<IEnumerable<AutorViewModel>>();
        }

        public static IEnumerable<Autor> ToEntity(IEnumerable<AutorViewModel> autoresViewModel)
        {
            return autoresViewModel.Adapt<IEnumerable<Autor>>();
        }
    }
}
