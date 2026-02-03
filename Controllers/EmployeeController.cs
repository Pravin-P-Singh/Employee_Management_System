using Employee_Management.Models;
using Employee_Management.Services;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        // ===================== LIST =====================
        public IActionResult Index()
        {
            var employees = _service.GetAll();
            return View(employees);
        }

        // ===================== CREATE =====================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            _service.Add(employee);
            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT =====================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _service.GetAll().FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            _service.Update(employee);
            return RedirectToAction(nameof(Index));
        }

        // ===================== SOFT DELETE =====================
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // ===================== DELETED LIST =====================
        public IActionResult Deleted()
        {
            var deletedEmployees = _service.GetDeleted();
            return View(deletedEmployees);
        }

        // ===================== RESTORE =====================
        public IActionResult Restore(int id)
        {
            _service.Restore(id);
            return RedirectToAction(nameof(Deleted));
        }
    }
}
