using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    public async Task AddProductAsync(Product product)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sql = "insert into categories(name) values(@name)";
        await connection.ExecuteAsync(sql, new { product.Name });
    }

    public async Task UpdateProductAsync(Product product)
    {
          using var conn = Database.Connection();
        conn.Open();
        var sql = "update products set name=@name where id=@id";
        await conn.ExecuteAsync(sql, product);
    }

    public async Task DeleteProductAsync(int id)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sql = "delete from products where id=@id";
        await connection.ExecuteAsync(sql, new { id });
    }

    public async Task<Product> GetProductAsync(int id)
    {
         using var conn = Database.Connection();
        conn.Open();
        var sql = "select * from products where id=@id";
        var product = await conn.QueryFirst(sql, new { id });
        if (product != null) return product;
        else return new();
    }

    public async Task<List<Product>> GetProductsAsync()
    {
           using var conn = Database.Connection();
        conn.Open();
        var sql = "select * from products";
        var products = await conn.QueryAsync<Product>(sql);
        return products.ToList();
    }

}