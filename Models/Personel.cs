using System.ComponentModel.DataAnnotations;
using System.Runtime;

namespace PersonelProje.Models;

public class Personel
{
    [Key]
    public int PersonelId { get; set; }
    public string PersonelAd { get; set; } = string.Empty;
    public string PersonelSoyad { get; set; } = string.Empty;

    public double Personelmaas { get; set; }
}