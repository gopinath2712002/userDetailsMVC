using System.Data;
using Microsoft.Data.SqlClient;
using UserDetailsMvc.Models;

namespace UserDetailsMvc.Data;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public async Task<List<LookupItem>> GetCountriesAsync()
    {
        var items = new List<LookupItem>();
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("SELECT CountryId, CountryName FROM Countries ORDER BY CountryName", conn);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return items;
    }

    public async Task<List<LookupItem>> GetStatesByCountryAsync(int countryId)
    {
        var items = new List<LookupItem>();
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("SELECT StateId, StateName FROM States WHERE CountryId = @CountryId ORDER BY StateName", conn);
        cmd.Parameters.AddWithValue("@CountryId", countryId);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return items;
    }

    public async Task<List<LookupItem>> GetCitiesByStateAsync(int stateId)
    {
        var items = new List<LookupItem>();
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("SELECT CityId, CityName FROM Cities WHERE StateId = @StateId ORDER BY CityName", conn);
        cmd.Parameters.AddWithValue("@StateId", stateId);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return items;
    }

    // Saves ALL users in ONE single Stored Procedure call using a Table-Valued Parameter
    public async Task<int> SaveUsersBulkAsync(List<UserDetailViewModel> users)
    {
        var table = new DataTable();
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Gender", typeof(string));
        table.Columns.Add("CountryId", typeof(int));
        table.Columns.Add("StateId", typeof(int));
        table.Columns.Add("CityId", typeof(int));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("PhoneNumber", typeof(string));

        foreach (var u in users)
        {
            table.Rows.Add(u.Name.Trim(), u.Gender, u.CountryId, u.StateId, u.CityId, u.Email.Trim(), u.PhoneNumber.Trim());
        }

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_SaveUsersBulk", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        var tvpParam = cmd.Parameters.AddWithValue("@Users", table);
        tvpParam.SqlDbType = SqlDbType.Structured;
        tvpParam.TypeName = "dbo.UserDetailTableType";

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }
}