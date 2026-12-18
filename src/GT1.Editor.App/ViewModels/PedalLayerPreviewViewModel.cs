using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using GT1.Editor.Core.Presentation;

namespace GT1.Editor.App.ViewModels;

/// <summary>
/// Development-only visual acceptance surface for user-supplied layered wah/expression artwork.
/// It is isolated from preset state and never communicates with the GT-1.
/// </summary>
public sealed class PedalLayerPreviewViewModel : ObservableObject
{
    private readonly AxisAngleRotation3D _topRotation = new(new Vector3D(1, 0, 0), 0);
    private PedalLayerPreviewItem? _selectedPedal;
    private int _pedalPosition = 50;

    public PedalLayerPreviewViewModel()
    {
        AddPedal("Cry Baby", "cry-baby", "wah", 0.437, -20);
        AddPedal("RMC Real McCoy", "rmc", "wah", 0.428, -20);
        AddPedal("VOX V846", "vox", "wah", 0.419, -20);
        AddPedal("Colorsound", "colorsound", "wah", 0.415, -20);
        AddPedal("BOSS Wah 2", "boss-wah-2", "wah", 0.404, -20);
        AddPedal("Boomerang", "boomerang", "expression", 0.1, 0);
        AddPedal("POD XT", "pod-xt", "expression", 0.1, 0);
        AddPedal("BOSS Expression", "boss-expression", "expression", 0.1, 0);

        SelectedPedal = Pedals.FirstOrDefault(item => item.Id == "cry-baby");
        UpdateRotation();
    }

    public ObservableCollection<PedalLayerPreviewItem> Pedals { get; } = [];

    public PedalLayerPreviewItem? SelectedPedal
    {
        get => _selectedPedal;
        set
        {
            if (!SetProperty(ref _selectedPedal, value))
                return;

            OnPropertyChanged(nameof(HasSelectedImages));
            OnPropertyChanged(nameof(SelectedPedalStatus));
        }
    }

    public int PedalPosition
    {
        get => _pedalPosition;
        set
        {
            var normalized = Math.Clamp(value, 0, 100);
            if (!SetProperty(ref _pedalPosition, normalized))
                return;

            UpdateRotation();
        }
    }

    public double RotationDegrees => PedalTreadleMotion.ToRotationDegrees(PedalPosition);
    public string RotationLabel => $"{RotationDegrees:+0.0;-0.0;0.0}°";
    public AxisAngleRotation3D TopRotation => _topRotation;
    public bool HasSelectedImages => SelectedPedal?.BaseImage is not null && SelectedPedal.TopImage is not null;

    public string SelectedPedalStatus => SelectedPedal is null
        ? "Selecione um conjunto de imagens."
        : HasSelectedImages
            ? "Base fixa; somente o topo inclina em profundidade no eixo horizontal da dobradiça. Eixo ajustado para a região entre o primeiro e o segundo terços da plataforma."
            : "Uma ou mais imagens não foram encontradas no pacote da aplicação.";

    private void AddPedal(string displayName, string id, string category, double hingeY, double topOffsetPixelsY)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "data", "assets", "pedals", "layered-preview", id);
        Pedals.Add(new PedalLayerPreviewItem(
            id,
            displayName,
            category,
            LoadImage(Path.Combine(folder, "base.png")),
            LoadImage(Path.Combine(folder, "top.png")),
            new Point(0.5, hingeY), topOffsetPixelsY));
    }

    private void UpdateRotation()
    {
        _topRotation.Angle = RotationDegrees;
        OnPropertyChanged(nameof(RotationDegrees));
        OnPropertyChanged(nameof(RotationLabel));
    }

    private static ImageSource? LoadImage(string path)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or UriFormatException)
        {
            return null;
        }
    }
}

public sealed record PedalLayerPreviewItem(
    string Id,
    string DisplayName,
    string Category,
    ImageSource? BaseImage,
    ImageSource? TopImage,
    Point HingePivot,
    double TopOffsetPixelsY)
{
    public double HingeCenterY => PedalTreadleProjection.ToWorldY(HingePivot.Y);
    public double TopOffsetY => PedalTreadleProjection.ToWorldOffsetY(TopOffsetPixelsY);
}
