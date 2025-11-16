using HospitalApplication.Domain.DomainModels;
using HospitalApplication.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

public class PatientDepartmentsController : Controller
{
    private readonly IDepartmentService _departmentService;
    private readonly IPatientDepartmentService _patientDepartmentService;

    public PatientDepartmentsController(IDepartmentService departmentService, IPatientDepartmentService patientDepartmentService)
    {
        _departmentService = departmentService;
        _patientDepartmentService = patientDepartmentService;
    }
    // GET: PatientDepartments/Create
    public IActionResult Create(Guid patientId)
    {
        ViewData["PatientId"] = patientId;
        ViewData["DepartmentId"] = new SelectList(_departmentService.GetAll(), "Id", "Name");
        return View();
    }

    // POST: PatientDepartments/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see h
    // ttp://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create([Bind("Id,PatientId,DepartmentId,DateAssigned")] PatientDepartment patientDepartment)
    {

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        _patientDepartmentService.AddPatientToDepartment(patientDepartment.PatientID, patientDepartment.DepartmentID, userId);
        return RedirectToAction(nameof(Index));
    }

    // POST: Registrations/Delete/5
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(Guid id)
    {
        return RedirectToAction(nameof(Index));
    }

}