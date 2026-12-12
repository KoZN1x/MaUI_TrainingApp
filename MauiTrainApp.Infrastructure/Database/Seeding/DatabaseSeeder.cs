using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Enums;
using MauiTrainApp.Domain.Interfaces;
using MauiTrainApp.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace MauiTrainApp.Infrastructure.Database.Seeding
{
    internal sealed class DatabaseSeeder
    {
        private readonly MauiTrainAppDbContext _dbContext;
        private readonly IWriteRepository<Exercise> _exercises;
        private readonly IWriteRepository<TrainingPlan> _trainingPlans;

        public DatabaseSeeder(
            MauiTrainAppDbContext dbContext,
            IWriteRepository<Exercise> exercises,
            IWriteRepository<TrainingPlan> trainingPlans)
        {
            _dbContext = dbContext;
            _exercises = exercises;
            _trainingPlans = trainingPlans;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            await SeedCoreAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        private async Task SeedCoreAsync(CancellationToken cancellationToken)
        {
            if (await _dbContext.Exercises.AnyAsync(cancellationToken)
                || await _dbContext.TrainingPlans.AnyAsync(cancellationToken))
            {
                await BackfillMuscleGroupsAsync(cancellationToken);
                await BackfillCatalogAsync(cancellationToken);

                return;
            }

            var exercises = await SeedExercisesAsync(cancellationToken);

            foreach (var plan in SeedPlans.All)
            {
                var exerciseSets = plan.ExerciseSets
                    .Select(x => new ExerciseSet(exercises[x.ExerciseName], WorkingSets(x)))
                    .ToList();

                await _trainingPlans.AddAsync(new TrainingPlan(plan.Name, exerciseSets), cancellationToken);
            }

            await SetCatalogVersionAsync(SeedCatalog.Version, cancellationToken);
        }

        /// <summary>
        /// Adds exercises that joined the catalog after this database was seeded. Runs once per catalog version,
        /// so an exercise the user deleted or renamed afterwards is not brought back on the next start.
        /// </summary>
        private async Task BackfillCatalogAsync(CancellationToken cancellationToken)
        {
            // Databases seeded before versioning carry 0, but already hold the first catalog.
            var version = Math.Max(await GetCatalogVersionAsync(cancellationToken), 1);

            if (version >= SeedCatalog.Version)
            {
                return;
            }

            var stored = (await _dbContext.Exercises.Select(x => x.Name).ToListAsync(cancellationToken))
                .Select(SeedCatalog.Normalize)
                .ToHashSet();

            foreach (var seed in SeedCatalog.Exercises.Where(x => x.Since > version))
            {
                if (seed.AllNames.Any(name => stored.Contains(SeedCatalog.Normalize(name))))
                {
                    continue;
                }

                await _exercises.AddAsync(
                    new Exercise(seed.Name, seed.Description, seed.MuscleGroup),
                    cancellationToken);
            }

            await SetCatalogVersionAsync(SeedCatalog.Version, cancellationToken);
        }

        private async Task<int> GetCatalogVersionAsync(CancellationToken cancellationToken)
        {
            return Convert.ToInt32(await ExecutePragmaAsync("PRAGMA user_version", cancellationToken));
        }

        private Task SetCatalogVersionAsync(int version, CancellationToken cancellationToken)
        {
            // PRAGMA takes no parameters; the value is an int, so inlining it is safe.
            return ExecutePragmaAsync($"PRAGMA user_version = {version:D}", cancellationToken);
        }

        private async Task<object?> ExecutePragmaAsync(string pragma, CancellationToken cancellationToken)
        {
            await _dbContext.Database.OpenConnectionAsync(cancellationToken);

            try
            {
                await using var command = _dbContext.Database.GetDbConnection().CreateCommand();
                command.CommandText = pragma;
                command.Transaction = _dbContext.Database.CurrentTransaction?.GetDbTransaction();

                return await command.ExecuteScalarAsync(cancellationToken);
            }
            finally
            {
                await _dbContext.Database.CloseConnectionAsync();
            }
        }

        private async Task BackfillMuscleGroupsAsync(CancellationToken cancellationToken)
        {
            var untagged = await _dbContext.Exercises
                .Where(x => x.MuscleGroup == MuscleGroup.Other)
                .ToListAsync(cancellationToken);

            var updated = false;

            foreach (var record in untagged)
            {
                var muscleGroup = SeedCatalog.Find(record.Name)?.MuscleGroup ?? MuscleGroup.Other;

                if (muscleGroup == MuscleGroup.Other)
                {
                    continue;
                }

                _dbContext.Entry(record).Property(x => x.MuscleGroup).CurrentValue = muscleGroup;
                updated = true;
            }

            if (updated)
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task<Dictionary<string, Exercise>> SeedExercisesAsync(CancellationToken cancellationToken)
        {
            var exercises = new Dictionary<string, Exercise>(SeedCatalog.Exercises.Count);

            foreach (var seed in SeedCatalog.Exercises)
            {
                var exercise = await _exercises.AddAsync(
                    new Exercise(seed.Name, seed.Description, seed.MuscleGroup),
                    cancellationToken);

                exercises.Add(seed.Name, exercise);
            }

            return exercises;
        }

        private static IEnumerable<WorkingSet> WorkingSets(SeedWorkingSet seed)
        {
            return Enumerable
                .Range(0, seed.Sets)
                .Select(_ => new WorkingSet
                {
                    RepScheme = new RepScheme
                    {
                        Reps = seed.Reps,
                        Weight = seed.Weight
                    }
                });
        }
    }
}
