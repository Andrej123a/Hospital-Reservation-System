using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApplication.Domain.DomainModels
{
    public class Treatment:BaseEntity
    {
        public DateTime DateAdminstered { get; set; } 
        public bool FollowUpRequired { get; set; }
        public Patient? Patient { get; set; }
        public Guid PatientID { get; set; }
    }
}
