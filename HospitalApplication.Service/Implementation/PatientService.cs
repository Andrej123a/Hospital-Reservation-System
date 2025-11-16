using HospitalApplication.Domain.DomainModels;
using HospitalApplication.Repository.Interface;
using HospitalApplication.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApplication.Service.Implementation
{
    public class PatientService : IPatientService
    {
        private readonly IRepository<Patient> _PatientRepository;

        public PatientService(IRepository<Patient> patientRepository)
        {
            _PatientRepository = patientRepository;
        }

        public Patient DeleteById(Guid id)
        {
            var patient = _PatientRepository.Get(selector: x => x, predicate: x => x.Id == id);
            return _PatientRepository.Delete(patient);
        }

        public List<Patient> GetAll()
        {
            return _PatientRepository.GetAll(selector: x => x).ToList();
        }

        public Patient? GetById(Guid id)
        {
            return _PatientRepository.Get(selector: x => x, predicate: x => x.Id == id);
        }

        public Patient Insert(Patient patient)
        {

            return _PatientRepository.Insert(patient);
        }

        public Patient Update(Patient patient)
        {
            return _PatientRepository.Update(patient);
        }
    }
}
