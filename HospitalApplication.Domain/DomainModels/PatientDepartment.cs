using HospitalApplication.Domain.IdenitityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApplication.Domain.DomainModels
{
    public class PatientDepartment:BaseEntity
    {
        public DateTime DateAssigned { get; set; }
        public Patient? Patient { get; set; }
        public Guid PatientID { get; set; }

        public Department? Department { get; set; }
        public Guid DepartmentID { get; set; }

        public string? OwnerId { get; set; }
        public HospitalApplicationUser? Owner { get; set; }
    }
}
