using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Models;

using TicketStatus = Project.Enums.Status;

namespace Project.Repositories
{
    public interface ITicketRepository
    {
        Task<IReadOnlyList<Request>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Request?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> AddAsync(Request request, CancellationToken cancellationToken = default);
        Task UpdateAsync(Request request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Request>> GetOverdueAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken = default);
        
        Task<int?> GetStatusIdAsync(TicketStatus status, CancellationToken cancellationToken = default);

        Task<TicketStatusChangedResult> ChangeStatusWithHistoryAsync(
            int requestId,
            int expectedCurrentStatusId,
            int newStatusId,
            int changedById,
            DateTimeOffset changedAtUtc,
            CancellationToken cancellationToken = default);
    }
}
