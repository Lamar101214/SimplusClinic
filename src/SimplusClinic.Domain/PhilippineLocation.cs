namespace SimplusClinic.Domain;

public sealed class PhilippineLocation
{
    // Unique Philippine Standard Geographic Code (PSGC) identifier
    public string Code { get; set; } = "";

    // Official geographic name (e.g., region, province, city/municipality, or barangay)
    public string Name { get; set; } = "";

    // Administrative classification ("Region", "Province", "City", "Municipality", or "Barangay")
    public string Type { get; set; } = "";

    // PSGC code of the parent administrative division (null for top-level regions)
    public string? ParentCode { get; set; }
}