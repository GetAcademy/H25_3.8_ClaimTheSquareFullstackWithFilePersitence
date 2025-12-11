using System.Text.Json;
using ClaimTheSquareFullstack.ViewModel;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

var filename = @"bin\Debug\net10.0\text_objects.json";
if (!File.Exists(filename))
{
    var textObjects = new List<TextObject>
    {
        new TextObject(40, "Terje", "blue", "white"),
    };
    var json = JsonSerializer.Serialize(textObjects);
    File.WriteAllText(filename, json);
}

app.MapGet("/text-objects", async () =>
{
    var json = await File.ReadAllTextAsync(filename);
    return JsonSerializer.Deserialize<List<TextObject>>(json)!;
});

app.MapPost("/text-objects", async (TextObject textObject) =>
{
    var json = await File.ReadAllTextAsync(filename);
    var textObjects = JsonSerializer.Deserialize<List<TextObject>>(json)!;
    textObjects.Add(textObject);
    json = JsonSerializer.Serialize(textObjects);
    await File.WriteAllTextAsync(filename, json);
    return true;
});

//app.MapGet("/text-objects", () =>
//{
//    var json = File.ReadAllText(filename);
//    return JsonSerializer.Deserialize<List<TextObject>>(json)!;
//});

//app.MapPost("/text-objects", (TextObject textObject) =>
//{
//    var json = File.ReadAllText(filename);
//    var textObjects = JsonSerializer.Deserialize<List<TextObject>>(json)!;
//    textObjects.Add(textObject);
//    json = JsonSerializer.Serialize(textObjects);
//    File.WriteAllText(filename, json);
//    return true;
//});

app.Run();
