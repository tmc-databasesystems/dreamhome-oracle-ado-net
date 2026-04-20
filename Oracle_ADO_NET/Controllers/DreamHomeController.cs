using Microsoft.AspNetCore.Mvc;
using Oracle_ADO_NET.Services;

namespace Oracle_ADO_NET.Controllers
{
    /// <summary>
    /// DreamHome Controller class
    /// </summary>

    [ApiController]
    [Route("[controller]")]
    public class DreamHomeController : ControllerBase
    {

        private readonly IOracleServices _oracleServices;


        public DreamHomeController(IOracleServices oracleServices)
        {
            _oracleServices = oracleServices;
        }


        /// <summary>
        /// Get all branches using ADO.NET (connected layer)
        /// </summary>

        [HttpGet("GetAllBranches")]
        public async Task<IActionResult> GetAllBranches()
        {
            try
            {
                var branches = await _oracleServices.GetAllBranches();

                return Ok(branches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }


        /// <summary>
        /// Get all branches using ADO.NET (disconnected layer)
        /// </summary>

        [HttpGet("GetAllBranchesDisconnected")]
        public async Task<IActionResult> GetAllBranchesDisconnected()
        {
            try
            {
                var branches = await _oracleServices.GetAllBranchesDisconnected();

                return Ok(branches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }


        /// <summary>
        /// Get all branches using ADO.NET using the Micro-ORM Dapper
        /// </summary>

        [HttpGet("GetAllBranches-Dapper")]
        public async Task<IActionResult> GetAllBranchesDapper()
        {
            try
            {
                var branches = await _oracleServices.GetAllBranchesDapper();

                return Ok(branches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }

        }


        /// <summary>
        /// Get all properties managed by a given staffNo using ADO.NET using a stored procedure with JSON as the return type
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        [HttpGet("GetPropertiesByStaffNoJson")]
        public async Task<IActionResult> GetPropertiesByStaffNoJson(string staffNo)
        {
            try
            {
                var json = await _oracleServices.GetPropertiesByStaffNoJson(staffNo);

                return Content(json, "application/json");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }


        /// <summary>
        /// Get all properties managed by a given staffNo using ADO.NET using a stored procedure using SYS_REFCURSOR as the return type
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        [HttpGet("GetPropertiesByStaffNoRefCursor")]
        public async Task<IActionResult> GetPropertiesByStaffNoRefCursor(string staffNo)
        {
            try
            {
                var properties = await _oracleServices.GetPropertiesByStaffNoRefCursor(staffNo);

                return Ok(properties);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }


        /// <summary>
        /// Get count of properties managed by a given staffNo using ADO.NET using a function
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        [HttpGet("GetPropertyCountForStaff")]
        public async Task<IActionResult> GetPropertyCountForStaff(string staffNo)
        {
            try
            {
                int count = await _oracleServices.GetPropertyCountForStaff(staffNo);

                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }

    }
}
