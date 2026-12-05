using System.Collections.ObjectModel;
using System.IO;
using Microsoft.Win32;
using GT1.Editor.Presets.Inspection;

namespace GT1.Editor.App.ViewModels;

public sealed class BinaryDifferenceRowViewModel
{
    public BinaryDifferenceRowViewModel(ByteDifferenceRange range)
    {
        Offset = $"0x{range.Offset:X8}";
        Length = range.Length;
        LeftHex = string.IsNullOrEmpty(range.LeftHex) ? "(sem bytes)" : range.LeftHex;
        RightHex = string.IsNullOrEmpty(range.RightHex) ? "(sem bytes)" : range.RightHex;
    }

    public string Offset { get; }
    public int Length { get; }
    public string LeftHex { get; }
    public string RightHex { get; }
}

public sealed class PresetCompareViewModel : ObservableObject
{
    private string _leftPath = "—";
    private string _rightPath = "—";
    private string _summary = "Selecione dois arquivos .TSL para comparar os bytes localmente.";
    private string _leftSha256 = "—";
    private string _rightSha256 = "—";
    private bool _isBusy;

    public PresetCompareViewModel()
    {
        CompareCommand = new AsyncRelayCommand(SelectAndCompareAsync, () => !IsBusy);
    }

    public AsyncRelayCommand CompareCommand { get; }
    public ObservableCollection<BinaryDifferenceRowViewModel> Differences { get; } = [];

    public string LeftPath { get => _leftPath; private set => SetProperty(ref _leftPath, value); }
    public string RightPath { get => _rightPath; private set => SetProperty(ref _rightPath, value); }
    public string Summary { get => _summary; private set => SetProperty(ref _summary, value); }
    public string LeftSha256 { get => _leftSha256; private set => SetProperty(ref _leftSha256, value); }
    public string RightSha256 { get => _rightSha256; private set => SetProperty(ref _rightSha256, value); }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                CompareCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task SelectAndCompareAsync()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Selecione exatamente dois presets para comparação",
            Filter = "Presets BOSS GT-1 (*.TSL)|*.TSL|Todos os arquivos (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = true
        };

        if (dialog.ShowDialog() != true)
            return;

        if (dialog.FileNames.Length != 2)
        {
            Summary = "Selecione exatamente dois arquivos. Nenhum arquivo foi analisado.";
            return;
        }

        IsBusy = true;
        Summary = "Comparando arquivos locais em modo somente leitura...";
        try
        {
            var report = await PresetFileComparisonService.CompareFilesAsync(
                dialog.FileNames[0], dialog.FileNames[1]);

            LeftPath = dialog.FileNames[0];
            RightPath = dialog.FileNames[1];
            LeftSha256 = report.LeftSha256;
            RightSha256 = report.RightSha256;

            Differences.Clear();
            foreach (var range in report.DifferenceRanges)
                Differences.Add(new BinaryDifferenceRowViewModel(range));

            Summary = report.AreIdentical
                ? $"Arquivos idênticos: {report.LeftLength:N0} bytes. SHA-256 igual."
                : $"Comparação concluída: {report.LeftLength:N0} vs. {report.RightLength:N0} bytes; " +
                  $"{report.CommonPrefixLength:N0} byte(s) iniciais iguais; " +
                  $"{report.DifferentByteCount:N0} byte(s) diferentes em {report.DifferenceRanges.Count:N0} intervalo(s). " +
                  "Diferenças são observações brutas, não campos decodificados do GT-1.";
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Summary = $"Falha na comparação: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
