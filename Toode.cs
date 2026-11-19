using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

// Üks toode, mida poes müüakse.
public class Toode
{
    public int Id { get; set; }
    public string Toodenimetus { get; set; } = "";
    public int Kogus { get; set; }

    [Precision(10, 2)]
    public decimal Hind { get; set; }

    // Pilt on vabatahtlik. Andmebaasis võib see väli olla NULL.
    public string? Pilt { get; set; }

    public int KategooriaId { get; set; }
    public Kategooria Kategooria { get; set; } = null!;
}
