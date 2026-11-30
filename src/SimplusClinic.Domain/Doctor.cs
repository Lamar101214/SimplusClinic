using System.ComponentModel.DataAnnotations;

namespace SimplusClinic.Domain;

public sealed class Doctor : Entity
{
    // Core legal name fields (First and Last are required)
    [Required]
    [StringLength(80)]
    public string FirstName { get; set; } = "";

    [StringLength(80)]
    public string MiddleName { get; set; } = "";

    [Required]
    [StringLength(80)]
    public string LastName { get; set; } = "";

    // Residential address fields (City/Province is mandatory)
    [StringLength(30)]
    public string HouseNo { get; set; } = "";

    [StringLength(120)]
    public string Street { get; set; } = "";

    [StringLength(100)]
    public string Municipality { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string CityProvince { get; set; } = "";

    [StringLength(15)]
    public string ZipCode { get; set; } = "";

    // Demographic details
    public DateTime DateOfBirth { get; set; } = DateTime.Today;

    [Required]
    [StringLength(30)]
    public string Gender { get; set; } = "Prefer not to say";

    // Optional contact channels
    [StringLength(30)]
    public string MobileNumber { get; set; } = "";

    [StringLength(30)]
    public string LandlineNumber { get; set; } = "";

    [StringLength(254)]
    public string EmailAddress { get; set; } = "";

    // Medical credentials required for scheduling and clinical assignment
    [Required]
    [StringLength(120)]
    public string Specialization { get; set; } = "";

    [Required]
    [StringLength(60)]
    public string LicenseNumber { get; set; } = "";

    // Soft-delete flag to hide inactive doctors while preserving historical appointment/record links
    public bool IsArchived { get; set; }

    // Combines non-empty name parts into a single display string
    public string FullName => string.Join(" ",
        new[] { FirstName, MiddleName, LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));

    // Formats all populated address components into a comma-separated Philippine address
    public string FullAddress => string.Join(", ",
        new[]
        {
            string.Join(" ", new[] { HouseNo, Street }.Where(x => !string.IsNullOrWhiteSpace(x))),
            Municipality,
            CityProvince,
            ZipCode,
            "Philippines"
        }
        .Where(x => !string.IsNullOrWhiteSpace(x)));
}