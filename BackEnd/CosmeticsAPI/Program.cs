using CosmeticsAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== SWAGGER =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== CORS (QUAN TRỌNG) =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

// ===== ENABLE CORS =====
app.UseCors("AllowAll");

// ===== SWAGGER =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ===== DATA GIẢ =====
var products = new List<Product>
{
    new Product { Id = 1, Name = "Son môi", Price = 200000, Image = "/images/lipstick.jpg" },
    new Product { Id = 2, Name = "Kem dưỡng", Price = 350000, Image = "/images/cream.jpg" },
    new Product { Id = 3, Name = "Serum", Price = 500000, Image = "/images/serum.jpg" }
};

// ===== GET =====
app.MapGet("/api/product", () => products);

// ===== POST =====
app.MapPost("/api/product", (Product p) =>
{
    p.Id = products.Count + 1;
    products.Add(p);
    return Results.Ok(p);
});

// ===== PUT =====
app.MapPut("/api/product/{id}", (int id, Product updated) =>
{
    var p = products.FirstOrDefault(x => x.Id == id);
    if (p == null) return Results.NotFound();

    p.Name = updated.Name;
    p.Price = updated.Price;
    p.Image = updated.Image;

    return Results.Ok(p);
});

// ===== DELETE =====
app.MapDelete("/api/product/{id}", (int id) =>
{
    var p = products.FirstOrDefault(x => x.Id == id);
    if (p == null) return Results.NotFound();

    products.Remove(p);
    return Results.Ok();
});

app.Run();