
using DVLDBusiness;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Licenses;
using Microsoft.AspNetCore.Mvc;

namespace DVLDAPI.Controllers
{
    [Route("api/License")]
    [ApiController]
    public class LicenseController : ControllerBase
    {
        private readonly clsLicenseBusiness _business;

        public LicenseController(clsLicenseBusiness business)
        {
            _business = business;
        }

        [HttpGet("{id:int}", Name = "GetLicenseInfoByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<LicenseInfoDTO>>
            GetLicenseInfoByID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid License ID.");

            LicenseInfoDTO? license =
                await _business.GetLicenseInfoByIDAsync(id);

            if (license == null)
                return NotFound("License was not found.");

            return Ok(license);
        }

        [HttpGet("active/person/{personID:int}/class/{licenseClassID:int}",
            Name = "GetActiveLicenseIDByPersonID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>>
            GetActiveLicenseIDByPersonID(
                int personID, int licenseClassID)
        {
            if (personID <= 0 || licenseClassID <= 0)
                return BadRequest("Invalid Person ID or License Class ID.");

            int licenseID =
                await _business.GetActiveLicenseIDByPersonIDAsync(
                    personID, licenseClassID);

            if (licenseID <= 0)
                return NotFound("No active license was found.");

            return Ok(licenseID);
        }

        [HttpPost("first-time", Name = "IssueLicenseForTheFirstTime")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            IssueLicenseForTheFirstTime(
                [FromBody] IssueFirstTimeLicenseDTO dto)
        {
            if (dto == null)
                return BadRequest(new SuccessMessageResponseIdDTO(
                    false, "Invalid license data.", -1));

            SuccessMessageResponseIdDTO result =
                await _business.IssueLicenseForTheFirstTimeAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(
                nameof(GetLicenseInfoByID),
                new { id = result.ID },
                result);
        }


        [HttpGet("all", Name = "GetAllLicenses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<LicenseInfoDTO>>>
            GetAllLicenses()
        {
            List<LicenseInfoDTO> licenses =
                await _business.GetAllLicensesAsync();

            return Ok(licenses);
        }

        [HttpGet("application/{applicationID:int}",
            Name = "GetLicenseInfoByApplicationID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<LicenseInfoDTO>>
            GetLicenseInfoByApplicationID(int applicationID)
        {
            if (applicationID <= 0)
                return BadRequest("Invalid Application ID.");

            LicenseInfoDTO? license =
                await _business.GetLicenseInfoByApplicationIDAsync(
                    applicationID);

            if (license == null)
                return NotFound("No license was found for this application.");

            return Ok(license);
        }

    }
}
