using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;
using MauiTrainApp.Infrastructure.Interfaces;
using MauiTrainApp.Infrastructure.Records.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MauiTrainApp.Infrastructure.Repositories.Base
{
    internal abstract class WriteRepositoryBase<TEntity, TRecord> : IWriteRepository<TEntity>
        where TEntity : class, IEntity
        where TRecord : BaseRecord
    {
        protected WriteRepositoryBase(
            IRecordMapper<TEntity, TRecord> recordMapper,
            DbContext dbContext)
        {
            Mapper = recordMapper;
            DbContext = dbContext;
        }

        #region Properties

        protected IRecordMapper<TEntity, TRecord> Mapper { get; }

        protected DbContext DbContext { get; }

        protected DbSet<TRecord> DbSet => DbContext.Set<TRecord>();

        protected virtual IQueryable<TRecord> Query => DbSet;

        #endregion

        #region Methods

        public virtual async Task<TEntity> AddAsync(TEntity model, CancellationToken cancellationToken = default)
        {
            var record = Mapper.ToRecord(model);

            await SaveAsync(() => DbSet.Add(record), cancellationToken);

            return model;
        }

        public virtual async Task<TEntity> UpdateAsync(TEntity model, CancellationToken cancellationToken = default)
        {
            var incoming = Mapper.ToRecord(model);

            var tracked = DbSet.Local.FirstOrDefault(x => x.Id == incoming.Id)
                ?? await Query.FirstOrDefaultAsync(x => x.Id == incoming.Id, cancellationToken)
                ?? throw NotFoundException.For<TEntity>(incoming.Id);

            await SaveAsync(() => Apply(tracked, incoming), cancellationToken);

            return model;
        }

        public virtual async Task DeleteAsync(TEntity model, CancellationToken cancellationToken = default)
        {
            var record = await DbSet.FindAsync([model.Id], cancellationToken)
                ?? throw NotFoundException.For<TEntity>(model.Id);

            await SaveAsync(() => DbSet.Remove(record), cancellationToken);
        }

        public virtual Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        protected async Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TRecord, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            var record = await Query.FirstOrDefaultAsync(predicate, cancellationToken);

            return record is null ? null : Mapper.ToDomain(record);
        }

        protected virtual void Apply(TRecord tracked, TRecord incoming)
        {
            DbContext.Entry(tracked).CurrentValues.SetValues(incoming);
        }

        protected void SyncChildren<TChild>(ICollection<TChild> tracked, IEnumerable<TChild> incoming)
            where TChild : BaseRecord
        {
            var incomingById = incoming.ToDictionary(x => x.Id);

            foreach (var child in tracked.Where(x => !incomingById.ContainsKey(x.Id)).ToList())
            {
                DbContext.Remove(child);
            }

            var trackedById = tracked.ToDictionary(x => x.Id);

            foreach (var child in incomingById.Values)
            {
                if (trackedById.TryGetValue(child.Id, out var existing))
                {
                    DbContext.Entry(existing).CurrentValues.SetValues(child);
                }
                else
                {
                    tracked.Add(child);

                    // A child found through a navigation with its key already set would be tracked as Modified.
                    DbContext.Entry(child).State = EntityState.Added;
                }
            }
        }

        protected virtual Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return DbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task SaveAsync(Action stage, CancellationToken cancellationToken)
        {
            try
            {
                stage();

                await SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // The context may serve more commands: a failed write must not leave staged changes
                // for the next read to return or the next save to retry.
                DbContext.ChangeTracker.Clear();
                throw;
            }
        }

        #endregion
    }
}
