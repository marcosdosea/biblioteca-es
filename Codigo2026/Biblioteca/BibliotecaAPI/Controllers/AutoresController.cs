using BibliotecaAPI.Mapper;
using BibliotecaAPI.Models;
using Core.Service;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BibliotecaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorService autorService;

        public AutoresController(IAutorService autorService)
        {
            this.autorService = autorService;
        }


        // GET: api/<AutoresController>
        [HttpGet]
        public ActionResult Get()
        {
            var autores = autorService.GetAll();
            if (autores == null || !autores.Any())
            {
                return NotFound("Nenhum autor encontrado.");
            }
            return Ok(autores);
        }

        // GET api/<AutoresController>/5
        [HttpGet("{id}")]
        public ActionResult Get(uint id)
        {
            var autor = autorService.Get(id);
            if (autor == null)
            {
                return NotFound("Autor não encontrado.");
            }
            return Ok(autor);
        }

        // POST api/<AutoresController>
        [HttpPost]
        public ActionResult Post([FromBody] AutorViewModel autorViewModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Dados do autor inválidos.");
            }
            var autor = AutorMapper.ToEntity(autorViewModel);
            var idAutor = autorService.Create(autor);
            return Ok(idAutor);
        }

        // PUT api/<AutoresController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] AutorViewModel autorViewModel)
        {
            if (!ModelState.IsValid)
            {
                BadRequest("Dados do autor inválidos.");
            }
            var autor = AutorMapper.ToEntity(autorViewModel);
            autorService.Edit(autor);
            if (autor.Id != id)
            {
                return BadRequest("O ID do autor não corresponde ao ID fornecido na URL.");
            }
            return Ok();
        }

        // DELETE api/<AutoresController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(uint id)
        {
            var autor = autorService.Get(id);
            if (autor == null)
            {
                return NotFound("Autor não encontrado.");
            }
            autorService.Delete(id);
            return Ok();
        }
    }
}
