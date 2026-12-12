using MauiTrainApp.Domain.Entities.Base;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.ValueObjects;

namespace MauiTrainApp.Domain.Entities
{
    public sealed class ExerciseSet : BaseEntity
    {
        private readonly List<WorkingSet> _workingSets = [];

        public ExerciseSet(Exercise exercise, IEnumerable<WorkingSet>? workingSets = null)
        {
            ArgumentNullException.ThrowIfNull(exercise);

            Exercise = exercise;

            if (workingSets is not null)
            {
                _workingSets.AddRange(workingSets);
            }
        }

        #region Properties

        public Exercise Exercise { get; private set; }

        public IReadOnlyCollection<WorkingSet> WorkingSets => _workingSets.AsReadOnly();

        public bool IsCompleted => _workingSets.Count > 0 && _workingSets.All(x => x.IsCompleted);

        public double CompletedVolume => _workingSets
            .Where(x => x.IsCompleted)
            .Sum(x => x.RepScheme.Reps * x.RepScheme.Weight);

        #endregion

        #region Methods

        public void SetExercise(Exercise exercise)
        {
            ArgumentNullException.ThrowIfNull(exercise);

            Exercise = exercise;

            SetUpdatedTime();
        }

        public void ReplaceWorkingSets(IEnumerable<WorkingSet> workingSets)
        {
            ArgumentNullException.ThrowIfNull(workingSets);

            _workingSets.Clear();
            _workingSets.AddRange(workingSets);

            SetUpdatedTime();
        }

        public void AddWorkingSet(WorkingSet workingSet)
        {
            _workingSets.Add(workingSet);

            SetUpdatedTime();
        }

        public void RemoveWorkingSetAt(int index)
        {
            _workingSets.RemoveAt(EnsureIndex(index));

            SetUpdatedTime();
        }

        public void UpdateWorkingSet(int index, byte reps, double weight)
        {
            var current = _workingSets[EnsureIndex(index)];

            _workingSets[index] = current with
            {
                RepScheme = new RepScheme { Reps = reps, Weight = weight }
            };

            SetUpdatedTime();
        }

        public int RepeatLastWorkingSet(byte fallbackReps)
        {
            var last = _workingSets.LastOrDefault();

            _workingSets.Add(new WorkingSet
            {
                RepScheme = new RepScheme
                {
                    Reps = last.RepScheme.Reps == 0 ? fallbackReps : last.RepScheme.Reps,
                    Weight = last.RepScheme.Weight
                }
            });

            SetUpdatedTime();

            return _workingSets.Count - 1;
        }

        public void CompleteWorkingSet(int index)
        {
            _workingSets[EnsureIndex(index)] = _workingSets[EnsureIndex(index)].Complete();

            SetUpdatedTime();
        }

        public void ResetWorkingSet(int index)
        {
            _workingSets[EnsureIndex(index)] = _workingSets[EnsureIndex(index)].Reset();

            SetUpdatedTime();
        }

        public void Complete()
        {
            if (_workingSets.Count == 0)
            {
                throw new InvariantException("Exercise set without working sets couldn't be completed");
            }

            for (var index = 0; index < _workingSets.Count; index++)
            {
                _workingSets[index] = _workingSets[index].Complete();
            }

            SetUpdatedTime();
        }

        private int EnsureIndex(int index)
        {
            if (index < 0 || index >= _workingSets.Count)
            {
                throw new InvariantException($"Working set index {index} is out of range");
            }

            return index;
        }

        #endregion
    }
}
