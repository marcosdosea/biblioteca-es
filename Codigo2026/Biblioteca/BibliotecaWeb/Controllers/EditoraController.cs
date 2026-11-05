using BibliotecaWeb.Mapper;
using BibliotecaWeb.Models;
using Core.Service;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    public class EditoraController : Controller
    {
        private readonly IEditoraService editoraService;

        public EditoraController(IEditoraService editoraService)
        {
            this.editoraService = editoraService;
        }

        // GET: EditoraController
        public ActionResult Index()
        {
            var editoras = editoraService.GetAll();
            var editorasViewModel = EditoraMapper.ToViewModel(editoras);
            return View(editorasViewModel);
        }

        // GET: EditoraController/Details/5
        public ActionResult Details(uint id)
        {
            var editora = editoraService.Get(id);
            var editoraViewModel = editora != null ? EditoraMapper.ToViewModel(editora) : new EditoraViewModel();
            return View(editoraViewModel);
        }

        // GET: EditoraController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: EditoraController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EditoraViewModel editoraViewModel)
        {
            if (ModelState.IsValid)
            {
                var editora = EditoraMapper.ToEntity(editoraViewModel);
                editoraService.Create(editora);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: EditoraController/Edit/5
        public ActionResult Edit(uint id)
        {
            var editora = editoraService.Get(id);
            var editoraViewModel = editora != null ? EditoraMapper.ToViewModel(editora) : new EditoraViewModel();
            return View(editoraViewModel);
        }

        // POST: EditoraController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EditoraViewModel editoraViewModel)
        {
            if (ModelState.IsValid)
            {
                var editora = EditoraMapper.ToEntity(editoraViewModel);
                editoraService.Edit(editora);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: EditoraController/Delete/5
        public ActionResult Delete(uint id)
        {
            var editora = editoraService.Get(id);
            var editoraViewModel = editora != null ? EditoraMapper.ToViewModel(editora) : new EditoraViewModel();
            return View(editoraViewModel);
        }

        // POST: EditoraController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(EditoraViewModel editoraViewModel)
        {
            editoraService.Delete(editoraViewModel.Id);
            return RedirectToAction(nameof(Index));
        }
    }
}
