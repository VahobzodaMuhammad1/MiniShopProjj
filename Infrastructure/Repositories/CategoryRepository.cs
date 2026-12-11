using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public class CategoryRepository(ApplicationException) : ICategoryRepository
{
    private readonly ApplicationException Database = applicationException;
    public async Task AddCategoryAsync(Category category)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sql = "insert into categories(name) values(@name)";
        await connection.ExecuteAsync(sql, new {category.Name});
    }
    public async Task DeleteCategoryAsync(int id)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sql = "delete from categories where id=@id";
        await connection.ExecuteAsync(sql, new {id});
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        using var conn = Database.Connection();
        conn.Open();
        var sql = "select * from categories";
        var categories = await conn.QueryAsync<Category>(sql);
        return categories.ToList();
    }

    public async Task<Category> GetCategoryAsync(int id)
    {
        using var conn = Database.Connection();
        conn.Open();
        var sql = "select * from categories where id=@id";
        var category = await conn.QueryFirst(sql, new {id});
        if(category!=null) return category;
        else return new();
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        using var conn = Database.Connection();
        conn.Open();
        var sql = "update categories set name=@name where id=@id";
        await conn.ExecuteAsync(sql, category);
    }

}
