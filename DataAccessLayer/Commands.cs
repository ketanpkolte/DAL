// ==================================================
// COMMANDS AND COMMAND HANDLERS
// ==================================================

namespace CQRS.Application.Commands
{
    using CQRS.Infrastructure;
    using CQRS.Infrastructure.Data;

    // User Commands
    public class CreateUserCommand : ICommand
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class UpdateUserCommand : ICommand
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class DeleteUserCommand : ICommand
    {
        public int Id { get; set; }
    }

    // Command Handlers
    public class CreateUserCommandHandler : BaseRepository, ICommandHandler<CreateUserCommand>
    {
        public CreateUserCommandHandler(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

        public async Task ExecuteAsync(CreateUserCommand command)
        {
            const string sql = @"
                INSERT INTO Users (Name, Email, CreatedAt, IsActive) 
                VALUES (@Name, @Email, @CreatedAt, @IsActive)";

            await ExecuteNonQueryAsync(sql, new
            {
                Name = command.Name,
                Email = command.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
        }
    }

    public class UpdateUserCommandHandler : BaseRepository, ICommandHandler<UpdateUserCommand>
    {
        public UpdateUserCommandHandler(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

        public async Task ExecuteAsync(UpdateUserCommand command)
        {
            const string sql = @"
                UPDATE Users 
                SET Name = @Name, Email = @Email 
                WHERE Id = @Id";

            await ExecuteNonQueryAsync(sql, new
            {
                Id = command.Id,
                Name = command.Name,
                Email = command.Email
            });
        }
    }

    public class DeleteUserCommandHandler : BaseRepository, ICommandHandler<DeleteUserCommand>
    {
        public DeleteUserCommandHandler(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

        public async Task ExecuteAsync(DeleteUserCommand command)
        {
            const string sql = "DELETE FROM Users WHERE Id = @Id";
            await ExecuteNonQueryAsync(sql, new { Id = command.Id });
        }
    }
}
