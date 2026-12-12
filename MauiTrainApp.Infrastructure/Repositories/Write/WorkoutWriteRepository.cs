using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Infrastructure.Database;
using MauiTrainApp.Infrastructure.Interfaces;
using MauiTrainApp.Infrastructure.Records;
using MauiTrainApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace MauiTrainApp.Infrastructure.Repositories.Write
{
    internal sealed class WorkoutWriteRepository : WriteRepositoryBase<Workout, WorkoutRecord>
    {
        public WorkoutWriteRepository(
            IRecordMapper<Workout, WorkoutRecord> recordMapper,
            MauiTrainAppDbContext dbContext)
            : base(recordMapper, dbContext)
        {
        }

        protected override IQueryable<WorkoutRecord> Query => DbSet
            .Include(x => x.ExerciseSets)
            .ThenInclude(x => x.Exercise);

        protected override void Apply(WorkoutRecord tracked, WorkoutRecord incoming)
        {
            base.Apply(tracked, incoming);
            SyncChildren(tracked.ExerciseSets, incoming.ExerciseSets);
        }
    }
}
