using Employee_Management.Models;
using System.Collections.Generic;

namespace Employee_Management.Repository
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        List<Employee> GetDeleted();

        void Add(Employee employee);
        void Update(Employee employee);

        void SoftDelete(int id);
        void Restore(int id);
    }
}
