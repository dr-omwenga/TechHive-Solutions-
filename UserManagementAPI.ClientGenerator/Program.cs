using NSwag;
using NSwag.CodeGeneration.CSharp;

namespace UserManagementAPI.ClientGenerator;

internal static class Program {
    private const string DefaultSwaggerUrl = "http://localhost:5143/swagger/v1/swagger.json";

    public static async Task<int> Main(string[] args)  {
        var swaggerJsonUrl = args.Length > 0 ? args[0] : DefaultSwaggerUrl;
        var outputPath = args.Length > 1
            ? args[1]
            : Path.Combine(Directory.GetCurrentDirectory(), "GeneratedClient.cs");

        try {
            using var httpClient = new HttpClient();
            var swaggerJson = await httpClient.GetStringAsync(swaggerJsonUrl);
            var document = await OpenApiDocument.FromJsonAsync(swaggerJson);

            var settings = new CSharpClientGeneratorSettings {
                ClassName = "UserManagementApiClient",
                CSharpGeneratorSettings =
                {
                    Namespace = "UserManagementAPI.Client"
                }
            };

            var generator = new CSharpClientGenerator(document, settings);
            var code = generator.GenerateFile();

            await File.WriteAllTextAsync(outputPath, code);

            Console.WriteLine($"Client code generated at: {outputPath}");
            Console.WriteLine($"Swagger source: {swaggerJsonUrl}");
            return 0;
        } catch (Exception ex) {
            Console.Error.WriteLine("Failed to generate client code.");
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
