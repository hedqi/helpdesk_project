using System;
using System.Collections.Generic;

namespace Project.Models;

public partial class StatusHistory
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int? FromStatusId { get; set; }

    public int ToStatusId { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    public int ChangedById { get; set; }

    public virtual Employee ChangedBy { get; set; } = null!;

    public virtual Status? FromStatus { get; set; }

    public virtual Request Request { get; set; } = null!;

    public virtual Status ToStatus { get; set; } = null!;
}
