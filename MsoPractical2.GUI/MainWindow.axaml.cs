using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsoPractical2;
using System;
using System.Diagnostics;
using System.Linq;

namespace MsoPractical2.GUI;

public partial class MainWindow : Window
{
    private readonly GridPainter painter = new();
    private readonly Main app;

    public MainWindow() {
        InitializeComponent();
        SetSizeAndPosition();
        app = new Main(new GUIOutput(ConsoleTextBox));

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

    private void Button_OnClick(object? sender, RoutedEventArgs e) {
        Debug.WriteLine("Click!");
    }
}
