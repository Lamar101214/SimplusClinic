using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SimplusClinic.Domain;

public sealed class Address
{
    public string HouseNumber { get; set; } = "";
    public string Street { get; set; } = "";
    public string Subdivision { get; set; } = "";

    [Required(ErrorMessage = "Please select a region.")]
    public string Region { get; set; } = "";

    public string Province { get; set; } = "";

    [Required(ErrorMessage = "Please select a city or municipality.")]
    public string CityMunicipality { get; set; } = "";

    [Required(ErrorMessage = "Please select a barangay.")]
    public string Barangay { get; set; } = "";

    public string ZipCode { get; set; } = "";
    public string Country { get; set; } = "Philippines";

    // Philippine Standard Geographic Codes (PSGC) for hierarchical location tracking
    public string RegionCode { get; set; } = "";
    public string ProvinceCode { get; set; } = "";
    public string CityMunicipalityCode { get; set; } = "";
    public string BarangayCode { get; set; } = "";

    // Formats all non-empty address components into a single comma-separated string
    public string FullAddress
    {
        get
        {
            // Combine house number and street first without a comma between them
            string streetAddress = string.Join(" ",
                new[] { HouseNumber, Street }.Where(x => !string.IsNullOrWhiteSpace(x)));

            return string.Join(", ",
                new[]
                {
                    streetAddress,
                    Subdivision,
                    Barangay,
                    CityMunicipality,
                    Province,
                    Region,
                    ZipCode,
                    Country
                }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim()));
        }
    }

    // Verifies that the mandatory geographic levels (Region, City/Municipality, Barangay) are populated
    public bool IsValid()
        => !string.IsNullOrWhiteSpace(Region)
        && !string.IsNullOrWhiteSpace(CityMunicipality)
        && !string.IsNullOrWhiteSpace(Barangay);

    // Resets all address fields and PSGC codes back to their default state
    public void Clear()
    {
        HouseNumber = "";
        Street = "";
        Subdivision = "";
        Region = "";
        Province = "";
        CityMunicipality = "";
        Barangay = "";
        ZipCode = "";
        RegionCode = "";
        ProvinceCode = "";
        CityMunicipalityCode = "";
        BarangayCode = "";
        Country = "Philippines";
    }

    public override string ToString()
        => FullAddress;
}