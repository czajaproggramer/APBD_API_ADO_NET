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
        
        if (!String.IsNullOrEmpty(status))
        {
            result = from a in result where a.Status == status select a;
        }
        if (!String.IsNullOrEmpty(patientLastName))
        {
            result = from a in result where a.PatientLastName == patientLastName select a;
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        AppointmentDetailsDto? result = _repository.GetById(id);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Post([FromBody] CreateAppointmentRequestDto createAppointment)
    {
        var result = _repository.Post(createAppointment);
        if (result > 0)
        {
            return Created();    
        }
        if (result == -1)
        {
            return Conflict();
        }
        return BadRequest();
    }

    [HttpPut]
    public IActionResult Put([FromBody] UpdateAppointmentRequestDto updateAppointmentRequest)
    {
        var affectedRows = _repository.Put(updateAppointmentRequest);
        if (affectedRows == 0)
        {
            return NotFound();
        }
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteById(int id)
    {
        var result = _repository.Delete(id);
        if (result == -1)
        {
            return Conflict();
        }
        if (result == 0)
        {
            return NotFound();
        }
        return NoContent();
    }
}