using APBD_06_Api_rezerwacje.DTOs;

namespace APBD_06_Api_rezerwacje.Repos;

public interface IAppointmentRepo
{
    public Task<IEnumerable<AppointmentListDetailsDto>> GetAll();

    public Task<AppointmentDetailsDto?> GetById(int id);

    public Task<int> Post(CreateAppointmentRequestDto app);

    public Task<int> Put(UpdateAppointmentRequestDto app);

    public Task<int> Delete(int id);
}