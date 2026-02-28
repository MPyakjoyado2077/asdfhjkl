namespace Domain.Entities;

public class StudentGroup
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string Status { get; set; } = string.Empty;
}
