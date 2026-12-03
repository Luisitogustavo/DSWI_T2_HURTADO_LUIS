using DSWI_T2_HURTADO_LUIS.Services;
using DSWI_T2_HURTADO_LUIS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_HURTADO_LUIS.Controllers;

public class MatriculaController(IMatriculaService matriculas, ICursoService cursos,
    ILogger<MatriculaController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(new MatriculaForm { Cursos = await cursos.ListarAsync(ct) });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(MatriculaForm form, CancellationToken ct)
    {
        if (form.Nacimiento > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(form.Nacimiento), "La fecha debe ser anterior o igual a hoy.");
        if (ModelState.IsValid)
        {
            try
            {
                var id = await matriculas.RegistrarAsync(form, ct);
                TempData["Resultado"] = $"Matrícula registrada. Estudiante #{id}: {form.Nombre.Trim()} · {form.CursoIds.Distinct().Count()} curso(s).";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                logger.LogWarning(ex, "No se pudo registrar la matrícula.");
                ModelState.AddModelError("", "Matrícula cancelada. Verifica que el correo sea único y los cursos existan.");
            }
        }
        form.Cursos = await cursos.ListarAsync(ct);
        return View(form);
    }
}
