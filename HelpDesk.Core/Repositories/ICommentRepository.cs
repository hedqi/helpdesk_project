using Project.Models;

namespace Project.Repositories;

public interface ICommentRepository
{
    Task<IReadOnlyList<Comment>> GetByRequestIdAsync(
        int requestId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Comment comment,
        CancellationToken cancellationToken = default);
}
