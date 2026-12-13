namespace Project.Repositories;

public enum EmployeeSoftDeleteResult
{
    Deleted,
    NotFound,
    HasOpenRequests
}