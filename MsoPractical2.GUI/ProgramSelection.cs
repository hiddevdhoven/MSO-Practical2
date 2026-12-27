using System.Collections.Generic;
using System.Linq;

namespace MsoPractical2.GUI;

public class ProgramSelection
{
    public ProgramSelection(IEnumerable<string> programs, IEnumerable<string> levels) {
        Programs = programs.OrderBy(name => name).ToArray();
        Levels = levels.OrderBy(name => name).ToArray();
    }

    public IReadOnlyList<string> Programs { get; }
    public IReadOnlyList<string> Levels { get; }
    public string? SelectedProgramName { get; private set; }
    public string? SelectedLevelName { get; private set; }
    public string? ActiveProgramName { get; private set; }
    public string? ActiveLevelName { get; private set; }
    public string? SelectedFilePath { get; private set; }
    public string? ActiveFilePath { get; private set; }

    public void SelectProgram(string programName) {
        SelectedProgramName = programName;
        SelectedLevelName = null;
        SelectedFilePath = null;
    }

    public void SelectLevel(string levelName) {
        SelectedLevelName = levelName;
        SelectedProgramName = null;
        SelectedFilePath = null;
    }

    public void SelectFile(string filePath) {
        SelectedFilePath = filePath;
        SelectedProgramName = null;
        SelectedLevelName = null;
    }

    public void ClearSelectedFile() {
        SelectedFilePath = null;
    }

    public void ActivateSelection() {
        ActiveProgramName = SelectedProgramName;
        ActiveLevelName = SelectedLevelName;
        ActiveFilePath = SelectedFilePath;
        SelectedProgramName = null;
        SelectedLevelName = null;
        SelectedFilePath = null;
    }
}
