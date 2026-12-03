using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_HURTADO_LUIS.Contracts;

public record CursoDto(int Id, string Name, int Credit, string? Description);
public class CursoInput
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Range(1, int.MaxValue)] public int Credit { get; set; }
    [StringLength(255)] public string? Description { get; set; }
}
