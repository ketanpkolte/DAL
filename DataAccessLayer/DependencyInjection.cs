// ==================================================
// DEPENDENCY INJECTION SETUP
// ==================================================

namespace CQRS.Infrastructure.DI
{
    using Microsoft.Extensions.DependencyInjection;
    using CQRS.Application.Commands;
    using CQRS.Application.Queries;
    using CQRS.Infrastructure.Bus;
    using CQRS.Infrastructure.Data;
    using CQRS.Domain.Models;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCQRS(this IServiceCollection services, string connectionString)
        {
            // Register connection factory
            services.AddSingleton<IDbConnectionFactory>(provider =>
                new ConnectionFactory(connectionString));

            // Register buses
            services.AddScoped<ICommandBus, CommandBus>();
            services.AddScoped<IQueryBus, QueryBus>();

            // Register command handlers
            services.AddScoped<ICommandHandler<CreateUserCommand>, CreateUserCommandHandler>();
            services.AddScoped<ICommandHandler<UpdateUserCommand>, UpdateUserCommandHandler>();
            services.AddScoped<ICommandHandler<DeleteUserCommand>, DeleteUserCommandHandler>();

            // Register query handlers
            services.AddScoped<IQueryHandler<GetUserByIdQuery, User>, GetUserByIdQueryHandler>();
            services.AddScoped<IQueryHandler<GetAllUsersQuery, IEnumerable<User>>, GetAllUsersQueryHandler>();

            return services;
        }
    }
}
