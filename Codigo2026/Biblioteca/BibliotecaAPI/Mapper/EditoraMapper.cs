using BibliotecaAPI.Models;
using Core;
using Mapster;

namespace BibliotecaAPI.Mapper
{
    public class EditoraMapper
    {
        public static EditoraViewModel ToViewModel(Editora editora)
        {
            return editora.Adapt<EditoraViewModel>();
        }

        public static Editora ToEntity(EditoraViewModel editoraViewModel)
        {
            return editoraViewModel.Adapt<Editora>();
        }

        public static IEnumerable<EditoraViewModel> ToViewModel(IEnumerable<Editora> editoras)
        {
            return editoras.Adapt<IEnumerable<EditoraViewModel>>();
        }

        public static IEnumerable<Editora> ToEntity(IEnumerable<EditoraViewModel> editorasViewModel)
        {
            return editorasViewModel.Adapt<IEnumerable<Editora>>();
        }
    }
}
