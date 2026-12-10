
using DVLDBusiness;
using DVLDShared.DTOs.Drivers;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/Driver")]
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly clsDriverBusiness _business;

        public DriverController(clsDriverBusiness business)
        {
            _business = business;
        }

        [HttpGet("all", Name = "GetAllDrivers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DriverListDTO>>>
            GetAllDrivers()
        {
            List<DriverListDTO> drivers =
                await _business.GetAllDriversAsync();

            return Ok(drivers);
        }

        [HttpGet("{id:int}", Name = "GetDriverByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DriverInfoDTO>>
            GetDriverByID(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Driver ID.");

            DriverInfoDTO? driver =
                await _business.GetDriverInfoByDriverIDAsync(id);

            if (driver == null)
                return NotFound("Driver was not found.");

            return Ok(driver);
        }

        [HttpGet("by-person/{personID:int}",
            Name = "GetDriverByPersonID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DriverInfoDTO>>
            GetDriverByPersonID(int personID)
        {
            if (personID <= 0)
                return BadRequest("Invalid Person ID.");

            DriverInfoDTO? driver =
                await _business.GetDriverInfoByPersonIDAsync(personID);

            if (driver == null)
                return NotFound("Driver was not found.");

            return Ok(driver);
        }

        [HttpGet("{driverID:int}/licenses/local",
            Name = "GetDriverLicenses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<LocalLicenseHistoryDTO>>>
            GetDriverLicenses(int driverID)
        {
            if (driverID <= 0)
                return BadRequest("Invalid Driver ID.");

            DriverInfoDTO? driver =
                await _business.GetDriverInfoByDriverIDAsync(driverID);

            if (driver == null)
                return NotFound("Driver was not found.");

            List<LocalLicenseHistoryDTO> licenses =
                await _business.GetDriverLicensesAsync(driverID);

            return Ok(licenses);
        }

        [HttpGet("{driverID:int}/licenses/international",
            Name = "GetDriverInternationalLicenses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<InternationalLicenseHistoryDTO>>>
            GetDriverInternationalLicenses(int driverID)
        {
            if (driverID <= 0)
                return BadRequest("Invalid Driver ID.");

            DriverInfoDTO? driver =
                await _business.GetDriverInfoByDriverIDAsync(driverID);

            if (driver == null)
                return NotFound("Driver was not found.");

            List<InternationalLicenseHistoryDTO> licenses =
                await _business.GetDriverInternationalLicensesAsync(driverID);

            return Ok(licenses);
        }
    }
}
