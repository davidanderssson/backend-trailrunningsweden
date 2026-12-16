namespace TRS_Lib.Models;

public class Country
{
    public int Id { get; set; }
    public required LocalizedText Name { get; set; }
    // Shown in the country list by default. Hidden countries are only listed when asked for (e.g. in the backoffice).
    public bool Display { get; set; }
}
