namespace APBD_06_Api_rezerwacje.DTOs;

public class AppointmentDetailsDto
{
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; }
    public string PatientName { get; set; }
    public string PatientLastName { get; set; }
    public string DoctorName { get; set; }
    public string DoctorLastName { get; set; }
    public string InternalNotes { get; set; }
    public string Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}