using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivrosController : ControllerBase
    {
        private readonly LivroService _service;
        public LivrosController(LivroService service) { _service = service; }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Listar() => Ok(_service.Listar());

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public IActionResult BuscarPorId(int id)
        {
            var livro = _service.BuscarPorId(id);
            return livro == null ? NotFound(new { mensagem = "Livro não encontrado." }) : Ok(livro);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Criar([FromBody] Livro livro)
        {
            var id = _service.Criar(livro);
            livro.Id = id;
            return CreatedAtAction(nameof(BuscarPorId), new { id = id }, livro);
        }

        [HttpPut("{id:int}")]
        [Authorize]
        public IActionResult Atualizar(int id, [FromBody] Livro livro)
        {
            if (!_service.Atualizar(id, livro))
                return NotFound(new { mensagem = "Livro não encontrado." });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public IActionResult Excluir(int id)
        {
            if (!_service.Excluir(id))
                return NotFound(new { mensagem = "Livro não encontrado." });
            return NoContent();
        }
    }
}
