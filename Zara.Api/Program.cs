using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Http.Json;
using Zara.Api.Data;
using Zara.Api.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<NotesRepository>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
});

WebApplication app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception exception)
    {
        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";

        await context.Response.WriteAsJsonAsync(new
        {
            status = 500,
            title = "Внутренняя ошибка сервера",
            detail = exception.Message
        });
    }
});

app.MapGet("/", () => Results.Text("Notes API", "text/plain; charset=utf-8"));

app.MapGet("/api/notes", (string? search, NotesRepository repository) =>
{
    List<NoteDto> notes = repository.GetAll(search);
    return Results.Ok(notes);
});

app.MapGet("/api/notes/{id:int}", (int id, NotesRepository repository) =>
{
    NoteDto? note = repository.GetById(id);
    if (note == null)
    {
        return Results.NotFound(new { error = $"Заметка с NoteID = {id} не найдена." });
    }

    return Results.Ok(note);
});

app.MapPost("/api/notes", (NoteInput input, NotesRepository repository) =>
{
    string? error = Validate(input, repository, checkAccount: true);
    if (error != null)
    {
        return Results.BadRequest(new { error });
    }

    int newId = repository.Create(input);
    NoteDto? created = repository.GetById(newId);

    return Results.Created($"/api/notes/{newId}", created);
});

app.MapPut("/api/notes/{id:int}", (int id, NoteInput input, NotesRepository repository) =>
{
    string? error = Validate(input, repository, checkAccount: false);
    if (error != null)
    {
        return Results.BadRequest(new { error });
    }

    int affected = repository.Update(id, input);
    if (affected == 0)
    {
        return Results.NotFound(new { error = $"Заметка с NoteID = {id} не найдена." });
    }

    return Results.Ok(repository.GetById(id));
});

app.MapDelete("/api/notes/{id:int}", (int id, NotesRepository repository) =>
{
    int affected = repository.Delete(id);
    if (affected == 0)
    {
        return Results.NotFound(new { error = $"Заметка с NoteID = {id} не найдена." });
    }

    return Results.Ok(new { message = $"Заметка с NoteID = {id} удалена." });
});

app.MapPost("/api/notes/import", (List<NoteInput> notes, NotesRepository repository) =>
{
    if (notes == null || notes.Count == 0)
    {
        return Results.BadRequest(new { error = "Список заметок пуст." });
    }

    for (int i = 0; i < notes.Count; i++)
    {
        string? error = Validate(notes[i], repository, checkAccount: true);
        if (error != null)
        {
            return Results.BadRequest(new { error = $"Заметка №{i + 1}: {error}" });
        }
    }

    int imported = repository.Import(notes);
    return Results.Ok(new { imported });
});

app.Run();

static string? Validate(NoteInput input, NotesRepository repository, bool checkAccount)
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return "Поле Title обязательно и не может быть пустым.";
    }

    if (input.Title.Trim().Length > 100)
    {
        return "Поле Title не может быть длиннее 100 символов.";
    }

    if (string.IsNullOrWhiteSpace(input.Content))
    {
        return "Поле Content обязательно и не может быть пустым.";
    }

    if (input.Content.Trim().Length > 1000)
    {
        return "Поле Content не может быть длиннее 1000 символов.";
    }

    if (input.AccountId <= 0)
    {
        return "Укажите AccountID пользователя, которому принадлежит заметка.";
    }

    if (checkAccount && !repository.AccountExists(input.AccountId))
    {
        return $"Пользователь с AccountID = {input.AccountId} не найден.";
    }

    return null;
}
