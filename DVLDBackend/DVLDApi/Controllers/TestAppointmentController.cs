
using DVLDBusiness;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Test_Appointment;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/TestAppointment")]
    [ApiController]
    public class TestAppointmentController : ControllerBase
    {
        private readonly clsTestAppointmentBusiness _business;

        public TestAppointmentController(clsTestAppointmentBusiness business)
        {
            _business = business;
        }

        [HttpGet("{id:int}", Name = "GetTestAppointmentInfoByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TestAppointmentDTO>>
            GetTestAppointmentInfoByID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Test Appointment ID.");

            TestAppointmentDTO? appointment =
                await _business.GetTestAppointmentInfoByIDAsync(id);

            if (appointment == null)
                return NotFound($"Test appointment with ID {id} was not found.");

            return Ok(appointment);
        }

        [HttpGet("last/local-driving/{localDrivingLicenseApplicationID:int}/test-type/{testTypeID:int}",
            Name = "GetLastTestAppointment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TestAppointmentDTO>>
            GetLastTestAppointment(int localDrivingLicenseApplicationID, int testTypeID)
        {
            if (localDrivingLicenseApplicationID <= 0 || testTypeID < 1 || testTypeID > 3)
                return BadRequest("Invalid application ID or test type ID.");

            TestAppointmentDTO? appointment =
                await _business.GetLastTestAppointmentAsync(
                    localDrivingLicenseApplicationID, testTypeID);

            if (appointment == null)
                return NotFound("No test appointment found.");

            return Ok(appointment);
        }

        [HttpGet("all", Name = "GetAllTestAppointments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TestAppointmentViewDTO>>>
            GetAllTestAppointments()
        {
            List<TestAppointmentViewDTO> appointments =
                await _business.GetAllTestAppointmentsAsync();

            return Ok(appointments);
        }

        [HttpGet("local-driving/{localDrivingLicenseApplicationID:int}/test-type/{testTypeID:int}",
            Name = "GetApplicationTestAppointmentsPerTestType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<TestAppointmentListDTO>>>
            GetApplicationTestAppointmentsPerTestType(
                int localDrivingLicenseApplicationID, int testTypeID)
        {
            if (localDrivingLicenseApplicationID <= 0 || testTypeID < 1 || testTypeID > 3)
                return BadRequest("Invalid application ID or test type ID.");

            List<TestAppointmentListDTO> appointments =
                await _business.GetApplicationTestAppointmentsPerTestTypeAsync(
                    localDrivingLicenseApplicationID, testTypeID);

            return Ok(appointments);
        }

        [HttpPost(Name = "AddNewTestAppointment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            AddNewTestAppointment([FromBody] AddNewTestAppointmentDTO dto)
        {
            if (dto == null)
                return BadRequest(new SuccessMessageResponseIdDTO(
                    false, "Invalid appointment data.", -1));

            SuccessMessageResponseIdDTO result =
                await _business.AddNewTestAppointmentAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(
                nameof(GetTestAppointmentInfoByID),
                new { id = result.ID },
                result);
        }

        [HttpPut(Name = "UpdateTestAppointment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            UpdateTestAppointment([FromBody] UpdateTestAppointmentDTO dto)
        {
            if (dto == null || dto.TestAppointmentId <= 0)
                return BadRequest(new SuccessMessageResponseIdDTO(
                    false, "Invalid appointment data.", -1));

            SuccessMessageResponseIdDTO result =
                await _business.UpdateTestAppointmentAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{id:int}/test-id", Name = "GetTestID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetTestID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Test Appointment ID.");

            int testID = await _business.GetTestIDAsync(id);

            if (testID <= 0)
                return NotFound("No test found for this appointment.");

            return Ok(testID);
        }
    }
}
