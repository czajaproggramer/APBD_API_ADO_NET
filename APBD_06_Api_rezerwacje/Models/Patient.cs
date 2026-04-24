using System.ComponentModel.DataAnnotations;

namespace APBD_06_Api_rezerwacje.Models;

public class Patient
{
    public int Id { get; set; }
    [MaxLength(80)]
    public string FirstName { get; set; }
    [MaxLength(80)]
    public string LastName { get; set; }
    [MaxLength(120)]
    public string Email { get; set; }
    [MaxLength(30)]
    public string PhoneNumber { get; set; }
    private DateOnly DateOfBirth { get; set; }
    public bool IsActive { get; set; } = true;
}