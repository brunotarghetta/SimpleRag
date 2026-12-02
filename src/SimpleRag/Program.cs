using System.Text.RegularExpressions;

var documentsPath = Path.Combine(AppContext.BaseDirectory, "Documents");
var chunks = new List<Chunk>();

if (!Directory.Exists(documentsPath))
{
    Console.WriteLine($"No encuentro la carpeta: {documentsPath}");
    return;
}

// Lee los archivos y divide cada uno en párrafos.
foreach (var file in Directory.GetFiles(documentsPath, "*.md"))
{
    var text = await File.ReadAllTextAsync(file);
    var paragraphs = Regex.Split(text, @"\r?\n\s*\r?\n");

    foreach (var paragraph in paragraphs)
    {
        var content = paragraph.Trim();

        if (!string.IsNullOrWhiteSpace(content))
        {
            chunks.Add(new Chunk(
                Id: chunks.Count + 1,
                Source: Path.GetFileName(file),
                Content: content));
        }
    }
}

if (chunks.Count == 0)
{
    Console.WriteLine("No encontré fragmentos. Revisá que haya archivos .md en Documents.");
    return;
}

// Crea el índice invertido: palabra → fragmentos que la contienen.
var index = new Dictionary<string, HashSet<int>>();

foreach (var chunk in chunks)
{
    foreach (var word in GetWords(chunk.Content).Distinct())
    {
        if (!index.TryGetValue(word, out var chunkIds))
        {
            chunkIds = new HashSet<int>();
            index[word] = chunkIds;
        }

        chunkIds.Add(chunk.Id);
    }
}

Console.WriteLine($"Indexados {chunks.Count} fragmentos.");
Console.WriteLine("Escribí una pregunta (o 'salir' para terminar).");

while (true)
{
    Console.Write("\nPregunta: ");
    var question = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question) ||
        question.Equals("salir", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    // Cuenta cuántas palabras de la pregunta aparecen en cada fragmento.
    var scores = new Dictionary<int, int>();

    foreach (var word in GetWords(question).Distinct())
    {
        if (!index.TryGetValue(word, out var matchingChunkIds))
        {
            continue;
        }

        foreach (var chunkId in matchingChunkIds)
        {
            scores[chunkId] = scores.GetValueOrDefault(chunkId) + 1;
        }
    }

    var bestChunks = scores
        .Where(score => score.Value > 0)
        .OrderByDescending(score => score.Value)
        .ThenBy(score => score.Key)
        .Take(3)
        .Select(score => chunks.Single(chunk => chunk.Id == score.Key))
        .ToList();

    if (bestChunks.Count == 0)
    {
        Console.WriteLine("No encontré fragmentos relacionados en los documentos.");
        continue;
    }

    Console.WriteLine("\nFragmentos encontrados:");

    foreach (var chunk in bestChunks)
    {
        Console.WriteLine($"\n[{chunk.Source}]");
        Console.WriteLine(chunk.Content);
    }
}

static IEnumerable<string> GetWords(string text)
{
    var stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "puedo", "puede", "un", "una", "unos", "unas",
        "la", "el", "los", "las", "de", "del", "que",
        "si", "para", "por", "se", "y", "en", "a",
        "como", "es", "ser", "debe"
    };

    return Regex
        .Matches(text.ToLowerInvariant(), @"[\p{L}\p{Nd}]+")
        .Select(match => NormalizeWord(match.Value))
        .Where(word => !stopWords.Contains(word));
}

static string NormalizeWord(string word)
{
    return word switch
    {
        "cancelarse" or "cancelada" or "cancelado" or "cancelación" => "cancelar",
        "operación" or "operaciones" => "operacion",
        _ => word
    };
}

record Chunk(int Id, string Source, string Content);