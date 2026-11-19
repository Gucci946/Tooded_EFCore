using System.Collections.Generic;
namespace Tooded_EFCore;

// Kategooria seob sarnased tooted ühe nimetuse alla.
public class Kategooria
{
    public int Id { get; set; }
    public string Kategooria_nimetus { get; set; } = "";
    public string? Kirjeldus { get; set; }

    // Ühel kategoorial võib olla mitu toodet.
    public ICollection<Toode> Tooded { get; set; } = new List<Toode>();
}
