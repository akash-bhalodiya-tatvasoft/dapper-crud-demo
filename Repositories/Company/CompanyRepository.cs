using Dapper;
using DapperCRUD.Data;
using DapperCRUD.Models;

namespace DapperCRUD.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly DbContext _context;

    public CompanyRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Company>> GetAllAsync()
    {
        var sql = "SELECT id, name, address FROM companies ORDER BY id";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Company>(sql);
    }

    public async Task<Company?> GetByIdAsync(int id)
    {
        var sql = "SELECT id, name, address FROM companies WHERE id = @Id";

        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Company>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Company company)
    {
        var sql = @"INSERT INTO companies (name, address) 
                    VALUES (@Name, @Address) 
                    RETURNING id;";

        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, company);
    }

    public async Task<bool> UpdateAsync(Company company)
    {
        var sql = @"UPDATE companies 
                    SET name = @Name, address = @Address 
                    WHERE id = @Id";

        using var connection = _context.CreateConnection();
        var rows = await connection.ExecuteAsync(sql, company);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var sql = "DELETE FROM companies WHERE id = @Id";

        using var connection = _context.CreateConnection();
        var rows = await connection.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
