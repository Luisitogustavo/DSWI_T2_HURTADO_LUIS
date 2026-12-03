using DSWI_T2_HURTADO_LUIS.Contracts;
using DSWI_T2_HURTADO_LUIS.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_HURTADO_LUIS.Controllers;

[ApiController]
[Route("api/cursos")]
public class CursosController(ICursoService cursos) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CursoDto>>> Listar(CancellationToken ct) =>
        Ok(await cursos.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CursoDto>> Obtener(int id, CancellationToken ct) =>
        await cursos.BuscarAsync(id, ct) is { } curso ? Ok(curso) : NotFound();

    [HttpPost]
    public async Task<ActionResult<CursoDto>> Crear(CursoInput input, CancellationToken ct)
    {
        var curso = await cursos.CrearAsync(input, ct);
        return CreatedAtAction(nameof(Obtener), new { id = curso.Id }, curso);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, CursoInput input, CancellationToken ct) =>
        await cursos.ActualizarAsync(id, input, ct) ? NoContent() : NotFound();
}
