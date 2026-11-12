using BibliotecaWeb.Mapper;
using BibliotecaWeb.Models;
using Core.Datatables;
using Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    public class AutorController : Controller
    {
        private readonly IAutorService autorService;

        public AutorController(IAutorService autorService)
        {
            this.autorService = autorService;
        }

        // GET: AutorController
        public ActionResult Index()
        {
            var autores = autorService.GetAll();
            var autoresViewModel = AutorMapper.ToViewModel(autores);
            return View(autoresViewModel);
        }
        
        [HttpPost]
        public IActionResult GetDataPage(DatatableRequest request)
        {
            var response = autorService.GetDataPage(request);
            return Json(response);
        }

        // GET: AutorController/Details/5
        public ActionResult Details(uint id)
        {
            var autor = autorService.Get(id);
            var autorViewModel = autor != null ? AutorMapper.ToViewModel(autor) : new AutorViewModel();
            return View(autorViewModel);
        }

        // GET: AutorController/Create
        public ActionResult Create()
        {
            var autorViewModel = new AutorViewModel();
            autorViewModel.DataNascimento = DateTime.Now;
            return View(autorViewModel);
        }

        // POST: AutorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AutorViewModel autorViewModel)
        {
            if (ModelState.IsValid)
            {
                var autor = AutorMapper.ToEntity(autorViewModel);
                autorService.Create(autor);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: AutorController/Edit/5
        public ActionResult Edit(uint id)
        {
            var autor = autorService.Get(id);
            var autorViewModel = autor != null ? AutorMapper.ToViewModel(autor) : new AutorViewModel();
            return View(autorViewModel);
        }

        // POST: AutorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AutorViewModel autorViewModel)
        {
            if (ModelState.IsValid)
            {
                var autor = AutorMapper.ToEntity(autorViewModel);
                autorService.Edit(autor);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: AutorController/Delete/5
        public ActionResult Delete(uint id)
        {
            var autor = autorService.Get(id);
            var autorViewModel = autor != null ? AutorMapper.ToViewModel(autor) : new AutorViewModel();
            return View(autorViewModel);
        }

        // POST: AutorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(AutorViewModel autorViewModel)
        {
            autorService.Delete(autorViewModel.Id);
            return RedirectToAction(nameof(Index));
        }
    }
}
