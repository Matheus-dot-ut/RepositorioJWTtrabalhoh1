using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController(ITeacherService service) : ControllerBase
{
    [HttpGet]
    public IActionResult ListarTodos() => Ok(service.ListarTodos());

    [HttpGet("{id}")]
    public IActionResult BuscarPorId(int id)
    {
        var teacher = service.BuscarPorId(id);
        return teacher is null ? NotFound() : Ok(teacher);
    }

    [HttpPost]
    public IActionResult Inserir(Teacher teacher)
    {
        var criado = service.Inserir(teacher);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Teacher teacher)
        => service.Atualizar(id, teacher) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
        => service.Remover(id) ? NoContent() : NotFound();
}
