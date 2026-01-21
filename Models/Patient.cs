using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatientWebAPI.Models
{
    public class Patient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PatientId { get; set; }


        [Required]
        [MaxLength(50)]
        public string Name { get; set; }


        [Range(1, 120)]
        public int Age { get; set; }


        [Required]
        public string BloodGroup { get; set; }
    }
}
