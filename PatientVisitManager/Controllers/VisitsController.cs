using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Implementations;
using PatientVisitManager.Repositories.Interfaces;

namespace PatientVisitManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "DoctorOrAdmin")]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitRepository _visitRepo;

        public VisitsController(IVisitRepository visitRepo)
        {
            _visitRepo = visitRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var visits = await _visitRepo.GetAllVisitsAsync();
            return Ok(visits);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var visit = await _visitRepo.GetVisitByIdAsync(id);
            if (visit == null) return NotFound(new { Message = "Visit not found" });
            return Ok(visit);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVisitDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var id = await _visitRepo.AddVisitAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, new { VisitId = id, Message = "Visit created successfully" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateVisitDto dto)
        {
            dto.VisitId = id;

            var updated = await _visitRepo.UpdateVisitAsync(dto);
            if (!updated)
                return NotFound(new { message = $"Visit with ID {id} not found" });

            return Ok(new { message = "Visit updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _visitRepo.DeleteVisitAsync(id);
            if (!success) return NotFound(new { Message = "Visit not found" });

            return Ok(new { Message = "Visit deleted successfully" });
        }
    }
}
