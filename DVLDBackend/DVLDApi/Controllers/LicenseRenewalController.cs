
using DVLDBusiness;
using DVLDShared.DTOs.LicenseRenewal;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/License")]
    [ApiController]
    public class LicenseRenewalController : ControllerBase
    {
        private readonly clsLicenseRenewalBusiness _business;

        public LicenseRenewalController(
            clsLicenseRenewalBusiness business)
        {
            _business = business;
        }

        [HttpGet("renewal-preview/{oldLicenseID:int}",
            Name = "GetRenewLicensePreview")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RenewLicensePreviewDTO>>
            GetRenewLicensePreview(int oldLicenseID)
        {
            if (oldLicenseID <= 0)
                return BadRequest("Invalid Old License ID.");

            RenewLicensePreviewDTO? preview =
                await _business.GetRenewLicensePreviewAsync(oldLicenseID);

            if (preview == null)
                return NotFound("License was not found.");

            return Ok(preview);
        }

        [HttpPost("renew", Name = "RenewDrivingLicense")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RenewDrivingLicenseResultDTO>>
            RenewDrivingLicense([FromBody] RenewDrivingLicenseDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid renewal data.");

            RenewDrivingLicenseResultDTO result =
                await _business.RenewDrivingLicenseAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Created(
                $"/api/License/{result.NewLicenseId}",
                result);
        }
    }
}
