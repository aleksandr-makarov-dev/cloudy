namespace Cloudy.Domain;

public sealed class Resource : Entity
{
    public required string Key { get; set; }
    public required string Name { get; set; }
    public required string MimeType { get; set; }
    public long Size { get; set; }
    public DateTime CreatedAt { get; set; }
}