using DSWI_T2_HURTADO_LUIS.Data;
using DSWI_T2_HURTADO_LUIS.Models;
using DSWI_T2_HURTADO_LUIS.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_HURTADO_LUIS.Services;

public interface IMatriculaService
{
    Task<int> RegistrarAsync(MatriculaForm form, CancellationToken ct);
}

public class MatriculaService(AcademicaContext db) : IMatriculaService
{
    public async Task<int> RegistrarAsync(MatriculaForm form, CancellationToken ct)
    {
        var ids = form.CursoIds.Distinct().ToArray();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var alumno = new Student {
                Name = form.Nombre.Trim(), Email = form.Correo.Trim(),
                DateOfBirth = form.Nacimiento!.Value
            };
            db.Students.Add(alumno);
            await db.SaveChangesAsync(ct);
            db.StudentCourses.AddRange(ids.Select(id => new StudentCourse {
                StudentId = alumno.Id, CourseId = id
            }));
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return alumno.Id;
        }
        catch
        {
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
