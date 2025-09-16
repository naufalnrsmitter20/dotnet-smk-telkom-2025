namespace dotnet_smk_telkom_2025.Models;

public abstract class Base
{
    public Guid Id { get; set; }        // PK
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
