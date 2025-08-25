using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatientVisitManager.Repositories.Interfaces;

namespace PatientVisitManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ActivityLogsController : ControllerBase
    {
        private readonly IActivityLogRepository _logRepo;

        public ActivityLogsController(IActivityLogRepository logRepo)
        {
            _logRepo = logRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _logRepo.GetAllLogsAsync();
            return Ok(logs);
        }
    }
}
