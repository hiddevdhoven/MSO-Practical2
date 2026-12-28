namespace MsoPractical2;

public class Main {
    // Stores all programs loaded by the application
    public readonly Dictionary<string, Program> savedPrograms = new();
    public readonly Dictionary<string, Level> savedLevels = new();
    private readonly Output output;
    private readonly Input input;

    // Imports program or level files
    private readonly ProgramImporter programImporter;
    private readonly LevelImporter levelImporter;

    // Only used for tracking GUI program/level state
    public ExecutionState? ProgramState { get; private set; }
    public Level? CurrentLevel { get; private set;}

    // Create the application and load predefined programs
    public Main(Output? output = null) {
        // default to ConsoleOutput if one isn't provided
        this.output = output ?? new ConsoleOutput();
        input = new Input();
        programImporter = new ProgramImporter(savedPrograms);
        levelImporter = new LevelImporter(savedLevels);
        CreatePredefinedPrograms();
        CreatePredefinedLevels();
        this.output.Display("Program started!\n");
    }

    // Logic loop (for console), runs until the user exits the application
    public void Run() {
        while (true) {
            var sortedKeys = savedPrograms.Keys.ToArray();
            Array.Sort(sortedKeys);
            output.Display("Available programs: " + String.Join(", ", sortedKeys) + "\n");
            var (action, target) = input.ReadCommand();

            switch (action) {
                case "run":
                    RunProgram(target);
                    break;
                case "metrics":
                    ShowMetrics(target);
                    break;
                case "import":
                    TryImport(target);
                    break;
                case "exit":
                    output.Display("Exiting application.\n");
                    Thread.Sleep(2000);
                    Environment.Exit(0);
                    break;
                default:
                    throw new InvalidOperationException($"Unknown action: {action}");
            }
            output.Display("\n");
        }
    }

    // Runs a program and shows its log
    private void RunProgram(string programName) {
        if (!savedPrograms.TryGetValue(programName, out var selectedProgram)) {
            output.Display($"Program {programName} not found.");
            return;
        }
        var execution = new ExecutionState(selectedProgram);
        output.Display($"Running {programName}...");
        execution.FullyExecute();
        output.Display(String.Join(", ", execution.ActionLog) + ".");
        output.Display(execution.GetEndState());
    }

    // selecting a predefined program from the GUI by name
    public void SelectProgram(string programName) {
        ProgramState = null;
        if (!savedPrograms.TryGetValue(programName, out var program))
            throw new KeyNotFoundException($"Program {programName} not found.");

        ProgramState = new ExecutionState(program);
        output.Display($"Loaded program '{programName}'");
    }

    // selecting a program from the GUI by path
    public void SelectProgramFromFile(string filePath) {
        ProgramState = null;
        var program = programImporter.ImportProgram(filePath, readOnly: false, temporary: true);
        ProgramState = new ExecutionState(program);
        output.Display($"Loaded custom program '{program.name}'");
    }

    // selecting a predefined level from the GUI by name
    public void LoadLevel(string levelName) {
        if (!savedLevels.TryGetValue(levelName, out var level))
            throw new KeyNotFoundException($"Level {levelName} not found.");

        CurrentLevel = level;
        output.Display($"Loaded level '{levelName}'");
    }

    // selecting a level from the GUI by path
    public void LoadLevelFromFile(string filePath) {
        CurrentLevel = levelImporter.ImportLevel(filePath, temporary: true);
        output.Display($"Loaded custom level '{CurrentLevel.name}'");
    }

    // Shows metrics about a program
    private void ShowMetrics(string programName) {
        if (!savedPrograms.TryGetValue(programName, out var selectedProgram)) {
            output.Display($"Program {programName} not found.");
            return;
        }
        var metrics = new MetricsState(selectedProgram);
        output.Display($"Calculated metrics for {programName}.");
        output.Display($"Total commands:  {metrics.TotalCommands}");
        output.Display($"Maximum nesting: {metrics.MaxNesting}");
        output.Display($"Total repeats:   {metrics.TotalRepeats}");
    }

    // Attempt to import a program and catch errors
    private void TryImport(string filePath) {
        try {
            programImporter.ImportProgram(filePath);
            string name = Path.GetFileNameWithoutExtension(filePath);
            output.Display($"Imported {name}.");
        } catch (FileNotFoundException ex) {
            output.Display($"Program path was invalid: {ex.Message}");
            output.Display($"Current directory: {AppContext.BaseDirectory}");
        } catch (Exception ex) {
            output.Display($"Failed to import program from {filePath}.");
            output.Display($"Error: {ex.Message}");
        }
    }

    // Imports all predefined programs in the PreDefinedPrograms folder
    private void CreatePredefinedPrograms() {
        string folder = Path.Combine(AppContext.BaseDirectory, "PreDefinedPrograms");
        foreach (string filePath in Directory.GetFiles(folder, "*.msoprogr")) {
            try {
                programImporter.ImportProgram(filePath, true);
            } catch (FileNotFoundException ex) {
                output.Display($"Default Program file not found: {ex.Message}");
            } catch (Exception ex) {
                output.Display($"Error importing default Program file: {ex.Message}");
            }
        }
    }
    private void CreatePredefinedLevels() {
        string folder = Path.Combine(AppContext.BaseDirectory, "PreDefinedLevels");
        foreach (string filePath in Directory.GetFiles(folder, "*.msolevel")) {
            try {
                levelImporter.ImportLevel(filePath, true);
            } catch (FileNotFoundException ex) {
                output.Display($"Default Level file not found: {ex.Message}");
            } catch (Exception ex) {
                output.Display($"Error importing default Level file: {ex.Message}");
            }
        }
    }
}

// Entry point for the application because Main cannot contain a Main method
public static class Start
{
    public static void Main() => new Main().Run();
}
