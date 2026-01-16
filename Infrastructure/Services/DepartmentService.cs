using Domain.Models;

namespace Infrastructure.Services;

public class DepartmentService
{
    private List<Department> departments=new List<Department>();
    public List<Department> GetDepartment()
    {
        return departments;
    }
    public void AddDepartments(Department department)
    {
        departments.Add(department);
    }
    public int CountDepartment()
    {
        return departments.Count;
    }
}
