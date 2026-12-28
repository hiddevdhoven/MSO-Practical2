using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MsoPractical2.GUI;

public class ProgramSelection
{
    public enum FileType { Program, Level }

    public ProgramSelection(IEnumerable<string> programs, IEnumerable<string> levels) {
        // Store possible predefined programs and levels
        Programs = programs.OrderBy(name => name).ToArray();
        Levels = levels.OrderBy(name => name).ToArray();
    }

    public IReadOnlyList<string> Programs { get; }
    public IReadOnlyList<string> Levels { get; }

    // Used to store what is currently selected (before pressing ImportButton)
    public string? ActiveProgramName { get; private set; }
    public string? ActiveLevelName { get; private set; }
    public string? ActiveFilePath { get; private set; }
    public FileType? ActiveFileType { get; private set; }

    public void SelectProgram(string programName) {
        ActiveProgramName = programName;
        ActiveLevelName = null;
        ActiveFilePath = null;
        ActiveFileType = null;
    }

    public void SelectLevel(string levelName) {
        ActiveLevelName = levelName;
        ActiveProgramName = null;
        ActiveFilePath = null;
        ActiveFileType = null;
    }

    public void SelectFile(string filePath) {
        ActiveFileType = Path.GetExtension(filePath).ToLowerInvariant() switch {
            // only accept our custom file extensions
            ".msoprogr" => FileType.Program,
            ".msolevel" => FileType.Level,
            _ => throw new InvalidDataException("Select a .msoprogr or .msolevel file!")
        };
        ActiveFilePath = filePath;
        ActiveProgramName = null;
        ActiveLevelName = null;
    }

    public void ClearSelection() {
        ActiveProgramName = null;
        ActiveLevelName = null;
        ActiveFilePath = null;
        ActiveFileType = null;
    }
}
