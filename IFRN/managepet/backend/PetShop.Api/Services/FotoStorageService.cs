using System.Text.RegularExpressions;

namespace PetShop.Api.Services;

public partial class FotoStorageService : IFotoStorageService
{
    private const string UploadsFolder = "uploads/animais";
    private readonly IWebHostEnvironment _env;

    public FotoStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string Salvar(string base64OuDataUrl)
    {
        var match = DataUrlRegex().Match(base64OuDataUrl);
        var extensao = "jpg";
        var conteudoBase64 = base64OuDataUrl;

        if (match.Success)
        {
            var mime = match.Groups["mime"].Value;
            extensao = mime switch
            {
                "image/png" => "png",
                "image/webp" => "webp",
                "image/gif" => "gif",
                _ => "jpg",
            };
            conteudoBase64 = match.Groups["data"].Value;
        }

        var bytes = Convert.FromBase64String(conteudoBase64);

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var destinoDir = Path.Combine(webRoot, UploadsFolder);
        Directory.CreateDirectory(destinoDir);

        var nomeArquivo = $"{Guid.NewGuid()}.{extensao}";
        var destinoCompleto = Path.Combine(destinoDir, nomeArquivo);
        File.WriteAllBytes(destinoCompleto, bytes);

        return $"/{UploadsFolder}/{nomeArquivo}";
    }

    public void Remover(string? caminhoRelativo)
    {
        if (string.IsNullOrWhiteSpace(caminhoRelativo))
        {
            return;
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var caminhoCompleto = Path.Combine(webRoot, caminhoRelativo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        if (File.Exists(caminhoCompleto))
        {
            File.Delete(caminhoCompleto);
        }
    }

    [GeneratedRegex(@"^data:(?<mime>image\/[a-zA-Z0-9.+-]+);base64,(?<data>.+)$")]
    private static partial Regex DataUrlRegex();
}
