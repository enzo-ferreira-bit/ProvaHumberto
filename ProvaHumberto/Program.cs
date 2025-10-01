using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICandidatoRepository, CandidatoRepository>();
builder.Services.AddSingleton<IVotoRepository, VotoRepository>();

var app = builder.Build();

#region Métodos Candidato

app.MapPost("/candidatos", (Candidato candidato, ICandidatoRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(candidato.Nome) || candidato.Nome.Length < 3 || candidato.Nome.Length > 50)
        return Results.BadRequest("Nome inválido");
    if (!Regex.IsMatch(candidato.Email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        return Results.BadRequest("Email inválido");
    if (candidato.Turma < 1 || candidato.Turma > 8)
        return Results.BadRequest("Turma deve ser entre 1 e 8");
    if (string.IsNullOrWhiteSpace(candidato.Proposta) || candidato.Proposta.Length > 500)
        return Results.BadRequest("Proposta deve ter até 500 caracteres");
    if (candidato.NumeroCandidato < 10 || candidato.NumeroCandidato > 99)
        return Results.BadRequest("Número do candidato deve ser entre 10 e 99");
    if (repo.ExisteNumero(candidato.NumeroCandidato))
        return Results.BadRequest("Já existe candidato com esse número");

    repo.Adicionar(candidato);
    return Results.Created($"/candidatos/{candidato.NumeroCandidato}", candidato);
});

app.MapGet("/candidatos", (ICandidatoRepository repo) => repo.Listar());

#endregion

#region Métodos Voto

app.MapPost("/votos", (Voto voto, IVotoRepository votoRepo, ICandidatoRepository candidatoRepo) =>
{
    if (string.IsNullOrWhiteSpace(voto.RAAluno))
        return Results.BadRequest("RA do aluno obrigatório");
    if (voto.NumeroCandidato < 10 || voto.NumeroCandidato > 99)
        return Results.BadRequest("Número de candidato inválido");
    if (!candidatoRepo.ExisteNumero(voto.NumeroCandidato))
        return Results.BadRequest("Candidato não existe");

    voto.DataVoto = DateTime.UtcNow;
    votoRepo.Adicionar(voto);
    return Results.Created($"/votos/{voto.NumeroCandidato}", voto);
});

app.MapGet("/votos/{numeroCandidato}", (int numeroCandidato, IVotoRepository votoRepo) =>
    votoRepo.ListarPorCandidato(numeroCandidato)
);


app.Run();

#endregion
