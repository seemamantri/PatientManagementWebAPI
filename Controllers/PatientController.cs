using Microsoft.AspNetCore.Mvc;
using System.Linq;
using PatientWebAPI.Data;
using PatientWebAPI.Models;

namespace PatientWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly HospitalContext _context;

        public PatientController(HospitalContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddPatient(Patient patient)
        {
            _context.Patients.Add(patient);
            _context.SaveChanges();
            return Ok("Patient inserted successfully");
        }

        [HttpGet]
        public IActionResult GetPatients()
        {
            return Ok(_context.Patients.ToList());
        }
        
        
        [HttpPut("{id}")]
        public IActionResult UpdatePatient(int id, Patient patient)
        {
            if (id != patient.PatientId)
                return BadRequest();

            _context.Patients.Update(patient);
            _context.SaveChanges();

            return Ok("Patient updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePatient(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
                return NotFound();

            _context.Patients.Remove(patient);
            _context.SaveChanges();

            return Ok("Patient deleted successfully");
        }
        [HttpGet("{id}")]
        public IActionResult GetPatientById(int id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                return NotFound("Patient not found");

            return Ok(patient);
        }


    }
}
