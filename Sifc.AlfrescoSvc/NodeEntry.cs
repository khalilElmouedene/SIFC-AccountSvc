
public class NodeEntry
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string NodeType { get; set; } = null!;
    public bool IsFolder { get; set; }
    public bool IsFile { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public string CreatedByUser { get; set; } = null!;
    public string ModifiedByUser { get; set; } = null!;
    public List<string> AspectNames { get; set; } = new();
}

