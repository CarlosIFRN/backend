namespace PetShop.Api.Services;

public interface IFotoStorageService
{
    /// <summary>Decodifica um data URL/base64 e salva em wwwroot/uploads/animais, retornando o caminho relativo.</summary>
    string Salvar(string base64OuDataUrl);

    void Remover(string? caminhoRelativo);
}
