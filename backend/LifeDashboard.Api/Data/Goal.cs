namespace LifeDashboard.Api.Data;

public class Goal
{
    public int Id { get; set; }

    public Area Area { get; set; }

    // Nome da área quando a meta foi criada; não muda se a área for renomeada depois.
    public required string AreaName { get; set; }

    public required string Title { get; set; }

    public DateOnly StartDate { get; set; }

    // A meta é considerada ativa até esta data (inclusive).
    public DateOnly EndDate { get; set; }

    // Opcionais: metas medidas por um número (ex.: peso de 70 para 75 kg).
    public decimal? StartValue { get; set; }
    public decimal? TargetValue { get; set; }
    public string? Unit { get; set; }

    public List<TaskItem> Tasks { get; set; } = [];
}
