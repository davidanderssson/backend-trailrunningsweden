using TRS_Lib.Models;

namespace TRS_Lib.Data.Seed;

// A starter list; admins can add, rename and remove race categories through the API
public static class RaceCategorySeed
{
    public static readonly RaceCategory[] Categories =
    [
        new() { Id = 1, Name = "Distans" },
        new() { Id = 2, Name = "Ultra" }
    ];
}
