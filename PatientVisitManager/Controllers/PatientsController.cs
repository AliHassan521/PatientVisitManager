using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PatientVisitManager.Repositories.Interfaces;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "ReceptionistOrAdmin")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientRepository _patientRepository;

        public PatientsController(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        // ✅ GET: api/patients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _patientRepository.GetAllPatientsAsync();
            return Ok(patients);
        }

        // ✅ GET: api/patients/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _patientRepository.GetPatientByIdAsync(id);
            if (patient == null)
                return NotFound(new { message = $"Patient with ID {id} not found" });

            return Ok(patient);
        }

        // ✅ POST: api/patients
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = await _patientRepository.AddPatientAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = newId },
                new { message = "Patient created successfully", patientId = newId });
        }

        // ✅ PUT: api/patients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientDto dto)
        {
            dto.PatientId = id; 

            var updated = await _patientRepository.UpdatePatientAsync(dto);
            if (!updated)
                return NotFound(new { message = $"Patient with ID {id} not found" });

            return Ok(new { message = "Patient updated successfully" });
        }
        
        // ✅ DELETE: api/patients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _patientRepository.DeletePatientAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Patient with ID {id} not found" });

            return Ok(new { message = "Patient deleted successfully" });
        }
    }
}
