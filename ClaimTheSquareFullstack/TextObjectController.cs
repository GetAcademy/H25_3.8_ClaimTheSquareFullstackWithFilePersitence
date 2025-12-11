using System.Text.Json;
using ClaimTheSquareFullstack.ViewModel;

namespace ClaimTheSquareFullstack
{
    public class TextObjectController
    {
        public static string Filename = @"bin\Debug\net10.0\text_objects.json";

        public static async Task<List<TextObject>> ReadAll()
        {
            var json = await File.ReadAllTextAsync(Filename);
            return JsonSerializer.Deserialize<List<TextObject>>(json)!;
        }

        public static async Task<bool> Add(TextObject textObject)
        {
            var textObjects = await ReadAll();
            textObjects.Add(textObject);
            var json = JsonSerializer.Serialize(textObjects);
            await File.WriteAllTextAsync(Filename, json);
            return true;
        }
    }
}
