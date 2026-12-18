namespace Model;
public class Agent : IDomainObject
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Faction { get; set; } = "";
    public string Attribute { get; set; } = "";
    public string Specialty { get; set; } = "";
    public string Rank { get; set; } = "A";
    public string ImageFile { get; set; } = "";
}
