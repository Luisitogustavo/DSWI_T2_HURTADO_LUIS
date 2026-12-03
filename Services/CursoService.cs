using DSWI_T2_HURTADO_LUIS.Contracts;
using DSWI_T2_HURTADO_LUIS.Data;
using DSWI_T2_HURTADO_LUIS.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_HURTADO_LUIS.Services;

public interface ICursoService
{
    Task<List<CursoDto>> ListarAsync(CancellationToken ct);
    Task<CursoDto?> BuscarAsync(int id, CancellationToken ct);
    Task<CursoDto> CrearAsync(CursoInput input, CancellationToken ct);
    Task<bool> ActualizarAsync(int id, CursoInput input, CancellationToken ct);
}

public class CursoService(AcademicaContext db) : ICursoService
{
    private static IQueryable<CursoDto> Proyectar(IQueryable<Course> consulta) => consulta
        .Select(c => new CursoDto(c.Id, c.Name, c.Credit, c.Description));

    public Task<List<CursoDto>> ListarAsync(CancellationToken ct) =>
        Proyectar(db.Courses.AsNoTracking().OrderBy(c => c.Id)).ToListAsync(ct);

    public Task<CursoDto?> BuscarAsync(int id, CancellationToken ct) =>
        Proyectar(db.Courses.AsNoTracking().Where(c => c.Id == id)).SingleOrDefaultAsync(ct);

    public async Task<CursoDto> CrearAsync(CursoInput input, CancellationToken ct)
    {
        var curso = new Course();
        Asignar(curso, input);
        db.Courses.Add(curso);
        await db.SaveChangesAsync(ct);
        return new(curso.Id, curso.Name, curso.Credit, curso.Description);
    }

    public async Task<bool> ActualizarAsync(int id, CursoInput input, CancellationToken ct)
    {
        var curso = await db.Courses.FindAsync([id], ct);
        if (curso is null) return false;
        Asignar(curso, input);
        await db.SaveChangesAsync(ct);
        return true;
    }

    private static void Asignar(Course curso, CursoInput input)
    {
        curso.Name = input.Name.Trim();
        curso.Credit = input.Credit;
        curso.Description = input.Description?.Trim();
    }
}

