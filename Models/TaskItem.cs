namespace TaskOrganizer.Models;

public enum UrgencyLevel
{
    SuperUrgente,
    Urgente,
    Personalizado
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public UrgencyLevel Urgency { get; set; }
    public DateTime? DueDate { get; set; } // solo se usa cuando Urgency == Personalizado
    public bool IsCompleted { get; set; }

    // Campos opcionales
    public string? Quantity { get; set; }
    public string? ReportTo { get; set; }
    public string? RelatedEmails { get; set; }
    public string? RelatedPhones { get; set; }

    // Dueño de la tarea
    public string UserId { get; set; } = string.Empty;
}