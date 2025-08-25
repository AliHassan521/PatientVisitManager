using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PatientVisitManager.Repositories.Interfaces;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "ReceptionistOrAdmin")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorsController(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        // ✅ GET: api/doctors
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorRepository.GetAllDoctorsAsync();
            return Ok(doctors);
        }

        // ✅ GET: api/doctors/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _doctorRepository.GetDoctorByIdAsync(id);
            if (doctor == null)
                return NotFound(new { message = $"Doctor with ID {id} not found" });

            return Ok(doctor);
        }

        // ✅ POST: api/doctors
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = await _doctorRepository.AddDoctorAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = newId },
                new { message = "Doctor created successfully", doctorId = newId });
        }

        // ✅ PUT: api/doctors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDto dto)
        {
            dto.DoctorId = id;

            var updated = await _doctorRepository.UpdateDoctorAsync(dto);
            if (!updated)
                return NotFound(new { message = $"Doctor with ID {id} not found" });

            return Ok(new { message = "Doctor updated successfully" });
        }

        // ✅ DELETE: api/doctors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _doctorRepository.DeleteDoctorAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Doctor with ID {id} not found" });

            return Ok(new { message = "Doctor deleted successfully" });
        }
    }
}
