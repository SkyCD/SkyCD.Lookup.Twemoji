using System.Text.Json;

using var source = File.OpenRead(args[0]);
using var document = JsonDocument.Parse(source);
var characters = document.RootElement.GetProperty("chars");

var outputPath = Path.GetFullPath(args[1]);
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
File.WriteAllText(outputPath, characters.GetRawText());
