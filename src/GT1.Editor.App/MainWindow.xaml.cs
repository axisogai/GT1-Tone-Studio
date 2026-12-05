using GT1.Editor.App.ViewModels;

namespace GT1.Editor.App;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new PresetLibraryViewModel();
    }
}
