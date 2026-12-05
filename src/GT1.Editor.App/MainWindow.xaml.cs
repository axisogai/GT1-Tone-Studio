using GT1.Editor.App.ViewModels;
using Microsoft.Win32;

namespace GT1.Editor.App;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new PresetLibraryViewModel();
    }

    private void BrowseFolder_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is not PresetLibraryViewModel viewModel)
            return;

        var dialog = new OpenFolderDialog
        {
            Title = "Selecione a pasta que contém os presets do BOSS GT-1",
            InitialDirectory = System.IO.Directory.Exists(viewModel.DirectoryPath)
                ? viewModel.DirectoryPath
                : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Multiselect = false
        };

        if (dialog.ShowDialog(this) == true)
            viewModel.DirectoryPath = dialog.FolderName;
    }
}
