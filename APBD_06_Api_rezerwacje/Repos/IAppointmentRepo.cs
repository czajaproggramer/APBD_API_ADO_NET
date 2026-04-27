using APBD_06_Api_rezerwacje.DTOs;

namespace APBD_06_Api_rezerwacje.Repos;

public interface IAppointmentRepo
{
    public IEnumerable<AppointmentReturnDto> GetAll();

    public AppointmentReturnDto? GetById(int id);

    public int Post(AppointmentDto app);

    public int Put(AppointmentDto app);

    public int Delete(int id);
}