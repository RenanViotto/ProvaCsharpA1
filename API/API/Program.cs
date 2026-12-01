using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AcessoTotal", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.MapGet("/", () => "API de Chamados");

// GET: http://localhost:5000/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Chamados.Any())
    {
        return Results.Ok(ctx.Chamados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");
});

// POST: http://localhost:5000/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    if (string.IsNullOrWhiteSpace(chamado.Descricao))
    {
        return Results.BadRequest("A descrição é obrigatória");
    }

    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});

// PATCH: http://localhost:5000/api/chamado/alterar/{id}
app.MapPatch("/api/chamado/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] int id) =>
{
    Chamado? chamado = ctx.Chamados.Find(id);
    if (chamado is null)
    {
        return Results.NotFound("Chamado não encontrado");
    }
    if (chamado.Status == "Aberto")
    {
        chamado.Status = "Em atendimento";
    }
    else if (chamado.Status == "Em atendimento")
    {
        chamado.Status = "Resolvido";
    }
    else
    {
        chamado.Status = "Resolvido";
    }

    ctx.SaveChanges();
    return Results.Ok(chamado);
});

// GET: http://localhost:5000/api/chamado/naoresolvidos
app.MapGet("/api/chamado/naoresolvidos", ([FromServices] AppDataContext ctx) =>
{
    var lista = ctx.Chamados.Where(x => x.Status != "Resolvido").ToList();
    if (lista.Count == 0)
    {
        return Results.NotFound("Nenhum chamado não resolvido encontrado");
    }
    return Results.Ok(lista);
});

// GET: http://localhost:5000/api/chamado/resolvidos
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
    var lista = ctx.Chamados.Where(x => x.Status == "Resolvido").ToList();
    if (lista.Count == 0)
    {
        return Results.NotFound("Nenhum chamado resolvido encontrado");
    }
    return Results.Ok(lista);
});

app.UseCors("AcessoTotal");

app.Run();