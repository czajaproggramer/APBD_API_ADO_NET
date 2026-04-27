using APBD_06_Api_rezerwacje.DTOs;
using APBD_06_Api_rezerwacje.Repos;
using Microsoft.AspNetCore.Http.HttpResults;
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

    [HttpGet]
    public IActionResult Get([FromQuery] string? status, [FromQuery] string? patientLastName)
    {
        var result = _repository.GetAll();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        AppointmentReturnDto? result = _repository.GetById(id);
        if (result == null)
        {
            NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Post([FromBody] AppointmentDto appointment)
    {
        var result = _repository.Post(appointment);
        if (result > 0)
        {
            return Created();    
        }

        return BadRequest();
    }

    [HttpPut]
    public IActionResult Put([FromBody] AppointmentDto appointmentDto)
    {
        var affectedRows = _repository.Put(appointmentDto);
        if (affectedRows == 0)
        {
            return BadRequest();
        }
        return Ok();
    }

    [HttpDelete("{id;int}")]
    public IActionResult Delete(int id)
    {
        var result = _repository.Delete(id);
        if (result == 0)
        {
            return NotFound();
        }
        return NoContent();
    }
    
    
}