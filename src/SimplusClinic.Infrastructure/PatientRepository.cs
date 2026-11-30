using System.Data;
using Microsoft.Data.SqlClient;
using SimplusClinic.Application;
using SimplusClinic.Domain;

namespace SimplusClinic.Infrastructure;

public sealed class PatientRepository : IRepository<Patient>
{
    // Searches patients by archive status, partial ID, and full name permutations (First Middle Last, First Last, or Last First Middle)
    public async Task<IReadOnlyList<Patient>> SearchAsync(SearchCriteria c, CancellationToken ct = default)
        => await DatabaseHelper.QueryAsync("""
            SELECT x.*
            FROM dbo.Patients x
            WHERE (@archived = 1 OR x.IsArchived = 0)
              AND (@id = N'' OR CONVERT(nvarchar(20), x.Id) LIKE @idLike ESCAPE '~')
              AND (@name = N''
                   OR CONCAT(x.FirstName, N' ', NULLIF(x.MiddleName, N''), N' ', x.LastName) LIKE @nameLike ESCAPE '~'
                   OR CONCAT(x.FirstName, N' ', x.LastName) LIKE @nameLike ESCAPE '~'
                   OR CONCAT(x.LastName, N' ', x.FirstName, N' ', x.MiddleName) LIKE @nameLike ESCAPE '~')
            ORDER BY x.LastName, x.FirstName, x.Id
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;
            """, Map, SearchParameters.Create(c), ct);

    // Inserts or updates a patient record via stored procedure using an 8-byte rowversion token for optimistic concurrency
    public Task<int> SaveAsync(Patient value, CancellationToken ct = default)
        => DatabaseHelper.SaveAsync("dbo.SavePatient", new[]
        {
            DatabaseHelper.P("@Id", SqlDbType.Int, value.Id),
            DatabaseHelper.P("@Version", SqlDbType.Binary, value.Version.Length == 0 ? null : value.Version, 8),
            DatabaseHelper.P("@FirstName", SqlDbType.NVarChar, value.FirstName, 80),
            DatabaseHelper.P("@MiddleName", SqlDbType.NVarChar, value.MiddleName, 80),
            DatabaseHelper.P("@LastName", SqlDbType.NVarChar, value.LastName, 80),
            DatabaseHelper.P("@HouseNo", SqlDbType.NVarChar, value.HouseNo, 30),
            DatabaseHelper.P("@Street", SqlDbType.NVarChar, value.Street, 120),
            DatabaseHelper.P("@Municipality", SqlDbType.NVarChar, value.Municipality, 100),
            DatabaseHelper.P("@CityProvince", SqlDbType.NVarChar, value.CityProvince, 100),
            DatabaseHelper.P("@ZipCode", SqlDbType.NVarChar, value.ZipCode, 15),
            DatabaseHelper.P("@DateOfBirth", SqlDbType.Date, value.DateOfBirth),
            DatabaseHelper.P("@Gender", SqlDbType.NVarChar, value.Gender, 30),
            DatabaseHelper.P("@MobileNumber", SqlDbType.NVarChar, value.MobileNumber, 30),
            DatabaseHelper.P("@LandlineNumber", SqlDbType.NVarChar, value.LandlineNumber, 30),
            DatabaseHelper.P("@EmailAddress", SqlDbType.NVarChar, value.EmailAddress, 254),
            DatabaseHelper.P("@GuardianName", SqlDbType.NVarChar, value.GuardianName, 180),
            DatabaseHelper.P("@GuardianAddress", SqlDbType.NVarChar, value.GuardianAddress, 400),
            DatabaseHelper.P("@GuardianMobileNumber", SqlDbType.NVarChar, value.GuardianMobileNumber, 30),
            DatabaseHelper.P("@GuardianLandlineNumber", SqlDbType.NVarChar, value.GuardianLandlineNumber, 30),
            DatabaseHelper.P("@IsArchived", SqlDbType.Bit, value.IsArchived),
        }, ct);

    // Hydrates a Patient domain entity from a SQL data reader row
    internal static Patient Map(SqlDataReader r) => new()
    {
        Id = (int)r["Id"],
        Version = (byte[])r["Version"],
        FirstName = (string)r["FirstName"],
        MiddleName = (string)r["MiddleName"],
        LastName = (string)r["LastName"],
        HouseNo = (string)r["HouseNo"],
        Street = (string)r["Street"],
        Municipality = (string)r["Municipality"],
        CityProvince = (string)r["CityProvince"],
        ZipCode = (string)r["ZipCode"],
        DateOfBirth = (DateTime)r["DateOfBirth"],
        Gender = (string)r["Gender"],
        MobileNumber = (string)r["MobileNumber"],
        LandlineNumber = (string)r["LandlineNumber"],
        EmailAddress = (string)r["EmailAddress"],
        GuardianName = (string)r["GuardianName"],
        GuardianAddress = (string)r["GuardianAddress"],
        GuardianMobileNumber = (string)r["GuardianMobileNumber"],
        GuardianLandlineNumber = (string)r["GuardianLandlineNumber"],
        IsArchived = (bool)r["IsArchived"],
    };
}