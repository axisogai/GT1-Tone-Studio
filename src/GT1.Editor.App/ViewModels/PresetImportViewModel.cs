using System.Collections.ObjectModel;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Win32;
using GT1.Editor.Presets.Parsing;
using GT1.Editor.Presets.Inspection;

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

public sealed class Gt1TslPatchRowViewModel
{
    public Gt1TslPatchRowViewModel(Gt1TslPatchSummary patch)
    {
        Index = patch.Index;
        Name = patch.Name;
        PatchNumber = patch.PatchNumber ?? "—";
        Category = string.Join(" / ", new[] { patch.Category, patch.Subcategory }.Where(x => !string.IsNullOrWhiteSpace(x)));
        ParameterFields = patch.ParameterFieldCount;
        ChainPositions = patch.ChainPositionCount;
    }
    public int Index { get; }
    public string Name { get; }
    public string PatchNumber { get; }
    public string Category { get; }
    public int ParameterFields { get; }
    public int ChainPositions { get; }
}

public sealed class Gt1TslEffectRowViewModel
{
    public Gt1TslEffectRowViewModel(string patchName, string patchNumber, Gt1TslEffectSummary effect)
    {
        PatchName = patchName;
        PatchNumber = patchNumber;
        Module = effect.Module;
        ActivationState = effect.ActivationState;
        EffectName = effect.EffectName;
        TypeValue = effect.TypeValue?.ToString() ?? "—";
    }
    public string PatchName { get; }
    public string PatchNumber { get; }
    public string Module { get; }
    public string ActivationState { get; }
    public string EffectName { get; }
    public string TypeValue { get; }
}

public sealed class PresetImportViewModel : ObservableObject
{
    private string _filePath = string.Empty;
    private string _fileSize = "—";
    private string _sha256 = "—";
    private string _hexPreview = "—";
    private string _parserVersion = "—";
    private string _distinctByteValues = "—";
    private string _longestRun = "—";
    private string _documentStatus = "Nenhum arquivo importado.";
    private string _statusMessage = "Selecione um arquivo .TSL para análise local.";
    private bool _isBusy;

    public PresetImportViewModel()
    {
        ImportCommand = new AsyncRelayCommand(SelectAndImportAsync, () => !IsBusy);\n        StudioView = new StudioViewViewModel();
    }

    public AsyncRelayCommand ImportCommand { get; }\n    public StudioViewViewModel StudioView { get; }
    public ObservableCollection<PresetRawRecordRowViewModel> RawRecords { get; } = [];
    public ObservableCollection<string> Diagnostics { get; } = [];
    public ObservableCollection<Gt1TslPatchRowViewModel> Patches { get; } = [];
    public ObservableCollection<Gt1TslEffectRowViewModel> ActiveEffects { get; } = [];
    public string LiveSetName { get; private set; } = "—";
    public string PatchCount { get; private set; } = "—";

    public string FilePath { get => _filePath; private set => SetProperty(ref _filePath, value); }
    public string FileSize { get => _fileSize; private set => SetProperty(ref _fileSize, value); }
    public string Sha256 { get => _sha256; private set => SetProperty(ref _sha256, value); }
    public string HexPreview { get => _hexPreview; private set => SetProperty(ref _hexPreview, value); }
    public string ParserVersion { get => _parserVersion; private set => SetProperty(ref _parserVersion, value); }
    public string DistinctByteValues { get => _distinctByteValues; private set => SetProperty(ref _distinctByteValues, value); }
    public string LongestRun { get => _longestRun; private set => SetProperty(ref _longestRun, value); }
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
                dialog.FileName, new Gt1TslParser());

            var document = result.Document;\n            StudioView.Load(result.TslMetadata);
            FilePath = dialog.FileName;
            FileSize = $"{document.SourceBytes.Length:N0} bytes";
            Sha256 = Convert.ToHexString(SHA256.HashData(document.SourceBytes.Span));
            var binaryReport = PresetBinaryInspector.Inspect(document.SourceBytes, maxDumpBytes: 256);
            HexPreview = string.IsNullOrEmpty(binaryReport.HexDump) ? "(arquivo vazio)" : binaryReport.HexDump;
            DistinctByteValues = binaryReport.DistinctByteValues.ToString("N0");
            LongestRun = binaryReport.LongestRepeatedByteValue is byte repeatedValue
                ? $"{binaryReport.LongestRepeatedByteRun:N0} bytes iguais (0x{repeatedValue:X2}) a partir de 0x{binaryReport.LongestRepeatedByteRunOffset:X8}"
                : "Nenhuma sequência repetida";
            ParserVersion = result.ParserVersion;
            Patches.Clear();
            ActiveEffects.Clear();
            LiveSetName = result.TslMetadata?.LiveSetName ?? "—";
            PatchCount = result.TslMetadata?.Patches.Count.ToString("N0") ?? "—";
            if (result.TslMetadata is not null)
                foreach (var patch in result.TslMetadata.Patches)
                {
                    Patches.Add(new Gt1TslPatchRowViewModel(patch));
                    foreach (var effect in patch.ActiveEffects)
                        ActiveEffects.Add(new Gt1TslEffectRowViewModel(
                            patch.Name, patch.PatchNumber ?? "—", effect));
                }
            OnPropertyChanged(nameof(LiveSetName));
            OnPropertyChanged(nameof(PatchCount));

            DocumentStatus = result.TslMetadata is not null
                ? $"TSL GT-1 reconhecido — {result.TslMetadata.Patches.Count:N0} patch(es); parâmetros ainda sem mapeamento semântico validado"
                : "INCOMPLETO — estrutura não reconhecida; conteúdo preservado como opaco";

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

            StatusMessage = result.TslMetadata is not null
                ? "LiveSet lido em modo somente leitura. Metadados identificados; nenhum preset foi gravado e os bytes originais foram preservados."
                : "Arquivo lido em modo somente leitura; estrutura não reconhecida e bytes originais preservados.";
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
