using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class SurfaceInputDto
{
    /// <summary>The surface's name. Must be unique.</summary>
    /// <example>Stig</example>
    [Required, MaxLength(100)]
    public required string Name { get; set; }
}
