// ==================================================
// QUERIES AND QUERY HANDLERS
// ==================================================

namespace CQRS.Application.Queries
{
    using System.Data;
    using CQRS.Domain.Models;
    using CQRS.Infrastructure;
    using CQRS.Infrastructure.Data;

    // User Queries
    public class GetUserByIdQuery : IQuery<User>
    {
        public int Id { get; set; }
    }

    public class GetAllUsersQuery : IQuery<IEnumerable<User>>
    {
        public bool? IsActive { get; set; }
    }

    public class GetUsersByEmailQuery : IQuery<IEnumerable<User>>
    {
        public string EmailDomain { get; set; } = "";
    }

    // Query Handlers
    public class GetUserByIdQueryHandler : BaseRepository, IQueryHandler<GetUserByIdQuery, User>
    {
        public GetUserByIdQueryHandler(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

        public async Task<User> HandleAsync(GetUserByIdQuery query)
        {
            const string sql = "SELECT Id, Name, Email, CreatedAt, IsActive FROM Users WHERE Id = @Id";

            return await QuerySingleAsync(sql, MapUser, new { Id = query.Id });
        }

        private User MapUser(IDataReader reader)  // Move to the next row
        {
            return new User
            {
                Id = reader.GetInt32(0), // Column index 0
                Name = reader.GetString(1),
                Email = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3),
                IsActive = reader.GetBoolean(4)
            };
        }
    }

    public class GetAllUsersQueryHandler : BaseRepository, IQueryHandler<GetAllUsersQuery, IEnumerable<User>>
    {
        public GetAllUsersQueryHandler(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

        public async Task<IEnumerable<User>> HandleAsync(GetAllUsersQuery query)
        {
            var sql = "SELECT Id, Name, Email, CreatedAt, IsActive FROM Users";
            var parameters = new object();

            if (query.IsActive.HasValue)
            {
                sql += " WHERE IsActive = @IsActive";
                parameters = new { IsActive = query.IsActive.Value };
            }

            return await QueryAsync(sql, MapUser, parameters);
        }

        private User MapUser(IDataReader reader)
        {
            // Benefits: resilient to column order changes.
            if (reader.HasColumn("EMAIL"))
            {
                var email = reader.GetStringOrNull("EMAIL");
            }
            return new User
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3),
                // IsActive = reader.GetBoolean(4)
                IsActive = reader.GetBoolean(4)
            };
        }
    }
    
    public static class DataRecordExtensions
    {
        public static bool HasColumn(this IDataRecord r, string name)
        {
            for (int i = 0; i < r.FieldCount; i++)
                if (string.Equals(r.GetName(i), name, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        public static string? GetStringOrNull(this IDataRecord r, string name)
        {
            int idx = r.GetOrdinal(name); // will throw if missing – decide if you want that
            return r.IsDBNull(idx) ? null : r.GetString(idx);
        }
    }
}

