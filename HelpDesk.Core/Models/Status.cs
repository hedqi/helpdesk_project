using System;
using System.Collections.Generic;

namespace Project.Models;

public partial class Status
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    public virtual ICollection<StatusHistory> StatusHistoryFromStatuses { get; set; } = new List<StatusHistory>();

    public virtual ICollection<StatusHistory> StatusHistoryToStatuses { get; set; } = new List<StatusHistory>();
}
