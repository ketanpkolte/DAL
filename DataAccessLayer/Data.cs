// ==================================================
// DATABASE CONNECTION MANAGER
// ==================================================
using System.Data;
using System.Globalization;
using Oracle.ManagedDataAccess.Client;

namespace CQRS.Infrastructure.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
        Task<IDbConnection> CreateConnectionAsync();
    }

    public class ConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public ConnectionFactory(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public IDbConnection CreateConnection()
        {
            var connection = new OracleConnection(_connectionString);
            connection.Open();
            return connection;
        }

        public async Task<IDbConnection> CreateConnectionAsync()
        {
            var connection = new OracleConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }
    }

    // Base repository for common database operations
    public abstract class BaseRepository
    {
        protected readonly IDbConnectionFactory _connectionFactory;

        protected BaseRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        protected async Task<T> ExecuteScalarAsync<T>(string sql, object parameters)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var command = CreateCommand(sql, parameters, connection);
            var result = await ((OracleCommand)command).ExecuteScalarAsync();
            return (T)Convert.ChangeType(result, typeof(T));
            // return await ExecuteScalarCoreAsync<T>(command, ct);
        }

        // public async Task<T?> ExecuteScalarAsync<T>(OracleCommand command, CancellationToken ct = default)
        // {
        //     object? result = await command.ExecuteScalarAsync(ct).ConfigureAwait(false);

        //     if (result is null || result is DBNull)
        //         return default;

        //     var targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        //     return (T)Convert.ChangeType(result, targetType, CultureInfo.InvariantCulture);
        // }

        protected async Task<int> ExecuteNonQueryAsync(string sql, object parameters)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var command = CreateCommand(sql, parameters, connection);
            return await ((OracleCommand)command).ExecuteNonQueryAsync();
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, Func<IDataReader, T> mapper, object parameters)
        {
            var results = new List<T>();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var command = CreateCommand(sql, parameters, connection);
            using var reader = await ((OracleCommand)command).ExecuteReaderAsync();
            
            while (await reader.ReadAsync())
            {
                results.Add(mapper(reader));
            }
            
            return results;
        }

        protected async Task<T> QuerySingleAsync<T>(string sql, Func<IDataReader, T> mapper, object parameters)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var command = CreateCommand(sql, parameters, connection);
            using var reader = await ((OracleCommand)command).ExecuteReaderAsync();
            
            if (await reader.ReadAsync())
            {
                return mapper(reader);
            }
            return default(T);
        }

        private IDbCommand CreateCommand(string sql, object parameters, IDbConnection connection)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;
            
            if (parameters != null)
            {
                AddParameters(command, parameters);
            }
            
            return command;
        }

        private void AddParameters(IDbCommand command, object parameters)
        {
            var properties = parameters.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = $"@{prop.Name}";
                parameter.Value = prop.GetValue(parameters) ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
        }
    }
}