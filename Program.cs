using NotesApp.Repositories;
using NotesApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем CORS (разрешаем запросы с любых адресов)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "notes.json");
builder.Services.AddSingleton<INoteRepository>(new JsonNoteRepository(dataPath));
builder.Services.AddScoped<INoteService, NoteService>();

var app = builder.Build();

// Включаем CORS
app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();