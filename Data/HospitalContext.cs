using Microsoft.EntityFrameworkCore;
using PatientWebAPI.Models;

namespace PatientWebAPI.Data
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
    }
}
