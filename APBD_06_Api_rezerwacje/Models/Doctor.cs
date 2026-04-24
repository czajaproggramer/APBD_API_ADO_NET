using System.ComponentModel.DataAnnotations;

namespace APBD_06_Api_rezerwacje.Models;

public class Doctor
{
    [Required]
    public int Id { get; set; }
    public int IdSpecialization { get; set; }
    [MaxLength(80)]
    public string FirstName { get; set; }
    [MaxLength(80)]
    public string LastName { get; set; }
    [MaxLength(40)]
    public string LicenseNumber { get; set; }

    public bool IsActive { get; set; } = true;
}