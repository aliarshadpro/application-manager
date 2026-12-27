namespace AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

/// <summary>
/// Marker interface for command handlers that require transactional behavior with rollback support
/// </summary>
/// <typeparam name="TCommand">The command type</typeparam>
/// <typeparam name="TResponse">The response type</typeparam>
public interface ITransactionalCommandHandler<in TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}