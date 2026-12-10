
using DVLDBusiness;
using DVLDShared.DTOs;
using DVLDShared.DTOs.InternationalLicenses;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/InternationalLicense")]
    [ApiController]
    public class InternationalLicenseController : ControllerBase
    {
        private readonly clsInternationalLicenseBusiness _business;

        public InternationalLicenseController(
            clsInternationalLicenseBusiness business)
        {
            _business = business;
        }

        [HttpGet("all", Name = "GetAllInternationalLicenses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<InternationalLicenseDTO>>>
            GetAllInternationalLicenses()
        {
            List<InternationalLicenseDTO> licenses =
                await _business.GetAllInternationalLicensesAsync();

            return Ok(licenses);
        }

        [HttpGet("{id:int}", Name = "GetInternationalLicenseInfoByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InternationalLicenseDTO>>
            GetInternationalLicenseInfoByID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid International License ID.");

            InternationalLicenseDTO? license =
                await _business.GetInternationalLicenseInfoByIDAsync(id);

            if (license == null)
                return NotFound("International license was not found.");

            return Ok(license);
        }

        [HttpGet("active/driver/{driverID:int}",
            Name = "GetActiveInternationalLicenseIDByDriverID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>>
            GetActiveInternationalLicenseIDByDriverID(int driverID)
        {
            if (driverID <= 0)
                return BadRequest("Invalid Driver ID.");

            int licenseID =
                await _business.GetActiveInternationalLicenseIDByDriverIDAsync(
                    driverID);

            if (licenseID <= 0)
                return NotFound("No active international license was found.");

            return Ok(licenseID);
        }

        [HttpPost("issue", Name = "IssueInternationalLicense")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            IssueInternationalLicense(
                [FromBody] IssueInternationalLicenseDTO dto)
        {
            if (dto == null)
                return BadRequest(new SuccessMessageResponseIdDTO(
                    false, "Invalid international license data.", -1));

            SuccessMessageResponseIdDTO result =
                await _business.IssueInternationalLicenseAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(
                nameof(GetInternationalLicenseInfoByID),
                new { id = result.ID },
                result);
        }
    }
}
