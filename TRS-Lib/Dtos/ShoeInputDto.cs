using System.ComponentModel.DataAnnotations;

namespace TRS_Lib.Dtos;

public class ShoeInputDto : EquipmentInputDto
{
    /// <summary>Heel-to-toe drop in millimetres.</summary>
    /// <example>5</example>
    [Range(0, 30)]
    public int? Drop { get; set; }
}
