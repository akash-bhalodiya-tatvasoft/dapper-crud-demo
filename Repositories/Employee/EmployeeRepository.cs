using Dapper;
using DapperCRUD.Data;
using DapperCRUD.Models;

namespace DapperCRUD.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly DbContext _context;

    public EmployeeRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        var sql = @"SELECT id, name, email, salary, company_id 
                    FROM employees ORDER BY id";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Employee>(sql);
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        var sql = @"SELECT id, name, email, salary, company_id 
                    FROM employees WHERE id = @Id";

        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Employee>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Employee>> GetWithCompanyAsync()
    {
        var sql = @"
        SELECT 
            e.id, e.name, e.email, e.salary, e.company_id,
            c.id, c.name, c.address
        FROM employees e
        JOIN companies c ON e.company_id = c.id";

        using var connection = _context.CreateConnection();

        var result = await connection.QueryAsync<Employee, Company, Employee>(
            sql,
            (employee, company) =>
            {
                employee.Company = company;
                return employee;
            },
            splitOn: "id");

        return result;
    }

    public async Task<int> CreateAsync(Employee employee)
    {
        var sql = @"INSERT INTO employees (name, email, salary, company_id) 
                    VALUES (@Name, @Email, @Salary, @Company_Id) 
                    RETURNING id;";

        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, employee);
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        var sql = @"UPDATE employees 
                    SET name=@Name, email=@Email, salary=@Salary, company_id=@Company_Id
                    WHERE id=@Id";

        using var connection = _context.CreateConnection();
        var rows = await connection.ExecuteAsync(sql, employee);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var sql = "DELETE FROM employees WHERE id=@Id";

        using var connection = _context.CreateConnection();
        var rows = await connection.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
