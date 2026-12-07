namespace LifeDashboard.Api.Data;

public enum Area
{
    Training,
    Diet,
    Study,
    Finance,
    Sleep,
    Custom,
}

public enum TaskType
{
    Check,   // feito ou não
    Numeric, // concluída ao atingir o alvo
}

public enum TaskFrequency
{
    Daily,
    SpecificDays,
    TimesPerWeek,
}

// [Flags] permite combinar dias num único valor: Monday | Wednesday | Friday.
// Cada dia é um bit (1, 2, 4, 8...), por isso a soma nunca se repete.
[Flags]
public enum WeekDays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64,
}
