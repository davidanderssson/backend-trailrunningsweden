namespace TRS_Lib.Models;

// Every province a municipality belongs to, including its main province (Municipality.ProvinceId)
public class MunicipalityProvince
{
    public int MunicipalityId { get; set; }
    public Municipality? Municipality { get; set; }
    public int ProvinceId { get; set; }
    public Province? Province { get; set; }
}
