using BibliotecaWeb.Mapper;
using BibliotecaWeb.Models;
using Core;
using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BibliotecaWeb.Controllers
{
    public class LivroController : Controller
    {
        private readonly ILivroService livroService;
        private readonly IEditoraService editoraService;
        private readonly IAutorService autorService;

        public LivroController(ILivroService livroService, 
            IEditoraService editoraService, IAutorService autorService)
        {
            this.livroService = livroService;
            this.editoraService = editoraService;
            this.autorService = autorService;
        }

        // GET: LivroController
        public ActionResult Index()
        {
            var livros = livroService.GetAll();
            var livrosViewModel = LivroMapper.ToViewModel(livros);
            return View(livrosViewModel);
        }

        // GET: LivroController/Details/5
        public ActionResult Details(uint id)
        {
            var livro = livroService.Get(id);
            var livroViewModel = livro != null
                ? LivroMapper.ToViewModel(livro)
                : new LivroViewModel();

            return View(livroViewModel);
        }

        // GET: LivroController/Create
        public ActionResult Create()
        {
            LivroViewModel livroViewModel = new();

            IEnumerable<Autor> listaAutores = autorService.GetAll();
            IEnumerable<Editora> listaEditoras = editoraService.GetAll();

            livroViewModel.ListaEditoras = 
                new SelectList(listaEditoras, "Id", "Nome", null);
            livroViewModel.ListaAutores = 
                new SelectList(listaAutores, "Id", "Nome", null);
            return View(livroViewModel);
        }

        // POST: LivroController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LivroViewModel livroViewModel)
        {
            if (ModelState.IsValid)
            {
                var livro = LivroMapper.ToEntity(livroViewModel);
                livroService.Create(livro);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: LivroController/Edit/5
        public ActionResult Edit(uint id)
        {
            var livro = livroService.Get(id);
            var livroViewModel = livro != null
                ? LivroMapper.ToViewModel(livro)
                : new LivroViewModel();
            IEnumerable<Autor> listaAutores = autorService.GetAll();
            IEnumerable<Editora> listaEditoras = editoraService.GetAll();

            livroViewModel.ListaEditoras = livro != null
                ? new SelectList(listaEditoras, "Id", "Nome", 
                listaEditoras.FirstOrDefault(l => l.Id == livro.Id))
                : new SelectList(listaEditoras, "Id", "Nome", null);
            livroViewModel.ListaAutores =
                new SelectList(listaAutores, "Id", "Nome", null);
            return View(livroViewModel);
        }

        // POST: LivroController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LivroViewModel livroViewModel)
        {
            if (ModelState.IsValid)
            {
                var livro = LivroMapper.ToEntity(livroViewModel);
                livroService.Edit(livro);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: LivroController/Delete/5
        public ActionResult Delete(uint id)
        {
            var livro = livroService.Get(id);
            var livroViewModel = livro != null
                ? LivroMapper.ToViewModel(livro)
                : new LivroViewModel();

            return View(livroViewModel);
        }

        // POST: LivroController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(LivroViewModel livroViewModel)
        {
            livroService.Delete(livroViewModel.Id);
            return RedirectToAction(nameof(Index));
        }
    }
}