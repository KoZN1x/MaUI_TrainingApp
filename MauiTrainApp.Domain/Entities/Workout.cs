using MauiTrainApp.Domain.Entities.Base;
using MauiTrainApp.Domain.Exceptions;

namespace MauiTrainApp.Domain.Entities
{
    public sealed class Workout : ExerciseSetAggregate
    {
        public Workout(
            DateOnly workoutDay,
            IEnumerable<ExerciseSet>? exerciseSets = null,
            Guid? trainingPlanId = null,
            TimeSpan? duration = null,
            DateTimeOffset? startedAt = null)
            : base(exerciseSets)
        {
            WorkoutDay = workoutDay;
            TrainingPlanId = trainingPlanId;
            Duration = EnsureDuration(duration);
            StartedAt = startedAt ?? DateTimeOffset.UtcNow;
        }

        public static readonly TimeSpan AbandonedAfter = TimeSpan.FromHours(12);

        #region Properties

        public DateOnly WorkoutDay { get; private set; }

        public Guid? TrainingPlanId { get; private set; }

        public TimeSpan? Duration { get; private set; }

        public DateTimeOffset StartedAt { get; private set; }

        public bool IsCompleted => ExerciseSets.Count > 0 && ExerciseSets.All(x => x.IsCompleted);

        public double TotalVolume => ExerciseSets.Sum(x => x.CompletedVolume);

        public bool HasCompletedWorkingSets =>
            ExerciseSets.Any(x => x.WorkingSets.Any(workingSet => workingSet.IsCompleted));

        public DateTimeOffset LastActivityAt
        {
            get
            {
                var last = StartedAt;

                if (UpdatedAt is { } updatedAt && updatedAt > last)
                {
                    last = updatedAt;
                }

                foreach (var exerciseSet in ExerciseSets)
                {
                    if (exerciseSet.UpdatedAt is { } setUpdatedAt && setUpdatedAt > last)
                    {
                        last = setUpdatedAt;
                    }
                }

                return last;
            }
        }

        #endregion

        #region Methods

        public void SetWorkoutDay(DateOnly workoutDay)
        {
            WorkoutDay = workoutDay;

            SetUpdatedTime();
        }

        public void SetTrainingPlan(TrainingPlan? trainingPlan)
        {
            TrainingPlanId = trainingPlan?.Id;

            SetUpdatedTime();
        }

        public void EnsureInProgress()
        {
            if (Duration is not null)
            {
                throw new InvariantException(ErrorCodes.WorkoutCompleted);
            }
        }

        protected override void EnsureEditable() => EnsureInProgress();

        public void CompleteAt(DateTimeOffset completedAt)
        {
            EnsureInProgress();

            if (completedAt < StartedAt)
            {
                throw new InvariantException(ErrorCodes.WorkoutCompletedBeforeStart);
            }

            SetDuration(completedAt - StartedAt);
        }

        public void CloseAbandoned() => CompleteAt(LastActivityAt);

        public void SetDuration(TimeSpan? duration)
        {
            Duration = EnsureDuration(duration);

            SetUpdatedTime();
        }

        private static TimeSpan? EnsureDuration(TimeSpan? duration)
        {
            if (duration is not null && duration.Value < TimeSpan.Zero)
            {
                throw new InvariantException(ErrorCodes.WorkoutDurationNegative);
            }

            return duration;
        }

        #endregion
    }
}
