
using DVLDBusiness;
using DVLDShared.DTOs;
using DVLDShared.DTOs.DetainedLicenses;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/DetainedLicense")]
    [ApiController]
    public class DetainedLicenseController : ControllerBase
    {
        private readonly clsDetainedLicenseBusiness _business;

        public DetainedLicenseController(
            clsDetainedLicenseBusiness business)
        {
            _business = business;
        }

        [HttpGet("all", Name = "GetAllDetainedLicenses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DetainedLicenseDTO>>>
            GetAllDetainedLicenses()
        {
            List<DetainedLicenseDTO> licenses =
                await _business.GetAllDetainedLicensesAsync();

            return Ok(licenses);
        }

        [HttpGet("{id:int}", Name = "GetDetainedLicenseByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetainedLicenseDTO>>
            GetDetainedLicenseByID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Detain ID.");

            DetainedLicenseDTO? license =
                await _business.GetDetainedLicenseByIDAsync(id);

            if (license == null)
                return NotFound("Detained license was not found.");

            return Ok(license);
        }

        [HttpGet("license/{licenseID:int}/last",
            Name = "GetLastDetainedLicenseByLicenseID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetainedLicenseDTO>>
            GetLastDetainedLicenseByLicenseID(int licenseID)
        {
            if (licenseID <= 0)
                return BadRequest("Invalid License ID.");

            DetainedLicenseDTO? license =
                await _business.GetLastDetainedLicenseByLicenseIDAsync(
                    licenseID);

            if (license == null)
                return NotFound("No detention record was found.");

            return Ok(license);
        }

        [HttpGet("license/{licenseID:int}/is-detained",
            Name = "IsLicenseDetained")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>>
            IsLicenseDetained(int licenseID)
        {
            if (licenseID <= 0)
                return BadRequest("Invalid License ID.");

            bool isDetained =
                await _business.IsLicenseDetainedAsync(licenseID);

            return Ok(isDetained);
        }

        [HttpGet("release-preview/{detainID:int}",
            Name = "GetReleaseDetainedLicensePreview")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReleaseDetainedLicensePreviewDTO>>
            GetReleasePreview(int detainID)
        {
            if (detainID <= 0)
                return BadRequest("Invalid Detain ID.");

            ReleaseDetainedLicensePreviewDTO? preview =
                await _business.GetReleasePreviewAsync(detainID);

            if (preview == null)
                return NotFound("Detained license was not found.");

            return Ok(preview);
        }

        [HttpPost("detain", Name = "DetainDrivingLicense")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            DetainLicense([FromBody] DetainLicenseDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid detain data.");

            SuccessMessageResponseIdDTO result =
                await _business.DetainLicenseAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(
                nameof(GetDetainedLicenseByID),
                new { id = result.ID },
                result);
        }

        [HttpPost("release", Name = "ReleaseDetainedDrivingLicense")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ReleaseDetainedLicenseResultDTO>>
            ReleaseDetainedLicense(
                [FromBody] ReleaseDetainedLicenseDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid release data.");

            ReleaseDetainedLicenseResultDTO result =
                await _business.ReleaseDetainedLicenseAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
