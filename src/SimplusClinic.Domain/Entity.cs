namespace SimplusClinic.Domain;

public abstract class Entity
{
    // Primary key identifier assigned by the database
    public int Id { get; set; }

    // Optimistic concurrency token (rowversion) used to detect conflicting updates
    public byte[] Version { get; set; } = [];
}