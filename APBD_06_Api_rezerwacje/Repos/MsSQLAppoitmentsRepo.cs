using APBD_06_Api_rezerwacje.DTOs;
using Microsoft.AspNetCore.Components.Sections;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;

namespace APBD_06_Api_rezerwacje.Repos;

public class MsSQLAppoitmentsRepo : IAppointmentRepo
{
    private readonly string _connString = string.Empty;

    public MsSQLAppoitmentsRepo(IConfiguration configuration)
    {
        _connString = configuration.GetConnectionString("DefaultConnection");
    }
    public IEnumerable<AppointmentListDetailsDto> GetAll()
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT a.AppointmentDate, a.Status,  p.FirstName, p.LastName, d.FirstName, d.LastName, a.IdAppointment " +
                                 "FROM Appointments a JOIN Patients p ON p.IdPatient = a.IdPatient JOIN" +
                                 " Doctors d ON d.IdDoctor = a.IdDoctor", conn);
        using var reader = cmd.ExecuteReader();
        List<AppointmentListDetailsDto> appointments = new List<AppointmentListDetailsDto>();
        while (reader.Read())
        {
            DateTime _appointmentDate = reader.GetDateTime(0);
            string _status = reader.GetString(1);
            string _patientName = reader.GetString(2);
            string _patientLastName = reader.GetString(3);
            string _doctorName = reader.GetString(4);
            string _doctorLastName = reader.GetString(5);
            int _appointmentId = reader.GetInt32(6);
            AppointmentListDetailsDto appToAdd = new AppointmentListDetailsDto()
            {
                AppointmentDate = _appointmentDate,
                Status = _status,
                PatientName = _patientName,
                PatientLastName = _patientLastName,
                DoctorName = _doctorName,
                DoctorLastName = _doctorLastName,
                Id = _appointmentId
            };
            appointments.Add(appToAdd);
        }
        Console.WriteLine("Wykonalo sie: " + appointments);
        return appointments;
    }

    public AppointmentDetailsDto? GetById(int id)
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT a.AppointmentDate, a.Status,  p.FirstName, p.LastName, d.FirstName, " +
                                       "d.LastName, a.Reason, a.InternalNotes, a.CreatedAt " +
                                       "FROM Appointments a JOIN Patients p ON p.IdPatient = a.IdPatient JOIN" +
                                       " Doctors d ON d.IdDoctor = a.IdDoctor WHERE a.IdAppointment = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        using var reader = cmd.ExecuteReader();
        List<AppointmentDetailsDto> appointments = new List<AppointmentDetailsDto>();
        while (reader.Read())
        {
            DateTime _appointmentDate = reader.GetDateTime(0);
            string _status = reader.GetString(1);
            string _patientName = reader.GetString(2);
            string _patientLastName = reader.GetString(3);
            string _doctorName = reader.GetString(4);
            string _doctorLastName = reader.GetString(5);
            string _reason = reader.GetString(6);
            string _internalNotes = "brak";
            if (!reader.IsDBNull(7))
            {
                _internalNotes = reader.GetString(7);    
            }
            DateTime _createdAt = reader.GetDateTime(8);
            AppointmentDetailsDto appToAdd = new AppointmentDetailsDto()
            {
                AppointmentDate = _appointmentDate,
                Status = _status,
                PatientName = _patientName,
                PatientLastName = _patientLastName,
                DoctorName = _doctorName,
                DoctorLastName = _doctorLastName,
                Reason = _reason,
                InternalNotes = _internalNotes,
                CreatedAt = _createdAt
            };
            appointments.Add(appToAdd);
        }

        if (appointments.Count < 1)
        {
            return null;    
        }
        return appointments.First();
    }

    public int Post(CreateAppointmentRequestDto app)
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("INSERT INTO Appointments VALUES(" +
                                       "@PId, @DId, @Date, @Status, @Reason, @InternalNotes, @CreatedAt" +
                                       ");", conn);
        if (IsAppointmentInterfering(app.IdDoctor, app.AppointmentDate))
        {
            return -1;
        }
        if (!(IsDoctorActive(app.IdDoctor) && IsPatientActive(app.IdPatient)
                                         && !String.IsNullOrEmpty(app.Reason) 
                                         && app.Reason.Length <= 250
                                         && app.AppointmentDate > DateTime.Now))
        {
            return 0;
        }
        cmd.Parameters.AddWithValue("@PId", app.IdPatient);
        cmd.Parameters.AddWithValue("@DId", app.IdDoctor);
        cmd.Parameters.AddWithValue("@Date", app.AppointmentDate);
        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
        cmd.Parameters.AddWithValue("@InternalNotes", app.InternalNotes);
        cmd.Parameters.AddWithValue("@Status", "Scheduled");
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

    //Niepoprawne wartości odrzucamy, aktualizujemy resztę
    public int Put(UpdateAppointmentRequestDto app)
    {
        using var conn = new SqlConnection(_connString);
        conn.Open();
        using var cmd = new SqlCommand("UPDATE Appointments SET ", conn);
        if (!AppointmentExistsAndNotCompleted(app.IdAppointment))
        {
            return 0;
        }
        if (app.AppointmentDate.HasValue && !IsAppointmentInterfering(app.IdDoctor.Value, app.AppointmentDate.Value))
        {
            cmd.CommandText += "AppointmentDate = @Date, ";
            cmd.Parameters.AddWithValue("@Date", app.AppointmentDate.Value);
        }
        if (app.IdPatient.HasValue && IsPatientActive(app.IdPatient.Value))
        {
            cmd.CommandText += "IdPatient = @PId, ";
            cmd.Parameters.AddWithValue("@PId", app.IdPatient.Value);
        }
        if (app.IdDoctor.HasValue && IsDoctorActive(app.IdDoctor.Value))
        {
            cmd.CommandText += "IdDoctor = @DId, ";
            cmd.Parameters.AddWithValue("@DId", app.IdDoctor.Value);    
        }
        if (!String.IsNullOrEmpty(app.InternalNotes))
        {
            cmd.CommandText += "InternalNotes = @InternalNotes, ";
            cmd.Parameters.AddWithValue("@InternalNotes", app.InternalNotes);    
        }
        if (!String.IsNullOrEmpty(app.Status) && IsStatusCorrect(app.Status))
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
        conn.Open();
        if (AppointmentExistsAndIsCompleted(id))
        {
            return -1;
        }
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

    private bool IsPatientActive(int id)
    {
        using SqlConnection conn = new SqlConnection(_connString);
        conn.Open();
        using SqlCommand cmd = new SqlCommand("SELECT 1 FROM Patients WHERE " +
                                              "IdPatient = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        using var reader = cmd.ExecuteReader();
        bool hasRows = reader.HasRows;
        reader.Close();
        return hasRows;
    }

    private bool IsDoctorActive(int id)
    {
        using SqlConnection conn = new SqlConnection(_connString);
        conn.Open();
        using SqlCommand cmd = new SqlCommand("SELECT 1 FROM Doctors WHERE " +
                                              "IdDoctor = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        using var reader = cmd.ExecuteReader();
        bool hasRows = reader.HasRows;
        reader.Close();
        return hasRows;
    }

    private bool IsAppointmentInterfering(int doctorId, DateTime appointmentDate)
    {
        using SqlConnection conn = new SqlConnection(_connString);
        conn.Open();
        using SqlCommand cmd = new SqlCommand("SELECT 1 FROM Appointments WHERE " +
                                              "IdDoctor = @IdDoctor AND AppointmentDate = @AppDate", conn);
        cmd.Parameters.AddWithValue("@IdDoctor", doctorId);
        cmd.Parameters.AddWithValue("@ApPDate", appointmentDate);
        using var reader = cmd.ExecuteReader();
        bool hasRows = reader.HasRows;
        reader.Close();
        return hasRows;
    }

    private bool IsStatusCorrect(string status)
    {
        return status == "Scheduled" || status == "Completed" || status == "Cancelled";
    }

    private bool AppointmentExistsAndNotCompleted(int id)
    {
        using SqlConnection conn = new SqlConnection(_connString);
        conn.Open();
        using SqlCommand cmd = new SqlCommand("SELECT 1 FROM Appointments WHERE " +
                                              "IdAppointment = @Id AND Status <> @Status;", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Status", "Completed");
        using var reader = cmd.ExecuteReader();
        bool hasRows = reader.HasRows;
        Console.WriteLine(hasRows ? "ma wiersz" : "nie ma");
        reader.Close();
        return hasRows;
    }

    private bool AppointmentExistsAndIsCompleted(int id)
    {
        using SqlConnection conn = new SqlConnection(_connString);
        conn.Open();
        using SqlCommand cmd = new SqlCommand("SELECT 1 FROM Appointments WHERE " +
                                              "IdAppointment = @Id AND Status = @Status;", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Status", "Completed");
        using var reader = cmd.ExecuteReader();
        bool hasRows = reader.HasRows;
        Console.WriteLine(hasRows ? "ma wiersz" : "nie ma");
        reader.Close();
        return hasRows;
    }
}