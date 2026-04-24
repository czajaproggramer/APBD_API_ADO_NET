using System.ComponentModel.DataAnnotations;

namespace APBD_06_Api_rezerwacje.Models;

public class Specialization
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
}