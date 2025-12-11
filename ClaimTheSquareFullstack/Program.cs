using System.Text.Json;
using ClaimTheSquareFullstack;
using ClaimTheSquareFullstack.ViewModel;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

if (!File.Exists(TextObjectController.Filename))
{
    var textObjects = new List<TextObject>
    {
        new TextObject(40, "Terje", "blue", "white"),
    };
    var json = JsonSerializer.Serialize(textObjects);
    File.WriteAllText(TextObjectController.Filename, json);
}

app.MapGet("/text-objects", TextObjectController.ReadAll);
app.MapPost("/text-objects", TextObjectController.Add);

// v2 - async 

//app.MapGet("/text-objects", async () =>
//{
//    var json = await File.ReadAllTextAsync(Filename);
//    return JsonSerializer.Deserialize<List<TextObject>>(json)!;
//});

//app.MapPost("/text-objects", async (TextObject textObject) =>
//{
//    var json = await File.ReadAllTextAsync(Filename);
//    var textObjects = JsonSerializer.Deserialize<List<TextObject>>(json)!;
//    textObjects.Add(textObject);
//    json = JsonSerializer.Serialize(textObjects);
//    await File.WriteAllTextAsync(Filename, json);
//    return true;
//});

// v1 - sync

//app.MapGet("/text-objects", () =>
//{
//    var json = File.ReadAllText(Filename);
//    return JsonSerializer.Deserialize<List<TextObject>>(json)!;
//});

//app.MapPost("/text-objects", (TextObject textObject) =>
//{
//    var json = File.ReadAllText(Filename);
//    var textObjects = JsonSerializer.Deserialize<List<TextObject>>(json)!;
//    textObjects.Add(textObject);
//    json = JsonSerializer.Serialize(textObjects);
//    File.WriteAllText(Filename, json);
//    return true;
//});

app.Run();
