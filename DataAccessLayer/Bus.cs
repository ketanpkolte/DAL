// ==================================================
// CQRS BUS IMPLEMENTATIONS
// ==================================================

namespace CQRS.Infrastructure.Bus
{
    public class CommandBus : ICommandBus
    {
        private readonly IServiceProvider _serviceProvider;

        public CommandBus(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public async Task ExecuteAsync<TCommand>(TCommand command) where TCommand : ICommand
        {
            var handlerType = typeof(ICommandHandler<>).MakeGenericType(typeof(TCommand));
            var handler = _serviceProvider.GetService(handlerType);

            if (handler == null)
                throw new InvalidOperationException($"No handler found for command {typeof(TCommand).Name}");

            await ((ICommandHandler<TCommand>)handler).ExecuteAsync(command);
        }
    }

    public class QueryBus : IQueryBus
    {
        private readonly IServiceProvider _serviceProvider;

        public QueryBus(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public async Task<TResult> QueryAsync<TResult>(IQuery<TResult> query)
        {
            var queryType = query.GetType();
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResult));

            var handler = _serviceProvider.GetService(handlerType);
            if (handler == null)
                throw new InvalidOperationException($"No handler found for query {queryType.Name}");

            var method = handlerType.GetMethod("HandleAsync");
            if (method is null)
                throw new InvalidOperationException($"Method 'HandleAsync' not found on type '{handlerType.FullName}'.");


            var result = method.Invoke(handler, new object[] { query });
            if (result is null)
                throw new InvalidOperationException($"Method 'HandleAsync' returned null on type '{handlerType.FullName}'.");


            // var task = (Task<TResult>)method.Invoke(handler, new object[] { query });
            // return await task;
            var task = (Task<TResult>)result;
            return await task;
        }
    }
}
