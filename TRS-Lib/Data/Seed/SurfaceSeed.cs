using TRS_Lib.Models;

namespace TRS_Lib.Data.Seed;

// A starter list; admins can add, rename and remove surfaces through the API
public static class SurfaceSeed
{
    public static readonly Surface[] Surfaces =
    [
        new() { Id = 1, Name = "Asfalt" },
        new() { Id = 2, Name = "Grus" },
        new() { Id = 3, Name = "Stig" },
        new() { Id = 4, Name = "Teknisk stig" },
        new() { Id = 5, Name = "Fjäll" },
        new() { Id = 6, Name = "Myr" },
        new() { Id = 7, Name = "Sand" },
        new() { Id = 8, Name = "Snö" }
    ];
}
