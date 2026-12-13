using System;
using System.Collections.Generic;

namespace Project.Models;

public partial class Comment
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int AuthorId { get; set; }

    public string CommentText { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public virtual Employee Author { get; set; } = null!;

    public virtual Request Request { get; set; } = null!;
}
