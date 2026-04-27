using APBD_06_Api_rezerwacje.DTOs;

namespace APBD_06_Api_rezerwacje.Repos;

public interface IAppointmentRepo
{
    public IEnumerable<AppointmentListDetailsDto> GetAll();

    public AppointmentDetailsDto? GetById(int id);

    public int Post(CreateAppointmentRequestDto app);

    public int Put(UpdateAppointmentRequestDto app);

    public int Delete(int id);
}