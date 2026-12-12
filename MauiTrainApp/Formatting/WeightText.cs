namespace MauiTrainApp.Formatting
{
    public static class WeightText
    {
        public static string Format(double weight) => weight % 1 == 0 ? $"{weight:0}" : $"{weight:0.#}";
    }
}
