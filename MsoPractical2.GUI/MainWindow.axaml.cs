using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Linq;

namespace MsoPractical2.GUI;

public partial class MainWindow : Window
{
    private readonly GridPainter painter = new();
    private readonly Main app;
    private readonly GUIOutput guiOutput;
    private readonly ProgramSelection selection;

    public MainWindow() {
        InitializeComponent();
        SetSizeAndPosition();
        guiOutput = new GUIOutput(ConsoleTextBox);
        app = new Main(guiOutput);

        selection = new ProgramSelection(app.savedPrograms.Keys, app.savedLevels.Keys);
        ProgramsList.ItemsSource = selection.Programs;
        LevelsList.ItemsSource = selection.Levels;

        var level = app.savedLevels.Values.FirstOrDefault();
        painter.Paint(GridCanvas, level);
    }

    private void SetSizeAndPosition() {
        // program should launch on second window if it exists
        var screen = Screens.All.FirstOrDefault(screen => !screen.IsPrimary) ?? Screens.Primary;
        if (screen is null) return;

        var scale = screen.Scaling;
        Width = Math.Max(MinWidth, screen.Bounds.Width / scale * 0.8);
        Height = Math.Max(MinHeight, screen.Bounds.Height / scale * 0.75);

        var windowWidth = Width * scale;
        var windowHeight = Height * scale;

        // launch program off-center in top-left corner
        var availableWidth = Math.Max(0, screen.Bounds.Width - windowWidth);
        var availableHeight = Math.Max(0, screen.Bounds.Height - windowHeight);
        var left = screen.Bounds.X + (int)(availableWidth * 0.3);
        var top = screen.Bounds.Y + (int)(availableHeight * 0.3);
        Position = new PixelPoint(left, top);
    }

    private void ProgramsList_Select(object? sender, SelectionChangedEventArgs e) {
        if (ProgramsList.SelectedItem is not string programName) return;
        // update selection and remove possible old selection
        selection.SelectProgram(programName);
        LevelsList.SelectedItem = null;
        FromFileButton.Classes.Remove("selected");
        ImportButton.Content = "Import selected program";
        ImportButton.IsEnabled = true;
    }

    private void LevelsList_Select(object? sender, SelectionChangedEventArgs e) {
        if (LevelsList.SelectedItem is not string levelName) return;
        // update selection and remove possible old selection
        selection.SelectLevel(levelName);
        ProgramsList.SelectedItem = null;
        FromFileButton.Classes.Remove("selected");
        ImportButton.Content = "Import selected level";
        ImportButton.IsEnabled = true;
    }

    private async void FromFileButton_OnClick(object? sender, RoutedEventArgs e) {
        // remove possible old selection
        selection.ClearSelection();
        ProgramsList.SelectedItem = null;
        LevelsList.SelectedItem = null;
        FromFileButton.Classes.Remove("selected");
        ImportButton.Content = "Import";
        ImportButton.IsEnabled = false;

        // use file picker to select a file
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions {
            Title = "Select a program or level file",
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("Program/level files") { Patterns = ["*.msoprogr", "*.msolevel"] }]
        });
        if (files.Count == 0) return;

        // check if file can be selected
        string filePath = files[0].Path.LocalPath;
        try {
            selection.SelectFile(filePath);
        } catch (InvalidDataException ex) {
            guiOutput.Display($"Failed to select file: {ex.Message}");
            return;
        }

        // visually select "From file" option and update ImportButton text
        FromFileButton.Classes.Add("selected");
        string fileType = (selection.ActiveFileType == ProgramSelection.FileType.Program) ? "program "
            : (selection.ActiveFileType == ProgramSelection.FileType.Level) ? "level "
            : "";
        ImportButton.Content = $"Import {fileType}'{Path.GetFileNameWithoutExtension(filePath)}'";
        ImportButton.IsEnabled = true;
    }

    private void ImportButton_OnClick(object? sender, RoutedEventArgs e) {
        // detect if we're importing a program or level
        if (selection.ActiveProgramName is not null ||
            selection.ActiveFileType == ProgramSelection.FileType.Program) {
            LoadProgram();
        } else if (selection.ActiveLevelName is not null ||
                   selection.ActiveFileType == ProgramSelection.FileType.Level) {
            LoadLevel();
        }

        // clear selection
        selection.ClearSelection();
        ProgramsList.SelectedItem = null;
        LevelsList.SelectedItem = null;
        FromFileButton.Classes.Remove("selected");
        ImportButton.Content = "Import";
        ImportButton.IsEnabled = false;
    }

    private void LoadProgram() {
        // Load program from predefined ones or from path
        try {
            if (selection.ActiveProgramName is not null)
                app.SelectProgram(selection.ActiveProgramName);
            else if (selection.ActiveFilePath is not null)
                app.SelectProgramFromFile(selection.ActiveFilePath);
        } catch (Exception ex) {
            guiOutput.Display($"Failed to load program: {ex.Message}");
        }
    }

    private void LoadLevel() {
        // Load level from predefined ones or from path
        try {
            if (selection.ActiveLevelName is not null)
                app.LoadLevel(selection.ActiveLevelName);
            else if (selection.ActiveFilePath is not null)
                app.LoadLevelFromFile(selection.ActiveFilePath);

            if (app.CurrentLevel is not null)
                painter.Paint(GridCanvas, app.CurrentLevel);
        } catch (Exception ex) {
            guiOutput.Display($"Failed to load level: {ex.Message}");
        }
    }
}
