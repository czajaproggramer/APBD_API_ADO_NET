using APBD_06_Api_rezerwacje.DTOs;
using Microsoft.AspNetCore.Components.Sections;
using Microsoft.Data.SqlClient;

namespace APBD_06_Api_rezerwacje.Repos;

public class MsSQLAppoitmentsRepo : IAppointmentRepo
{
    private readonly string _connString = string.Empty;

    public MsSQLAppoitmentsRepo(IConfiguration configuration)
    {
        _connString = configuration.GetConnectionString("DefaultConnection");
    }
    public IEnumerable<AppointmentReturnDto> GetAll()
    {
        var conn = new SqlConnection(_connString);
        conn.Open();
        var cmd = new SqlCommand("SELECT a.AppointmentDate, a.Status,  p.FirstName, p.LastName, d.FirstName, d.LastName " +
                                 "FROM Appointments a JOIN Patients p ON p.IdPatient = a.IdPatient JOIN" +
                                 " Doctors d ON d.IdDoctor = a.IdDoctor", conn);
        var reader = cmd.ExecuteReader();
        List<AppointmentReturnDto> appointments = new List<AppointmentReturnDto>();
        while (reader.Read())
        {
            DateTime _appointmentDate = reader.GetDateTime(0);
            string _status = reader.GetString(1);
            string _patientName = reader.GetString(2);
            string _patientLastName = reader.GetString(3);
            string _doctorName = reader.GetString(4);
            string _doctorLastName = reader.GetString(5);
            AppointmentReturnDto appToAdd = new AppointmentReturnDto()
            {
                AppointmentDate = _appointmentDate,
                Status = _status,
                PatientName = _patientName,
                PatientLastName = _patientLastName,
                DoctorName = _doctorName,
                DoctorLastName = _doctorLastName
            };
            appointments.Add(appToAdd);
        }

        return appointments;
    }

    public AppointmentDto GetById(int id)
    {
        throw new NotImplementedException();
    }

    public int Post(AppointmentDto app)
    {
        throw new NotImplementedException();
    }

    public int Put(AppointmentDto app)
    {
        throw new NotImplementedException();
    }

    public int Delete(int id)
    {
        throw new NotImplementedException();
    }
}