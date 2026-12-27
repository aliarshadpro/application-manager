using System.Transactions;

namespace AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

public interface ITransactionService
{
    TransactionScope CreateAsyncTransactionScope(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);
}