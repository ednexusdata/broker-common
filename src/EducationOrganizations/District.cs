namespace EdNexusData.Broker.Common.EducationOrganizations;

public class District
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string ShortName { get; set; } = default!;
    public string? Number { get; set; }

    public Address? Address { get; set; }

    public List<string> Domains { get; set; } = new();
    public string? Domain => Domains.FirstOrDefault();
    public string TimeZone { get; set; } = TimeZoneInfo.Local.Id;

    public ICollection<School>? Schools { get; set; }
}