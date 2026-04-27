namespace APBD_06_Api_rezerwacje.DTOs;

public class AppointmentDto
{
    public int? IdAppointment { get; set; }
    public int? IdPatient { get; set; }
    public int? IdDoctor { get; set; }
    public DateTime? AppointmentDate { get; set;}
    public string? Reason { get; set; }
    public string? Status { get; set; } = string.Empty;
    public string? InternalNotes { get; set; }
    
}