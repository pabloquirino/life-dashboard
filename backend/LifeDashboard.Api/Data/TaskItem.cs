namespace LifeDashboard.Api.Data;

// "TaskItem" para não confundir com System.Threading.Tasks.Task.
public class TaskItem
{
    public int Id { get; set; }

    public int GoalId { get; set; }
    public Goal? Goal { get; set; }

    public required string Title { get; set; }

    public TaskType Type { get; set; }

    public TaskFrequency Frequency { get; set; }

    // Usado quando Frequency = SpecificDays.
    public WeekDays Days { get; set; }

    // Usado quando Frequency = TimesPerWeek.
    public int? TimesPerWeek { get; set; }

    // Usados quando Type = Numeric (ex.: 150 g de proteína).
    public decimal? Target { get; set; }
    public string? Unit { get; set; }

    // Desativar em vez de excluir preserva o histórico de checks.
    public bool IsActive { get; set; } = true;
}
