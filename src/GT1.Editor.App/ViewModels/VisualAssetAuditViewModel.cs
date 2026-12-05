using System.Collections.ObjectModel;
using System.IO;
using GT1.Editor.Infrastructure.VisualAssets;

namespace GT1.Editor.App.ViewModels;

public sealed class VisualAssetAuditRowViewModel
{
    public VisualAssetAuditRowViewModel(VisualAssetAuditEntry entry)
    {
        AssetId = entry.AssetId;
        FileName = entry.FileName;
        FileStatus = entry.FileStatus.ToString();
        PngStatus = entry.PngStatus?.ToString() ?? "Não inspecionado";
        Dimensions = entry.Width is not null && entry.Height is not null
            ? $"{entry.Width} × {entry.Height}" : "—";
        Format = entry.BitDepth is not null && entry.ColorType is not null
            ? $"{entry.BitDepth} bit · tipo {entry.ColorType}" : "—";
        FileSize = entry.FileLength is not null
            ? $"{entry.FileLength.Value:N0} bytes" : "—";
        Message = entry.Message ?? string.Empty;
    }

    public string AssetId { get; }
    public string FileName { get; }
    public string FileStatus { get; }
    public string PngStatus { get; }
    public string Dimensions { get; }
    public string Format { get; }
    public string FileSize { get; }
    public string Message { get; }
}

public sealed class VisualAssetAuditViewModel : ObservableObject
{
    private string _assetDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "GT1");
    private string _statusMessage = "Selecione a pasta local que contém os 38 PNGs e execute a auditoria.";
    private bool _isBusy;
    private string _summary = "Auditoria ainda não executada.";

    public VisualAssetAuditViewModel()
    {
        AuditCommand = new AsyncRelayCommand(AuditAsync, () => !IsBusy);
    }

    public ObservableCollection<VisualAssetAuditRowViewModel> Entries { get; } = [];
    public AsyncRelayCommand AuditCommand { get; }

    public string AssetDirectory
    {
        get => _assetDirectory;
        set => SetProperty(ref _assetDirectory, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                AuditCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task AuditAsync()
    {
        if (string.IsNullOrWhiteSpace(AssetDirectory))
        {
            StatusMessage = "Informe a pasta local dos PNGs.";
            return;
        }

        IsBusy = true;
        StatusMessage = "Inspecionando os assets em modo somente leitura...";
        try
        {
            var result = await Task.Run(() =>
            {
                var dataRoot = Path.Combine(AppContext.BaseDirectory, "data", "assets");
                var manifestPath = Path.Combine(dataRoot, "asset-manifest.v1.json");
                var bindingsPath = Path.Combine(dataRoot, "visual-bindings.v1.json");
                var manifestJson = File.ReadAllText(manifestPath);
                var bindingsJson = File.ReadAllText(bindingsPath);
                var catalog = new VisualAssetCatalogLoader().Load(manifestJson, bindingsJson);
                return new VisualAssetCatalogAuditor(
                    new VisualAssetPathResolver(AssetDirectory)).Audit(catalog);
            });

            Entries.Clear();
            foreach (var entry in result.Entries)
                Entries.Add(new VisualAssetAuditRowViewModel(entry));

            var s = result.Summary;
            Summary = $"Total: {s.TotalAssets}  |  Disponíveis: {s.AvailableFiles}  |  Ausentes: {s.MissingFiles}  |  Caminhos inválidos: {s.InvalidPaths}  |  PNGs válidos: {s.ValidPngFiles}  |  PNGs inválidos: {s.InvalidPngFiles}";
            StatusMessage = "Auditoria concluída. Nenhum arquivo foi alterado.";
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException or ArgumentException or InvalidDataException
            or System.Text.Json.JsonException or NotSupportedException)
        {
            StatusMessage = $"Não foi possível concluir a auditoria: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
