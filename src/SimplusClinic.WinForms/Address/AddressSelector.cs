using System.ComponentModel.DataAnnotations;
using SimplusClinic.Application;
using SimplusClinic.Domain;

namespace SimplusClinic.WinForms;

public partial class AddressSelector : UserControl
{
    private LocationService? locationService;

    private bool loading;
    private bool addressChanged;
    private Patient? originalPatient;
    private Doctor? originalDoctor;
    private Patient? doctorAddressProxy;

    public AddressSelector()
    {
        InitializeComponent();

        // Skip runtime PSGC dataset loading when opened inside the WinForms visual designer
        if (LicenseManagerIsDesignMode())
            return;

        locationService = new LocationService();

        RegisterEvents();
        LoadRegions();
        UpdatePreview();
    }

    private bool LicenseManagerIsDesignMode()
        => System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;

    private void RegisterEvents()
    {
        cmbRegion.SelectedIndexChanged += OnRegionSelectionChanged;
        cmbProvince.SelectedIndexChanged += ProvinceChanged;
        cmbMunicipality.SelectedIndexChanged += MunicipalityChanged;
        cmbBarangay.SelectedIndexChanged += AddressChanged;

        txtHouseNo.TextChanged += AddressChanged;
        txtStreet.TextChanged += AddressChanged;
        txtZipCode.TextChanged += AddressChanged;
    }

    // Populates the top-level regions dropdown and resets all downstream location combos
    private void LoadRegions()
    {
        if (locationService is null)
            return;

        loading = true;
        try
        {
            BindLocations(cmbRegion, locationService.GetRegions());
            ClearCombo(cmbProvince);
            ClearCombo(cmbMunicipality);
            ClearCombo(cmbBarangay);
        }
        finally
        {
            loading = false;
        }
    }

    private void OnRegionSelectionChanged(object? sender, EventArgs e)
    {
        if (loading)
            return;

        LoadRegionChildren();
        AddressChanged(sender, e);
    }

    // Cascades region selection into provinces, handling NCR (no provinces) and independent cities
    private void LoadRegionChildren()
    {
        if (locationService is null)
            return;

        loading = true;
        try
        {
            ClearCombo(cmbProvince);
            ClearCombo(cmbMunicipality);
            ClearCombo(cmbBarangay);

            if (cmbRegion.SelectedItem is not PhilippineLocation region)
                return;

            var provinces = locationService.GetProvinces(region.Code);
            var directCities = locationService.GetMunicipalities(region.Code);

            // Regions without provinces (such as NCR) populate cities/municipalities directly
            if (provinces.Count == 0)
            {
                BindLocations(cmbMunicipality, directCities);
                return;
            }

            // Prepend a synthetic "Independent cities" option when a region has both provinces and chartered cities
            if (directCities.Count > 0)
            {
                provinces.Insert(0, new PhilippineLocation
                {
                    Code = region.Code,
                    Name = "Independent cities",
                    Type = "DirectCities"
                });
            }

            BindLocations(cmbProvince, provinces);
        }
        finally
        {
            loading = false;
        }
    }

    private void ProvinceChanged(object? sender, EventArgs e)
    {
        if (loading)
            return;

        LoadProvinceChildren();
        AddressChanged(sender, e);
    }

    // Loads cities and municipalities under the selected province (or region code for independent cities)
    private void LoadProvinceChildren()
    {
        if (locationService is null)
            return;

        loading = true;
        try
        {
            ClearCombo(cmbMunicipality);
            ClearCombo(cmbBarangay);

            if (cmbProvince.SelectedItem is not PhilippineLocation province)
                return;

            BindLocations(cmbMunicipality, locationService.GetMunicipalities(province.Code));
        }
        finally
        {
            loading = false;
        }
    }

    private void MunicipalityChanged(object? sender, EventArgs e)
    {
        if (loading)
            return;

        LoadBarangays();
        AddressChanged(sender, e);
    }

    // Loads barangays belonging to the selected city or municipality
    private void LoadBarangays()
    {
        if (locationService is null)
            return;

        loading = true;
        try
        {
            ClearCombo(cmbBarangay);

            if (cmbMunicipality.SelectedItem is not PhilippineLocation municipality)
                return;

            BindLocations(cmbBarangay, locationService.GetBarangays(municipality.Code));
        }
        finally
        {
            loading = false;
        }
    }

    // Binds a list of geographic locations to a ComboBox and leaves no item selected initially
    private static void BindLocations(ComboBox combo, List<PhilippineLocation> locations)
    {
        combo.DataSource = null;
        combo.Items.Clear();

        combo.DisplayMember = nameof(PhilippineLocation.Name);
        combo.ValueMember = nameof(PhilippineLocation.Code);
        combo.DataSource = locations;

        combo.SelectedIndex = -1;
        combo.Enabled = locations.Count > 0;
    }

    private static void ClearCombo(ComboBox combo)
    {
        combo.DataSource = null;
        combo.Items.Clear();
        combo.SelectedIndex = -1;
        combo.Enabled = false;
    }

    private static string GetName(ComboBox combo)
        => (combo.SelectedItem as PhilippineLocation)?.Name ?? "";

    private static string GetCode(ComboBox combo)
        => (combo.SelectedItem as PhilippineLocation)?.Code ?? "";

    // Finds and selects a location item by case-insensitive display name
    private static bool SelectByName(ComboBox combo, string name)
    {
        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is PhilippineLocation location
                && string.Equals(location.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedIndex = i;
                return true;
            }
        }

        return false;
    }

    // Builds an Address domain object from the current UI inputs and selected PSGC dropdowns
    public Address GetAddress()
    {
        var province = cmbProvince.SelectedItem as PhilippineLocation;
        bool hasProvince = province is not null && province.Type != "DirectCities";

        return new Address
        {
            HouseNumber = txtHouseNo.Text.Trim(),
            Street = txtStreet.Text.Trim(),
            Region = GetName(cmbRegion),
            Province = hasProvince ? province!.Name : "",
            CityMunicipality = GetName(cmbMunicipality),
            Barangay = GetName(cmbBarangay),
            ZipCode = txtZipCode.Text.Trim(),
            Country = "Philippines",
            RegionCode = GetCode(cmbRegion),
            ProvinceCode = hasProvince ? province!.Code : "",
            CityMunicipalityCode = GetCode(cmbMunicipality),
            BarangayCode = GetCode(cmbBarangay)
        };
    }

    private void AddressChanged(object? sender, EventArgs e)
    {
        if (loading)
            return;

        addressChanged = true;
        UpdatePreview();
    }

    private void UpdatePreview()
    {
        Address address = GetAddress();
        lblPreview.Text = string.IsNullOrWhiteSpace(address.Region)
            ? "Select your Philippine address."
            : address.FullAddress;
    }

    // Validates that all required administrative dropdowns are chosen and any ZIP code is 4 numeric digits
    public bool ValidateAddress(out string error)
    {
        if (cmbRegion.SelectedIndex < 0)
        {
            error = "Please select a region.";
            return false;
        }

        if (cmbProvince.Items.Count > 0 && cmbProvince.SelectedIndex < 0)
        {
            error = "Please select a province.";
            return false;
        }

        if (cmbMunicipality.SelectedIndex < 0)
        {
            error = "Please select a city or municipality.";
            return false;
        }

        if (cmbBarangay.SelectedIndex < 0)
        {
            error = "Please select a barangay.";
            return false;
        }

        string zip = txtZipCode.Text.Trim();
        if (zip.Length > 0 && (zip.Length != 4 || zip.Any(c => c < '0' || c > '9')))
        {
            error = "Please enter a valid four-digit ZIP code.";
            return false;
        }

        error = "";
        return true;
    }

    // Reverse-maps a saved Patient address back into the cascading PSGC dropdowns and text fields
    public void LoadPatientAddress(Patient patient)
    {
        originalPatient = patient;

        loading = true;
        try
        {
            txtHouseNo.Text = patient.HouseNo;
            txtStreet.Text = patient.Street;
            txtZipCode.Text = patient.ZipCode;
        }
        finally
        {
            loading = false;
        }

        bool restored = false;

        // Iterate through regions to locate matching province/independent city, municipality, and barangay
        foreach (var item in cmbRegion.Items.Cast<PhilippineLocation>().ToList())
        {
            SelectByName(cmbRegion, item.Name);

            if (cmbProvince.Items.Count > 0)
            {
                bool provinceFound = SelectByName(cmbProvince, patient.CityProvince);
                if (!provinceFound)
                {
                    if (!string.Equals(item.Name, patient.CityProvince, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (!SelectByName(cmbProvince, "Independent cities"))
                        continue;
                }
            }
            else if (!string.Equals(item.Name, patient.CityProvince, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!SelectByName(cmbMunicipality, patient.Municipality))
                continue;

            // Barangay is stored appended after ", " at the end of the Street column
            int separator = patient.Street.LastIndexOf(", ");
            if (separator >= 0)
            {
                string barangay = patient.Street[(separator + 2)..];
                if (SelectByName(cmbBarangay, barangay))
                {
                    txtStreet.Text = patient.Street[..separator];
                    restored = true;
                }
            }
            else if (SelectByName(cmbBarangay, patient.Street))
            {
                txtStreet.Text = "";
                restored = true;
            }

            break;
        }

        // Fall back to displaying the raw legacy address if it couldn't be matched against PSGC entries
        if (!restored)
        {
            LoadRegions();

            loading = true;
            try
            {
                txtStreet.Text = patient.Street;
            }
            finally
            {
                loading = false;
            }

            lblPreview.Text = patient.Id > 0
                ? "Existing address: " + patient.FullAddress
                : "Select your Philippine address.";
        }
        else
        {
            UpdatePreview();
        }

        addressChanged = false;
    }

    // Validates and writes the selected address fields back onto a Patient entity
    public void ApplyToPatient(Patient patient)
    {
        // Skip validation and overwriting if an existing record's address was untouched
        if (originalPatient == patient && patient.Id > 0 && !addressChanged)
            return;

        if (!ValidateAddress(out string error))
            throw new ValidationException(error);

        Address address = GetAddress();

        // Combine street and barangay into the single Street database column
        string street = string.Join(", ",
            new[] { address.Street, address.Barangay }.Where(x => !string.IsNullOrWhiteSpace(x)));

        string cityProvince = string.IsNullOrWhiteSpace(address.Province)
            ? address.Region
            : address.Province;

        // Enforce database column length limits before mutating the entity
        if (address.HouseNumber.Length > 30)
            throw new ValidationException("House number must not exceed 30 characters.");

        if (street.Length > 120)
            throw new ValidationException("Street and barangay must not exceed 120 characters.");

        if (address.CityMunicipality.Length > 100 || cityProvince.Length > 100)
            throw new ValidationException("The selected location exceeds the allowed field length.");

        patient.HouseNo = address.HouseNumber;
        patient.Street = street;
        patient.Municipality = address.CityMunicipality;
        patient.CityProvince = cityProvince;
        patient.ZipCode = address.ZipCode;
    }

    // Reuses patient address loading logic via an internal proxy object
    public void LoadDoctorAddress(Doctor doctor)
    {
        originalDoctor = doctor;

        doctorAddressProxy = new Patient
        {
            Id = doctor.Id,
            HouseNo = doctor.HouseNo,
            Street = doctor.Street,
            Municipality = doctor.Municipality,
            CityProvince = doctor.CityProvince,
            ZipCode = doctor.ZipCode
        };

        LoadPatientAddress(doctorAddressProxy);
    }

    // Validates via the patient proxy and copies the resulting address fields onto the Doctor entity
    public void ApplyToDoctor(Doctor doctor)
    {
        if (!ReferenceEquals(originalDoctor, doctor) || doctorAddressProxy is null)
            throw new InvalidOperationException("The doctor's address has not been initialized.");

        ApplyToPatient(doctorAddressProxy);

        doctor.HouseNo = doctorAddressProxy.HouseNo;
        doctor.Street = doctorAddressProxy.Street;
        doctor.Municipality = doctorAddressProxy.Municipality;
        doctor.CityProvince = doctorAddressProxy.CityProvince;
        doctor.ZipCode = doctorAddressProxy.ZipCode;
    }
}