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
    public async Task<IActionResult> Get([FromQuery] string? status, [FromQuery] string? patientLastName)
    {
        var result = await _repository.GetAll();
        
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
    public async Task<IActionResult> GetById(int id)
    {
        AppointmentDetailsDto? result = await _repository.GetById(id);
        if (result is null)
        {
            return NotFound(
                new ErrorResponseDto("Nie znaleziono rezerwacji o podanym nr. id.", NotFound().StatusCode));
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateAppointmentRequestDto createAppointment)
    {
        var result = await _repository.Post(createAppointment);
        if (result > 0)
        {
            return Created();    
        }
        if (result == -1)
        {
            return Conflict(new ErrorResponseDto("Termin wizyty koliduje z innym", Conflict().StatusCode));
        }
        return BadRequest(new ErrorResponseDto("Niepoprawne dane", BadRequest().StatusCode));
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] UpdateAppointmentRequestDto updateAppointmentRequest)
    {
        var affectedRows = await _repository.Put(updateAppointmentRequest);
        if (affectedRows == 0)
        {
            return NotFound(
                new ErrorResponseDto("Nie znaleziono rezerwacji o podanym nr. id.", NotFound().StatusCode));
        }
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteById(int id)
    {
        var result = await _repository.Delete(id);
        if (result == -1)
        {
            return Conflict(new ErrorResponseDto("Rezerwacja odbyla sie", Conflict().StatusCode));
        }
        if (result == 0)
        {
            return NotFound(
                new ErrorResponseDto("Nie znaleziono rezerwacji o podanym nr. id.", NotFound().StatusCode));
        }
        return NoContent();
    }
}