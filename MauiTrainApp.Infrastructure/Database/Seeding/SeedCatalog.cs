using System.Text;
using MauiTrainApp.Domain.Enums;

namespace MauiTrainApp.Infrastructure.Database.Seeding
{
    internal static class SeedCatalog
    {
        /// <summary>
        /// Bump when exercises are added, and mark them with <see cref="SeedExercise.Since"/> set to the new value:
        /// existing databases get them once on the next start.
        /// </summary>
        public const int Version = 2;

        public const string SmithSquat = "Присед в Смите";
        public const string DumbbellBenchPress = "Жим гантелей лёжа";
        public const string LatPulldown = "Тяга верхнего блока к груди";
        public const string ReverseGripPulldown = "Тяга верхнего блока обратным хватом";
        public const string LateralRaise = "Махи гантелями в стороны";
        public const string RomanianDeadlift = "Румынская тяга";
        public const string LegPress = "Жим ногами";
        public const string InclineDumbbellPress = "Жим гантелей на наклонной";
        public const string SeatedRow = "Тяга нижнего блока к поясу";
        public const string SeatedShoulderPress = "Жим гантелей сидя вверх";
        public const string BarbellCurl = "Штанга на бицепс";
        public const string RearDeltFly = "Разводки гантелей в наклоне на заднюю дельту";
        public const string LyingLegCurl = "Сгибание ног лёжа";
        public const string TricepsRopePushdown = "Канат на трицепс";
        public const string StandingCalfRaise = "Подъёмы на носки стоя";
        public const string Crunches = "Скручивания";
        public const string ChestFly = "Разводки на грудь";
        public const string BarbellBenchPress = "Жим штанги лёжа";
        public const string BarbellSquat = "Присед со штангой";
        public const string TBarRow = "Тяга Т-грифа в наклоне";
        public const string LegExtension = "Разгибания ног";
        public const string MachineCalfRaise = "Подъёмы на носки в тренажёре";
        public const string FrontRaise = "Махи гантелями вперёд";
        public const string MachineRearDeltFly = "Разводка в тренажёре \"Бабочка\" на заднюю дельту";
        public const string PecDeck = "Разводка на грудь в тренажёре \"Бабочка\"";
        public const string DumbbellCurl = "Гантели на бицепс";
        public const string HammerCurl = "Молотки с гантелями";
        public const string FrenchPress = "Французский жим";
        public const string Dips = "Отжимания на брусьях";
        public const string PullUps = "Подтягивания";
        public const string BentOverRow = "Тяга штанги в наклоне";
        public const string OneArmDumbbellRow = "Тяга гантели одной рукой";
        public const string BackExtension = "Гиперэкстензия";
        public const string DumbbellLunges = "Выпады с гантелями";
        public const string HipThrust = "Ягодичный мостик";
        public const string FacePull = "Тяга каната к лицу";
        public const string HangingLegRaise = "Подъёмы ног в висе";

        private const string Base = "База. Отдых 2-3 мин. Прибавка +5 кг, когда все подходы на верхней границе с запасом 1-2.";
        private const string BaseDumbbell = "База. Отдых 2-3 мин. Прибавка +2,5 кг на руку, когда все подходы на верхней границе с запасом 1-2.";
        private const string Isolation = "Изоляция. Отдых 60-90 сек. Диапазон 10-15 повторов, прибавка +2,5 кг.";
        private const string LightIsolation = "Изоляция. Отдых 60-90 сек. Лёгкий вес, чистая техника.";
        private const string Bodyweight = "База. Отдых 2-3 мин. Сначала свой вес, затем прибавка +2,5 кг на поясе.";

        public static IReadOnlyCollection<SeedExercise> Exercises { get; } =
        [
            new(SmithSquat, Base, MuscleGroup.Legs),
            new(DumbbellBenchPress, BaseDumbbell, MuscleGroup.Chest),
            new(LatPulldown, Base, MuscleGroup.Back),
            new(ReverseGripPulldown, Base, MuscleGroup.Back),
            new(LateralRaise, Isolation, MuscleGroup.Shoulders),
            new(RomanianDeadlift, "База. Отдых 2-3 мин. Техника важнее веса, вес не гнать.", MuscleGroup.Legs),
            new(LegPress, Base, MuscleGroup.Legs),
            new(InclineDumbbellPress, "База. Отдых 2-3 мин. Диапазон 6-8 повторов, прибавка +2,5 кг на руку.", MuscleGroup.Chest),
            new(SeatedRow, Base, MuscleGroup.Back),
            new(SeatedShoulderPress, BaseDumbbell, MuscleGroup.Shoulders),
            new(BarbellCurl, Isolation, MuscleGroup.Arms),
            new(RearDeltFly, LightIsolation, MuscleGroup.Shoulders, Aliases: ["Разводки в наклоне на заднюю дельту"]),
            new(LyingLegCurl, Isolation, MuscleGroup.Legs),
            new(TricepsRopePushdown, Isolation, MuscleGroup.Arms),
            new(StandingCalfRaise, Isolation, MuscleGroup.Legs),
            new(Crunches, Isolation, MuscleGroup.Core),
            new(ChestFly, Isolation, MuscleGroup.Chest),
            new(BarbellBenchPress, Base, MuscleGroup.Chest, Since: 2),
            new(BarbellSquat, Base, MuscleGroup.Legs, Since: 2),
            new(TBarRow, Base, MuscleGroup.Back, Since: 2),
            new(LegExtension, Isolation, MuscleGroup.Legs, Since: 2),
            new(MachineCalfRaise, Isolation, MuscleGroup.Legs, Since: 2, Aliases: ["Подъём на носки в тренажёре"]),
            new(FrontRaise, Isolation, MuscleGroup.Shoulders, Since: 2),
            new(MachineRearDeltFly, LightIsolation, MuscleGroup.Shoulders, Since: 2),
            new(PecDeck, Isolation, MuscleGroup.Chest, Since: 2),
            new(DumbbellCurl, Isolation, MuscleGroup.Arms, Since: 2),
            new(HammerCurl, Isolation, MuscleGroup.Arms, Since: 2),
            new(FrenchPress, Isolation, MuscleGroup.Arms, Since: 2),
            new(Dips, Bodyweight, MuscleGroup.Chest, Since: 2),
            new(PullUps, Bodyweight, MuscleGroup.Back, Since: 2),
            new(BentOverRow, Base, MuscleGroup.Back, Since: 2),
            new(OneArmDumbbellRow, BaseDumbbell, MuscleGroup.Back, Since: 2),
            new(BackExtension, Isolation, MuscleGroup.Back, Since: 2),
            new(DumbbellLunges, BaseDumbbell, MuscleGroup.Legs, Since: 2),
            new(HipThrust, Base, MuscleGroup.Legs, Since: 2),
            new(FacePull, LightIsolation, MuscleGroup.Shoulders, Since: 2),
            new(HangingLegRaise, "Изоляция. Отдых 60-90 сек. Без раскачки, диапазон 10-15 повторов.", MuscleGroup.Core, Since: 2)
        ];

        private static readonly Dictionary<string, SeedExercise> ByName = Exercises
            .SelectMany(seed => seed.AllNames.Select(name => (Key: Normalize(name), Seed: seed)))
            .ToDictionary(x => x.Key, x => x.Seed);

        public static SeedExercise? Find(string name)
        {
            return ByName.GetValueOrDefault(Normalize(name));
        }

        /// <summary>
        /// Folds the differences people make typing the same name: case, ё/е, quotes and extra spaces.
        /// </summary>
        public static string Normalize(string name)
        {
            var builder = new StringBuilder(name.Length);
            var pendingSpace = false;

            foreach (var c in name.Trim().ToLowerInvariant())
            {
                if (c is '"' or '\'' or '«' or '»' or '“' or '”' or '„')
                {
                    continue;
                }

                if (char.IsWhiteSpace(c))
                {
                    pendingSpace = true;
                    continue;
                }

                if (pendingSpace && builder.Length > 0)
                {
                    builder.Append(' ');
                }

                pendingSpace = false;
                builder.Append(c == 'ё' ? 'е' : c);
            }

            return builder.ToString();
        }
    }
}
