namespace Employee_Management.Services
{
    using Employee_Management.Models;
    using System.Collections.Generic;

    public interface IEmployeeService
    {
        List<Employee> GetAll();
        List<Employee> GetDeleted();

        void Add(Employee employee);
        void Update(Employee employee);

        void Delete(int id);     // Soft delete
        void Restore(int id);    // Restore
    }

}
