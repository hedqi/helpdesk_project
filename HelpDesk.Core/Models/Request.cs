using System;
using System.Collections.Generic;
using Project.Enums;

namespace Project.Models;

public partial class Request
{
    public int Id { get; set; }

    public int AuthorId { get; set; }

    public int EquipmentId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Priority Priority { get; set; }

    public int StatusId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public int? ExecutorId { get; set; }

    public DateTimeOffset? SlaDeadline { get; set; }

    public virtual Employee Author { get; set; } = null!;

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Equipment Equipment { get; set; } = null!;

    public virtual Employee? Executor { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}
