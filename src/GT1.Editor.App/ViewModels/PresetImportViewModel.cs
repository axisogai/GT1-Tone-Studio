using System.Collections.ObjectModel;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Win32;
using GT1.Editor.Presets.Parsing;

namespace GT1.Editor.App.ViewModels;

public sealed class PresetRawRecordRowViewModel
{
    public PresetRawRecordRowViewModel(int index, int offset, int length, string diagnostic)
    {
        Index = index;
        _offset = offset;
        Length = length;
        Diagnostic = diagnostic;
    }

    public int Index { get; }
    public string Offset => $"0x{_offset:X8}";
    private readonly int _offset;
    public int Length { get; }
    public string Diagnostic { get; }
}

public sealed class PresetImportViewModel : ObservableObject
{
    private string _filePath = string.Empty;
    private string _fileSize = "—";
    private string _sha256 = "—";
    private string _hexPreview = "—";
    private string _parserVersion = "—";
    private string _documentStatus = "Nenhum arquivo importado.";
    private string _statusMessage = "Selecione um arquivo .TSL para análise local.";
    private bool _isBusy;

    public PresetImportViewModel()
    {
        ImportCommand = new AsyncRelayCommand(SelectAndImportAsync, () => !IsBusy);
    }

    public AsyncRelayCommand ImportCommand { get; }
    public ObservableCollection<PresetRawRecordRowViewModel> RawRecords { get; } = [];
    public ObservableCollection<string> Diagnostics { get; } = [];

    public string FilePath { get => _filePath; private set => SetProperty(ref _filePath, value); }
    public string FileSize { get => _fileSize; private set => SetProperty(ref _fileSize, value); }
    public string Sha256 { get => _sha256; private set => SetProperty(ref _sha256, value); }
    public string HexPreview { get => _hexPreview; private set => SetProperty(ref _hexPreview, value); }
    public string ParserVersion { get => _parserVersion; private set => SetProperty(ref _parserVersion, value); }
    public string DocumentStatus { get => _documentStatus; private set => SetProperty(ref _documentStatus, value); }
    public string StatusMessage { get => _statusMessage; private set => SetProperty(ref _statusMessage, value); }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                ImportCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task SelectAndImportAsync()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Selecionar preset BOSS GT-1",
            Filter = "Presets BOSS GT-1 (*.TSL)|*.TSL|Todos os arquivos (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() != true)
            return;

        IsBusy = true;
        StatusMessage = "Lendo o arquivo local em modo somente leitura...";
        try
        {
            var result = await PresetFileImportService.ImportFileAsync(
                dialog.FileName, new UnrecognizedPresetParser());

            var document = result.Document;
            FilePath = dialog.FileName;
            FileSize = $"{document.SourceBytes.Length:N0} bytes";
            Sha256 = Convert.ToHexString(SHA256.HashData(document.SourceBytes.Span));
            var previewLength = Math.Min(128, document.SourceBytes.Length);
            HexPreview = previewLength == 0
                ? "(arquivo vazio)"
                : string.Join(" ", document.SourceBytes.Span[..previewLength].ToArray().Select(value => value.ToString("X2")))
                    + (previewLength < document.SourceBytes.Length ? " … (prévia limitada a 128 bytes)" : string.Empty);
            ParserVersion = result.ParserVersion;
            DocumentStatus = document.IsComplete
                ? "Documento interpretado"
                : "INCOMPLETO — conteúdo opaco, sem decodificação GT-1";

            RawRecords.Clear();
            foreach (var record in document.UnparsedRecords)
                RawRecords.Add(new PresetRawRecordRowViewModel(
                    record.Index, record.Offset, record.Bytes.Length,
                    record.Diagnostic ?? "Registro não interpretado."));

            Diagnostics.Clear();
            foreach (var diagnostic in document.Diagnostics)
                Diagnostics.Add(diagnostic);
            foreach (var warning in result.Warnings)
                if (!Diagnostics.Contains(warning))
                    Diagnostics.Add(warning);

            StatusMessage = "Importação concluída. O arquivo de origem não foi alterado; nenhum preset foi decodificado ou gravado.";
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            StatusMessage = $"Falha ao importar o arquivo: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
