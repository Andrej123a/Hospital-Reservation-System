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
    public class DepartmentService : IDepartmentService
    {

        private readonly IRepository<Department> _DepartmentRepository;
            public DepartmentService(IRepository<Department> DepartmentRepository)
        {
            _DepartmentRepository=DepartmentRepository;
        }

        public Department DeleteById(Guid id)
        {
            var department = _DepartmentRepository.Get(selector: x => x, predicate: x => x.Id == id);
            return _DepartmentRepository.Delete(department);
        }

        public List<Department> GetAll()
        {
            return _DepartmentRepository.GetAll(selector: x => x).ToList();
        }

        public Department? GetById(Guid id)
        {
            return _DepartmentRepository.Get(selector: x=> x, predicate: x=> x.Id == id);
        }

        public Department Insert(Department department)
        {
            return _DepartmentRepository.Insert(department);
        }

        public Department Update(Department department)
        {
            return _DepartmentRepository.Update(department);
        }
    }
}
