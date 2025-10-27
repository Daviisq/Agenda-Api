using Microsoft.AspNetCore.Mvc;
using AgendaApi.Models;

namespace AgendaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompromissosController : ControllerBase
    {
        private static List<Compromisso> compromissos = new();

        [HttpGet]
        public ActionResult<IEnumerable<Compromisso>> GetAll()
        {
            return Ok(compromissos);
        }

        [HttpGet("{id}")]
        public ActionResult<Compromisso> GetById(int id)
        {
            var compromisso = compromissos.FirstOrDefault(c => c.Id == id);
            if (compromisso == null) return NotFound();
            return Ok(compromisso);
        }

        [HttpPost]
        public ActionResult<Compromisso> Create(Compromisso compromisso)
        {
            compromisso.Id = compromissos.Count + 1;
            compromissos.Add(compromisso);
            return CreatedAtAction(nameof(GetById), new { id = compromisso.Id }, compromisso);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Compromisso compromissoAtualizado)
        {
            var compromisso = compromissos.FirstOrDefault(c => c.Id == id);
            if (compromisso == null) return NotFound();

            compromisso.Titulo = compromissoAtualizado.Titulo;
            compromisso.Descricao = compromissoAtualizado.Descricao;
            compromisso.Data = compromissoAtualizado.Data;
            compromisso.Concluido = compromissoAtualizado.Concluido;

            return NoContent();
        }

        [HttpPatch("{id}/concluir")]
        public IActionResult Concluir(int id, [FromBody] bool concluido)
        {
            var compromisso = compromissos.FirstOrDefault(c => c.Id == id);
            if (compromisso == null) return NotFound();

            compromisso.Concluido = concluido;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var compromisso = compromissos.FirstOrDefault(c => c.Id == id);
            if (compromisso == null) return NotFound();

            compromissos.Remove(compromisso);
            return NoContent();
        }
    }
}
