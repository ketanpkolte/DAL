// ==================================================
// USAGE EXAMPLE
// ==================================================

namespace CQRS.Example
{
    using Microsoft.Extensions.DependencyInjection;
    using CQRS.Application.Commands;
    using CQRS.Application.Queries;
    using CQRS.Infrastructure;
    using CQRS.Infrastructure.DI;

    public class ExampleUsage
    {
        public static async Task Main(string[] args)
        {
            // Setup DI container
            var services = new ServiceCollection();
            services.AddCQRS("Server=localhost;Database=CQRSDemo;Integrated Security=true;");
            var serviceProvider = services.BuildServiceProvider();

            // Get buses
            var commandBus = serviceProvider.GetService<ICommandBus>();
            var queryBus = serviceProvider.GetService<IQueryBus>();

            // Execute commands
            await commandBus.ExecuteAsync(new CreateUserCommand 
            { 
                Name = "John Doe", 
                Email = "john@example.com" 
            });

            await commandBus.ExecuteAsync(new UpdateUserCommand 
            { 
                Id = 1, 
                Name = "John Smith", 
                Email = "johnsmith@example.com" 
            });

            // Execute queries
            var user = await queryBus.QueryAsync(new GetUserByIdQuery { Id = 1 });
            var userEmails = await queryBus.QueryAsync(new GetUsersByEmailQuery { EmailDomain = "@gmail.com" });
            var allUsers = await queryBus.QueryAsync(new GetAllUsersQuery { IsActive = true });

            Console.WriteLine($"Retrieved user: {user?.Name} ({user?.Email})");
            Console.WriteLine($"Total active users: {((IEnumerable<object>)allUsers).Count()}");
        }
    }
}