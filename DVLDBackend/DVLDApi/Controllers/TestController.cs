
using DVLDBusiness;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Test;
using Microsoft.AspNetCore.Mvc;

namespace DVLDApi.Controllers
{
    [Route("api/Test")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly clsTestBusiness _business;

        public TestController(clsTestBusiness business)
        {
            _business = business;
        }

        [HttpGet("{id:int}", Name = "GetTestById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TestDTO>> GetTestById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Test ID.");

            TestDTO? test = await _business.GetTestInfoByIdAsync(id);

            if (test == null)
                return NotFound($"Test with ID {id} was not found.");

            return Ok(test);
        }

        [HttpGet("last/person/{personId:int}/license-class/{licenseClassId:int}/test-type/{testTypeId:int}",
            Name = "GetLastTest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TestDTO>> GetLastTest(
            int personId, int licenseClassId, int testTypeId)
        {
            if (personId <= 0 || licenseClassId <= 0 ||
                testTypeId < 1 || testTypeId > 3)
                return BadRequest("Invalid test search parameters.");

            TestDTO? test =
                await _business.GetLastTestByPersonAndTestTypeAndLicenseClassAsync(
                    personId, licenseClassId, testTypeId);

            if (test == null)
                return NotFound("No test found matching criteria.");

            return Ok(test);
        }

        [HttpGet(Name = "GetAllTests")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TestDTO>>> GetAllTests()
        {
            List<TestDTO> tests = await _business.GetAllTestsAsync();

            return Ok(tests);
        }

        [HttpGet("passed-count/{localDrivingId:int}",
            Name = "GetPassedTestCount")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<byte>> GetPassedTestCount(
            int localDrivingId)
        {
            if (localDrivingId <= 0)
                return BadRequest("Invalid Local Driving License Application ID.");

            byte count = await _business.GetPassedTestCountAsync(
                localDrivingId);

            return Ok(count);
        }

        [HttpGet("passed-all/{localDrivingId:int}",
            Name = "PassedAllTests")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> PassedAllTests(
            int localDrivingId)
        {
            if (localDrivingId <= 0)
                return BadRequest("Invalid Local Driving License Application ID.");

            bool passedAll = await _business.PassedAllTestsAsync(
                localDrivingId);

            return Ok(passedAll);
        }

        [HttpPost(Name = "AddNewTest")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            AddNewTest([FromBody] AddNewTestDTO testDTO)
        {
            if (testDTO == null)
                return BadRequest(new SuccessMessageResponseIdDTO(
                    false, "Invalid test data.", -1));

            SuccessMessageResponseIdDTO result =
                await _business.AddNewTestAsync(testDTO);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(
                nameof(GetTestById),
                new { id = result.ID },
                result);
        }

        [HttpPut(Name = "UpdateTest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessMessageResponseIdDTO>>
            UpdateTest([FromBody] UpdateTestDTO dto)
        {
            if (dto == null)
                return BadRequest(new SuccessMessageResponseIdDTO(
                    false, "Invalid test data.", -1));

            SuccessMessageResponseIdDTO result =
                await _business.UpdateTestAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
