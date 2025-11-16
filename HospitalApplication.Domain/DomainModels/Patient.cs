using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApplication.Domain.DomainModels
{
    public class Patient : BaseEntity
    {
        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }

        [Required]
        public DateOnly DateOfBirth { get; set; }

        public DateOnly AdmissionDate { get; set; }

        public virtual ICollection<Treatment>? Treatments { get;set;}
        public virtual ICollection<PatientDepartment>? PatientDepartments { get; set; }

    }
}
