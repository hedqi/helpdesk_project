using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project.Models;
using Project.Repositories;

namespace Project.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<TicketsdbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();

        return services;
    }
}
