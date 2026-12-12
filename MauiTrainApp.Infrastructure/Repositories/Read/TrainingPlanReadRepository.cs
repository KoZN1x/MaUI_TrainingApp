using MauiTrainApp.Domain.Interfaces;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Infrastructure.Database;
using MauiTrainApp.Infrastructure.Records;
using MauiTrainApp.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace MauiTrainApp.Infrastructure.Repositories.Read
{
    internal sealed class TrainingPlanReadRepository
        : ReadRepositoryBase<TrainingPlanRecord, TrainingPlanListItemReadModel, TrainingPlanDetailsReadModel>,
          ITrainingPlanReadRepository
    {
        public TrainingPlanReadRepository(MauiTrainAppDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override async Task<IReadOnlyCollection<TrainingPlanListItemReadModel>> ListAsync(
            IQueryable<TrainingPlanRecord> query,
            CancellationToken cancellationToken)
        {
            var trainingPlans = await query
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.ScheduleMask,
                    ExerciseSetCount = x.ExerciseSets.Count
                })
                .ToListAsync(cancellationToken);

            return [.. trainingPlans.Select(x => new TrainingPlanListItemReadModel(
                x.Id,
                x.Name,
                x.ExerciseSetCount,
                WeekSchedule.FromMask(x.ScheduleMask)))];
        }

        public async Task<IReadOnlyCollection<TrainingPlanDetailsReadModel>> GetAllDetailsAsync(
            CancellationToken cancellationToken = default)
        {
            var trainingPlans = await ProjectDetails(Query.OrderBy(x => x.Name)).ToListAsync(cancellationToken);

            return [.. trainingPlans.Select(ToDetails)];
        }

        protected override async Task<TrainingPlanDetailsReadModel?> DetailsAsync(
            IQueryable<TrainingPlanRecord> query,
            CancellationToken cancellationToken)
        {
            var trainingPlan = await ProjectDetails(query).FirstOrDefaultAsync(cancellationToken);

            return trainingPlan is null ? null : ToDetails(trainingPlan);
        }

        private static IQueryable<PlanDetailsRow> ProjectDetails(IQueryable<TrainingPlanRecord> query)
        {
            return query.Select(x => new PlanDetailsRow(
                x.Id,
                x.Name,
                x.ScheduleMask,
                x.ExerciseSets
                    .Select(exerciseSet => new ExerciseSetRow(
                        exerciseSet.Id,
                        exerciseSet.ExerciseRecordId,
                        exerciseSet.Exercise.Name,
                        exerciseSet.WorkingSets,
                        exerciseSet.CreatedAt,
                        exerciseSet.Position))
                    .ToList()));
        }

        private static TrainingPlanDetailsReadModel ToDetails(PlanDetailsRow row)
        {
            return new TrainingPlanDetailsReadModel(
                row.Id,
                row.Name,
                row.ExerciseSets.ToReadModels(),
                WeekSchedule.FromMask(row.ScheduleMask));
        }

        private sealed record PlanDetailsRow(Guid Id, string Name, int ScheduleMask, List<ExerciseSetRow> ExerciseSets);
    }
}
