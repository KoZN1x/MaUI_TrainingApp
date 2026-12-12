using MauiTrainApp.Domain.Exceptions;

namespace MauiTrainApp.Domain.ValueObjects;

public record struct RepScheme
{
    public required byte Reps
    {
        get;
        init
        {
            if (value == 0)
            {
                throw new InvariantException(ErrorCodes.RepsZero);
            }

            field = value;
        }
    }
    public required double Weight
    {
        get;
        init
        {
            if (value < 0)
            {
                throw new InvariantException(ErrorCodes.WeightNegative);
            }

            field = value;
        }
    }
}
