namespace APBD_06_Api_rezerwacje.DTOs;

public class AppointmentReturnDto
{
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; }
    public string PatientName { get; set; }
    public string PatientLastName { get; set; }
    public string DoctorName { get; set; }
    public string DoctorLastName { get; set; }
}