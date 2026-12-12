using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MauiTrainApp.Tests.Common;

internal sealed class TransactionRecorder : DbTransactionInterceptor
{
    public int Commits { get; private set; }

    public void Clear() => Commits = 0;

    public override void TransactionCommitted(DbTransaction transaction, TransactionEndEventData eventData)
    {
        Commits++;
        base.TransactionCommitted(transaction, eventData);
    }

    public override Task TransactionCommittedAsync(
        DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        Commits++;
        return base.TransactionCommittedAsync(transaction, eventData, cancellationToken);
    }
}
