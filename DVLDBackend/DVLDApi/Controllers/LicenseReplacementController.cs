
using DVLDBusiness;
using DVLDShared.DTOs.LicenseReplacement;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/License")]
    [ApiController]
    public class LicenseReplacementController : ControllerBase
    {
        private readonly clsLicenseReplacementBusiness _business;

        public LicenseReplacementController(
            clsLicenseReplacementBusiness business)
        {
            _business = business;
        }

        [HttpGet("replacement-preview/{oldLicenseID:int}/{issueReason:int}",
            Name = "GetReplaceLicensePreview")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReplaceLicensePreviewDTO>>
            GetReplaceLicensePreview(int oldLicenseID, int issueReason)
        {
            if (oldLicenseID <= 0)
                return BadRequest("Invalid Old License ID.");

            if (issueReason != 3 && issueReason != 4)
                return BadRequest("Invalid Issue Reason.");

            ReplaceLicensePreviewDTO? preview =
                await _business.GetReplaceLicensePreviewAsync(
                    oldLicenseID, (byte)issueReason);

            if (preview == null)
                return NotFound("License was not found.");

            return Ok(preview);
        }

        [HttpPost("replace", Name = "ReplaceDrivingLicense")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ReplaceLicenseResultDTO>>
            ReplaceDrivingLicense([FromBody] ReplaceLicenseDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid replacement data.");

            ReplaceLicenseResultDTO result =
                await _business.ReplaceLicenseAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Created(
                $"/api/License/{result.NewLicenseId}",
                result);
        }
    }
}
