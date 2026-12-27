using Avalonia.Controls;
using MsoPractical2;
using System;

namespace MsoPractical2.GUI;

public class GUIOutput : Output
{
    private readonly TextBox consoleTextBox;
    private readonly ConsoleOutput consoleOutput = new();

    public GUIOutput(TextBox consoleTextBox) {
        this.consoleTextBox = consoleTextBox;
    }

    public override void Display(string message) {
        consoleOutput.Display(message);
        consoleTextBox.Text += message + Environment.NewLine;
    }
}
