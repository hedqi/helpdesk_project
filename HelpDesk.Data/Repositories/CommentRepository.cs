using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Repositories;

public sealed class CommentRepository : ICommentRepository
{
    private readonly TicketsdbContext _context;

    public CommentRepository(TicketsdbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Comment>> GetByRequestIdAsync(
        int requestId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Comments
            .AsNoTracking()
            .Where(comment => comment.RequestId == requestId)
            .Include(comment => comment.Author)
            .OrderBy(comment => comment.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Comment comment,
        CancellationToken cancellationToken = default)
    {
        await _context.Comments.AddAsync(comment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
