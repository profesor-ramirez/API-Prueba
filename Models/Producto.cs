using API_Prueba.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
namespace API_Prueba.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }


}

public static class ProductoEndpoints
{
    public static void MapProductoEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Producto").WithTags(nameof(Producto));

        group.MapGet("/", () =>
        {
            return new[] { new Producto() };
        })
        .WithName("GetAllProductos")
        .WithOpenApi();

        group.MapGet("/{id}", (int id) =>
        {
            //return new Producto { ID = id };
        })
        .WithName("GetProductoById")
        .WithOpenApi();

        group.MapPut("/{id}", (int id, Producto input) =>
        {
            return TypedResults.NoContent();
        })
        .WithName("UpdateProducto")
        .WithOpenApi();

        group.MapPost("/", (Producto model) =>
        {
            //return TypedResults.Created($"/api/Productos/{model.ID}", model);
        })
        .WithName("CreateProducto")
        .WithOpenApi();

        group.MapDelete("/{id}", (int id) =>
        {
            //return TypedResults.Ok(new Producto { ID = id });
        })
        .WithName("DeleteProducto")
        .WithOpenApi();
    }
}