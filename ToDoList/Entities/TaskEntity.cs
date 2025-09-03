namespace TodoListApp.Entities;

public class TaskEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public DateTime? DataPrevistaConclusao { get; set; }
    public string Prioridade { get; set; } = "Média"; // Baixa, Média, Alta
    public string Observacao { get; set; } = string.Empty;
    public string Status { get; set; } = "A Fazer"; // A Fazer, Em Andamento, Concluído

    public List<SubTaskEntity> Subtarefas { get; set; } = new();
}
