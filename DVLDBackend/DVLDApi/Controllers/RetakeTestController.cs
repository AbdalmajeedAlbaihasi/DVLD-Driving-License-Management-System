
using DVLDBusiness;
using DVLDShared.DTOs.Test_Appointment;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/RetakeTest")]
    [ApiController]
    public class RetakeTestController : ControllerBase
    {
        private readonly clsRetakeTestBusiness _business;

        public RetakeTestController(clsRetakeTestBusiness business)
        {
            _business = business;
        }

        [HttpGet("{id:int}", Name = "GetRetakeTestAppointmentByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RetakeTestAppointmentDTO>>
            GetRetakeTestAppointmentByID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Test Appointment ID.");

            RetakeTestAppointmentDTO? appointment =
                await _business.GetRetakeTestAppointmentByIDAsync(id);

            if (appointment == null)
                return NotFound("Retake test appointment was not found.");

            return Ok(appointment);
        }

        [HttpPost(Name = "AddNewRetakeTestAppointment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RetakeTestAppointmentDTO>>
            AddNewRetakeTestAppointment(
                [FromBody] AddRetakeTestAppointmentDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid appointment data.");

            RetakeTestAppointmentDTO result =
                await _business.AddNewRetakeTestAppointmentAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(
                nameof(GetRetakeTestAppointmentByID),
                new { id = result.TestAppointmentId },
                result);
        }
    }
}
