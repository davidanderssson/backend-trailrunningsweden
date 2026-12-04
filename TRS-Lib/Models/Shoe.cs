namespace TRS_Lib.Models;

public class Shoe : Equipment
{
    // Heel-to-toe drop in millimetres. Nullable because all equipment types share the Equipment table.
    public int? Drop { get; set; }
}
