var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

// ── Serve the index.html page at the root URL ─────────────────
app.UseDefaultFiles();
app.UseStaticFiles();

// ── API Routes ────────────────────────────────────────────────
var products = new List<Product>
{
    new Product { Id = 1, Name = "Laptop",     Category = "Electronics", Price = 45000, Stock = 10 },
    new Product { Id = 2, Name = "Desk Chair", Category = "Furniture",   Price = 8500,  Stock = 5  },
    new Product { Id = 3, Name = "Notebook",   Category = "Stationery",  Price = 75,    Stock = 200 },
};
int nextId = 4;

app.MapGet("/api/products", () => Results.Ok(products));

app.MapGet("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/api/products", (Product newProduct) =>
{
    newProduct.Id = nextId++;
    products.Add(newProduct);
    return Results.Created($"/api/products/{newProduct.Id}", newProduct);
});

app.MapPut("/api/products/{id}", (int id, Product updated) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null) return Results.NotFound();
    product.Name     = updated.Name;
    product.Category = updated.Category;
    product.Price    = updated.Price;
    product.Stock    = updated.Stock;
    return Results.Ok(product);
});

app.MapDelete("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null) return Results.NotFound();
    products.Remove(product);
    return Results.NoContent();
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");

record Product
{
    public int    Id       { get; set; }
    public string Name     { get; set; } = "";
    public string Category { get; set; } = "";
    public double Price    { get; set; }
    public int    Stock    { get; set; }
}
