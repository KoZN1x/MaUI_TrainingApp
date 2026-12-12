using MauiTrainApp.Domain.Exceptions;

namespace MauiTrainApp.Domain.Entities.Base
{
    public abstract class ExerciseSetAggregate : BaseEntity
    {
        private readonly List<ExerciseSet> _exerciseSets = [];

        protected ExerciseSetAggregate(IEnumerable<ExerciseSet>? exerciseSets = null)
        {
            if (exerciseSets is not null)
            {
                Fill(exerciseSets);
            }
        }

        #region Properties

        public IReadOnlyCollection<ExerciseSet> ExerciseSets => _exerciseSets.AsReadOnly();

        #endregion

        #region Methods

        public void AddExerciseSet(ExerciseSet exerciseSet)
        {
            EnsureEditable();

            ArgumentNullException.ThrowIfNull(exerciseSet);

            if (_exerciseSets.Contains(exerciseSet))
            {
                throw new InvariantException(ErrorCodes.ExerciseSetAlreadyAdded, exerciseSet.Id);
            }

            _exerciseSets.Add(exerciseSet);

            SetUpdatedTime();
        }

        public void RemoveExerciseSet(ExerciseSet exerciseSet)
        {
            ArgumentNullException.ThrowIfNull(exerciseSet);

            RemoveExerciseSet(exerciseSet.Id);
        }

        public void RemoveExerciseSet(Guid exerciseSetId)
        {
            EnsureEditable();

            var index = IndexOf(exerciseSetId);

            _exerciseSets.RemoveAt(index);

            SetUpdatedTime();
        }

        public void MoveExerciseSet(Guid exerciseSetId, int newIndex)
        {
            EnsureEditable();

            if (newIndex < 0 || newIndex >= _exerciseSets.Count)
            {
                throw new InvariantException(ErrorCodes.ExerciseSetIndexOutOfRange, newIndex);
            }

            var index = IndexOf(exerciseSetId);

            if (index == newIndex)
            {
                return;
            }

            var exerciseSet = _exerciseSets[index];

            _exerciseSets.RemoveAt(index);
            _exerciseSets.Insert(newIndex, exerciseSet);

            SetUpdatedTime();
        }

        public ExerciseSet GetExerciseSet(Guid exerciseSetId)
        {
            return _exerciseSets.FirstOrDefault(x => x.Id == exerciseSetId)
                ?? throw new InvariantException(ErrorCodes.ExerciseSetNotFound, exerciseSetId, GetType().Name);
        }

        public ExerciseSet GetEditableExerciseSet(Guid exerciseSetId)
        {
            EnsureEditable();

            return GetExerciseSet(exerciseSetId);
        }

        protected virtual void EnsureEditable()
        {
        }

        public void ReplaceExerciseSets(IEnumerable<ExerciseSet> exerciseSets)
        {
            EnsureEditable();

            ArgumentNullException.ThrowIfNull(exerciseSets);

            _exerciseSets.Clear();
            Fill(exerciseSets);

            SetUpdatedTime();
        }

        private void Fill(IEnumerable<ExerciseSet> exerciseSets)
        {
            foreach (var exerciseSet in exerciseSets)
            {
                ArgumentNullException.ThrowIfNull(exerciseSet);

                if (_exerciseSets.Contains(exerciseSet))
                {
                    throw new InvariantException(ErrorCodes.ExerciseSetDuplicated, exerciseSet.Id);
                }

                _exerciseSets.Add(exerciseSet);
            }
        }

        private int IndexOf(Guid exerciseSetId)
        {
            var index = _exerciseSets.FindIndex(x => x.Id == exerciseSetId);

            if (index < 0)
            {
                throw new InvariantException(ErrorCodes.ExerciseSetNotFound, exerciseSetId, GetType().Name);
            }

            return index;
        }

        #endregion
    }
}
