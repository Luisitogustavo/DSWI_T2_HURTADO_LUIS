using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using DSWI_T2_HURTADO_LUIS.Contracts;

namespace DSWI_T2_HURTADO_LUIS.ViewModels;

public class MatriculaForm
{
    [Required(ErrorMessage = "Escribe el nombre."), StringLength(100)]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "Indica tu fecha de nacimiento.")]
    public DateOnly? Nacimiento { get; set; }
    [Required(ErrorMessage = "Indica el correo."), EmailAddress, StringLength(100)]
    public string Correo { get; set; } = "";
    [MinLength(1, ErrorMessage = "Selecciona al menos un curso.")]
    public int[] CursoIds { get; set; } = [];
    [BindNever]
    public IReadOnlyList<CursoDto> Cursos { get; set; } = [];
}
