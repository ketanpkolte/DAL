// ==================================================
// CORE INTERFACES AND BASE CLASSES
// ==================================================

namespace CQRS.Infrastructure
{
    // Command interfaces
    /// <summary>
    /// A Command is a simple object (DTO) that represents an intention to perform an action.
    /// A command is not responsible for execution. It simply describes what should happen.
    /// </summary>
    public interface ICommand { }

    public interface ICommandHandler<in TCommand> where TCommand : ICommand
    {
        Task ExecuteAsync(TCommand command);
    }

    // Query interfaces
    public interface IQuery<out TResult> { }

    public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
    {
        Task<TResult> HandleAsync(TQuery query);
    }

    // CQRS Bus interfaces
    /// <summary>
    /// The Command Bus pattern (also called Message Bus or Mediator pattern) is an architectural pattern 
    /// often used in CQRS and DDD
    /// to decouple the sender of a command from the handler that executes it.
    /// </summary>
    public interface ICommandBus
    {
        Task ExecuteAsync<TCommand>(TCommand command) where TCommand : ICommand;
    }

    public interface IQueryBus
    {
        Task<TResult> QueryAsync<TResult>(IQuery<TResult> query);
    }
}
