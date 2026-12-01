using API.Data;
using API.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();
builder.Services.AddCors(opt => opt.AddPolicy("AcessoTotal", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

bool EstaResolvido(Chamado c) => string.Equals(c.Status?.Trim(), "Resolvido", StringComparison.OrdinalIgnoreCase);

app.MapGet("/", () => "API Online");

app.MapGet("/api/chamado/listar", (AppDataContext ctx) => Results.Ok(ctx.Chamados.ToList()));

app.MapPost("/api/chamado/cadastrar", (AppDataContext ctx, Chamado chamado) =>
{
    if (string.IsNullOrWhiteSpace(chamado.Status)) chamado.Status = "Pendente";
    
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created($"/api/chamado/{chamado.Id}", chamado);
});

app.MapPatch("/api/chamado/alterar/{id}", (AppDataContext ctx, int id) =>
{
    var chamado = ctx.Chamados.Find(id);
    if (chamado is null) return Results.NotFound("Chamado não encontrado");

    chamado.Status = EstaResolvido(chamado) ? "Pendente" : "Resolvido";
    ctx.SaveChanges();
    return Results.Ok(chamado);
});

app.MapGet("/api/chamado/naoresolvidos", (AppDataContext ctx) =>
    Results.Ok(ctx.Chamados.AsEnumerable().Where(c => !EstaResolvido(c)).ToList()));

app.MapGet("/api/chamado/resolvidos", (AppDataContext ctx) =>
    Results.Ok(ctx.Chamados.AsEnumerable().Where(EstaResolvido).ToList()));

app.Run();
