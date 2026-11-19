using BibliotecaAPI.Models;
using Core;
using Mapster;

namespace BibliotecaAPI.Mapper
{
    public class LivroMapper
    {
        public static LivroViewModel ToViewModel(Livro livro)
        {
            return livro.Adapt<LivroViewModel>();
        }

        public static Livro ToEntity(LivroViewModel livroViewModel)
        {
            return livroViewModel.Adapt<Livro>();
        }

        public static IEnumerable<LivroViewModel> ToViewModel(IEnumerable<Livro> livros)
        {
            return livros.Adapt<IEnumerable<LivroViewModel>>();
        }

        public static IEnumerable<Livro> ToEntity(IEnumerable<LivroViewModel> livrosViewModel)
        {
            return livrosViewModel.Adapt<IEnumerable<Livro>>();
        }
    }
}