using System;
using System.Collections.Generic;

namespace Project.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int RoleId { get; set; }

    public int DepartmentId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Request> RequestAuthors { get; set; } = new List<Request>();

    public virtual ICollection<Request> RequestExecutors { get; set; } = new List<Request>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}
