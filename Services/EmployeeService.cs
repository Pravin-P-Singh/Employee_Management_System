using Employee_Management.Models;
using Employee_Management.Repository;

namespace Employee_Management.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public List<Employee> GetAll()
        {
            return _repository.GetAll();
        }

        public List<Employee> GetDeleted()
        {
            return _repository.GetDeleted();
        }

        public void Add(Employee employee)
        {
            _repository.Add(employee);
        }

        public void Update(Employee employee)
        {
            _repository.Update(employee);
        }

        public void Delete(int id)
        {
            _repository.SoftDelete(id);
        }

        public void Restore(int id)
        {
            _repository.Restore(id);
        }
    }

}
