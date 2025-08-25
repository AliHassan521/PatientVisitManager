using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Implementations;
using PatientVisitManager.Repositories.Interfaces;

namespace PatientVisitManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ReceptionistOrAdmin")]
    public class FeeController : ControllerBase
    {
        private readonly IFeeRepository _feeRepo;

        public FeeController(IFeeRepository feeRepo)
        {
            _feeRepo = feeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var fees = await _feeRepo.GetAllFeesAsync();
            return Ok(fees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var fee = await _feeRepo.GetFeeByIdAsync(id);
            if (fee == null) return NotFound();
            return Ok(fee);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateFeeDto dto)
        {
            var newId = await _feeRepo.AddFeeAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newId }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateFeeDto dto)
        {
            dto.FeeId = id;

            var updated = await _feeRepo.UpdateFeeAsync(dto);
            if (!updated)
                return NotFound(new { message = $"fee with ID {id} not found" });

            return Ok(new { message = "fee updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _feeRepo.DeleteFeeAsync(id);
            if (!deleted)
                return NotFound(new { message = $"fee with ID {id} not found" });

            return Ok(new { message = "fee deleted successfully" });
        }
    }
}
