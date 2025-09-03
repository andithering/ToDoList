namespace TodoListApp.Entities;

public class SubTaskEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Descricao { get; set; } = string.Empty;
    public string Responsavel { get; set; } = string.Empty;
    public string Status { get; set; } = "A Fazer";
}
