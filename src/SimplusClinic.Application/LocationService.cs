using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SimplusClinic.Domain;

namespace SimplusClinic.Application;

public sealed class LocationService
{
    private readonly List<PhilippineLocation> locations;

    public LocationService()
    {
        // Locate the embedded PSGC dataset inside the application's Resources directory
        string filePath = Path.Combine(AppContext.BaseDirectory, "Resources", "psgc.json");

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Philippine location dataset was not found.", filePath);

        try
        {
            // Deserialize the JSON dataset into memory for fast hierarchical lookups
            string json = File.ReadAllText(filePath);
            locations = JsonSerializer.Deserialize<List<PhilippineLocation>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<PhilippineLocation>();

            if (locations.Count == 0)
                throw new InvalidDataException("The Philippine location dataset is empty.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("The PSGC JSON file contains invalid data.", ex);
        }
    }

    // Returns the full flat list of locations sorted alphabetically
    public List<PhilippineLocation> GetAllLocations()
        => locations.OrderBy(x => x.Name).ToList();

    // Returns top-level administrative regions
    public List<PhilippineLocation> GetRegions()
        => locations
            .Where(x => IsType(x, "Region"))
            .OrderBy(x => x.Name)
            .ToList();

    // Returns all provinces belonging to the specified region code
    public List<PhilippineLocation> GetProvinces(string regionCode)
        => locations
            .Where(x => IsType(x, "Province") && x.ParentCode == regionCode)
            .OrderBy(x => x.Name)
            .ToList();

    // Returns both cities and municipalities under a parent province (or region for independent cities/NCR)
    public List<PhilippineLocation> GetMunicipalities(string parentCode)
        => locations
            .Where(x => (IsType(x, "City") || IsType(x, "Municipality")) && x.ParentCode == parentCode)
            .OrderBy(x => x.Name)
            .ToList();

    // Returns all barangays belonging to the specified city or municipality
    public List<PhilippineLocation> GetBarangays(string municipalityCode)
        => locations
            .Where(x => IsType(x, "Barangay") && x.ParentCode == municipalityCode)
            .OrderBy(x => x.Name)
            .ToList();

    // Looks up a single location entry by its unique PSGC code
    public PhilippineLocation? GetLocationByCode(string code)
        => locations.FirstOrDefault(x => x.Code == code);

    // Walks one level up the hierarchy to find the parent location (returns null for top-level regions)
    public PhilippineLocation? GetParentLocation(string code)
    {
        var location = GetLocationByCode(code);

        if (location is null || string.IsNullOrWhiteSpace(location.ParentCode))
            return null;

        return GetLocationByCode(location.ParentCode);
    }

    // Performs a case-insensitive substring search across all location names
    public List<PhilippineLocation> SearchLocations(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return new List<PhilippineLocation>();

        return locations
            .Where(x => x.Name.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Name)
            .ToList();
    }

    private static bool IsType(PhilippineLocation location, string type)
        => string.Equals(location.Type, type, StringComparison.OrdinalIgnoreCase);
}