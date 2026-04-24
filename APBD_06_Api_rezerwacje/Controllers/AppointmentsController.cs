using APBD_06_Api_rezerwacje.Repos;
using Microsoft.AspNetCore.Mvc;

namespace APBD_06_Api_rezerwacje.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentRepo _repository;

    public AppointmentsController(IAppointmentRepo repository)
    {
        _repository = repository;
    }
    
    
}