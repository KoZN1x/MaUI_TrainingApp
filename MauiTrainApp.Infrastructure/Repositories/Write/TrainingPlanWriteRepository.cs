using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Infrastructure.Database;
using MauiTrainApp.Infrastructure.Interfaces;
using MauiTrainApp.Infrastructure.Records;
using MauiTrainApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace MauiTrainApp.Infrastructure.Repositories.Write
{
    internal sealed class TrainingPlanWriteRepository : WriteRepositoryBase<TrainingPlan, TrainingPlanRecord>
    {
        public TrainingPlanWriteRepository(
            IRecordMapper<TrainingPlan, TrainingPlanRecord> recordMapper,
            MauiTrainAppDbContext dbContext)
            : base(recordMapper, dbContext)
        {
        }

        protected override IQueryable<TrainingPlanRecord> Query => DbSet
            .Include(x => x.ExerciseSets)
            .ThenInclude(x => x.Exercise);

        protected override void Apply(TrainingPlanRecord tracked, TrainingPlanRecord incoming)
        {
            base.Apply(tracked, incoming);
            SyncChildren(tracked.ExerciseSets, incoming.ExerciseSets);
        }
    }
}
