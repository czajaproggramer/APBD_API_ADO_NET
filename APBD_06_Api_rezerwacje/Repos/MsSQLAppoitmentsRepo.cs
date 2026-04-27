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
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT a.AppointmentDate, a.Status,  p.FirstName, p.LastName, d.FirstName, d.LastName " +
                                 "FROM Appointments a JOIN Patients p ON p.IdPatient = a.IdPatient JOIN" +
                                 " Doctors d ON d.IdDoctor = a.IdDoctor", conn);
        using var reader = cmd.ExecuteReader();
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

    public AppointmentReturnDto? GetById(int id)
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT a.AppointmentDate, a.Status,  p.FirstName, p.LastName, d.FirstName, d.LastName " +
                                       "FROM Appointments a JOIN Patients p ON p.IdPatient = a.IdPatient JOIN" +
                                       " Doctors d ON d.IdDoctor = a.IdDoctor WHERE a.IdAppointment = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        using var reader = cmd.ExecuteReader();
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

        if (appointments.Count < 1)
        {
            return null;
        }
        return appointments.First();
    }

    public int Post(AppointmentDto app)
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("INSERT INTO Appointments VALUES(" +
                                       "@PId, @DId, @Date, @Status, @Reason, @InternalNotes, @CreatedAt" +
                                       ");", conn);
        cmd.Parameters.AddWithValue("@PId", app.IdPatient);
        cmd.Parameters.AddWithValue("@DId", app.IdDoctor);
        cmd.Parameters.AddWithValue("@Date", app.AppointmentDate);
        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
        cmd.Parameters.AddWithValue("@InternalNotes", app.InternalNotes);
        cmd.Parameters.AddWithValue("@Status", app.Status);
        cmd.Parameters.AddWithValue("@Reason", app.Reason);

        int affectedRows = 0;
        try
        {
            affectedRows = cmd.ExecuteNonQuery();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        return affectedRows;
    }

    public int Put(AppointmentDto app)
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("UPDATE Appointments SET ", conn);
        if (app.AppointmentDate.HasValue)
        {
            cmd.CommandText += "AppointmentDate = @Date, ";
            cmd.Parameters.AddWithValue("@Date", app.AppointmentDate.Value);
        }
        if (app.IdPatient.HasValue)
        {
            cmd.CommandText += "IdPatient = @PId, ";
            cmd.Parameters.AddWithValue("@PId", app.IdPatient.Value);
        }
        if (app.IdDoctor.HasValue)
        {
            cmd.CommandText += "IdDoctor = @DId, ";
            cmd.Parameters.AddWithValue("@DId", app.IdDoctor.Value);    
        }
        if (!String.IsNullOrEmpty(app.InternalNotes))
        {
            cmd.CommandText += "InternalNotes = @InternalNotes, ";
            cmd.Parameters.AddWithValue("@InternalNotes", app.InternalNotes);    
        }
        if (!String.IsNullOrEmpty(app.Status))
        {
            cmd.CommandText += "Status = @Status, ";
            cmd.Parameters.AddWithValue("@Status", app.Status);    
        }
        if (!String.IsNullOrEmpty(app.Reason))
        {
            cmd.CommandText += "Reason = @Reason, ";
            cmd.Parameters.AddWithValue("@Reason", app.Reason);
        }

        cmd.CommandText = cmd.CommandText.Remove(cmd.CommandText.Length-2);
        cmd.CommandText += " WHERE IdAppointment = @AId;";
        cmd.Parameters.AddWithValue("@AId", app.IdAppointment);
        Console.WriteLine(cmd.CommandText);
        int affectedRows = 0;
        try
        {
            affectedRows = cmd.ExecuteNonQuery();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        return affectedRows;
    }

    public int Delete(int id)
    {
        SqlConnection conn = new SqlConnection(_connString);
        SqlCommand cmd = new SqlCommand("DELETE FROM Appointments WHERE IdAppointment = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        int result = 0;
        try
        {
            result = cmd.ExecuteNonQuery();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return result;
    }
}