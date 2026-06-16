using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json.Linq;

public class Program
{
    static async Task Main()
    {
        try
        {
            // Tìm Calculator.cs
            string? calculatorPath =
                FindUpwardFile(AppContext.BaseDirectory, "Calculator.cs");

            if (calculatorPath == null)
            {
                Console.WriteLine("Calculator.cs not found");
                return;
            }

            Console.WriteLine($"Found: {calculatorPath}");

            string methodCode =
                await File.ReadAllTextAsync(calculatorPath, Encoding.UTF8);

            var prompt = $"""
Generate ONLY valid C# xUnit test code.

Rules:
1. Return ONLY C# source code.
2. Do NOT explain anything.
3. Do NOT use markdown.
4. Do NOT use ``` fences.
5. Do NOT write shell commands.
6. Do NOT write Install-Package commands.
7. The code must compile directly.
8. Use xUnit.
9. Include all required using statements.

Code:
{methodCode}
""";

            var client = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(5)
            };

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", "lm-studio");

            var body = new
            {
                model = "openai/gpt-oss-20b",
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },
                max_tokens = 800,
                temperature = 0.2,
                stream = false
            };

            string json =
                System.Text.Json.JsonSerializer.Serialize(body);

            var response = await client.PostAsync(
                "http://localhost:1234/v1/chat/completions",
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"));

            response.EnsureSuccessStatusCode();

            string responseText =
                await response.Content.ReadAsStringAsync();

            string raw =
                JObject.Parse(responseText)["choices"]![0]!["message"]!["content"]!
                .ToString();

            string unitTestCode = StripCodeFence(raw);

            string unitTestDir =
                Path.GetFullPath(
                    Path.Combine(
                        Path.GetDirectoryName(calculatorPath)!,
                        "..",
                        "UnitTest"));

            Directory.CreateDirectory(unitTestDir);

            string outputFile =
                Path.Combine(unitTestDir, "UnitTest_Generated.cs");

            await File.WriteAllTextAsync(
                outputFile,
                unitTestCode,
                Encoding.UTF8);

            Console.WriteLine($"Saved: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR:");
            Console.WriteLine(ex.Message);
        }
    }

    static string? FindUpwardFile(
        string startDirectory,
        string fileName,
        int maxLevel = 8)
    {
        DirectoryInfo? dir = new DirectoryInfo(startDirectory);

        for (int i = 0; i < maxLevel && dir != null; i++)
        {
            string candidate =
                Path.Combine(dir.FullName, fileName);

            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        return null;
    }

    static string StripCodeFence(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        text = text.Trim();

        if (text.StartsWith("```"))
        {
            int firstNewLine = text.IndexOf('\n');

            if (firstNewLine >= 0)
            {
                text = text.Substring(firstNewLine + 1);
            }

            int lastFence = text.LastIndexOf("```");

            if (lastFence >= 0)
            {
                text = text.Substring(0, lastFence);
            }
        }

        return text.Trim();
    }
}