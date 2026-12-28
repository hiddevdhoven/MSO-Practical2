namespace MsoPractical2.Commands;

// The conditions until which this command repeats
public enum UntilConditions {
    WallAhead,
    GridEdge
}

// Repeats a nested list of commands, until encountering a wall or edge
public class RepeatUntil : Command
{
    public RepeatUntil(UntilConditions condition, IEnumerable<Command>? instructions = null) {
        Condition = condition;
        // If instructions are missing, create an empty list
        Instructions = instructions?.ToList() ?? new List<Command>();
    }

    public UntilConditions Condition { get; }
    public List<Command> Instructions { get; }

    // Checks whether all nested commands are valid.
    public override bool CheckValidity(Character character) {
        return Enum.IsDefined(Condition) && Instructions.All(command => command.CheckValidity(character));
    }

    // error handling?
    public override void Execute(Character character) =>
        throw new InvalidOperationException("RepeatUntil requires a grid.");

    // Executes all nested commands until the command's condition is true
    public override void Execute(Character character, Grid grid) {
        while (!CheckCondition(character, grid))
            foreach (var command in Instructions)
                command.Execute(character, grid);
    }

    public bool CheckCondition(Character character, Grid grid) {
        Coordinate nextPos = character.Facing switch {
            Direction.East => new Coordinate(character.Location.X + 1, character.Location.Y),
            Direction.South => new Coordinate(character.Location.X, character.Location.Y - 1),
            Direction.West => new Coordinate(character.Location.X - 1, character.Location.Y),
            Direction.North => new Coordinate(character.Location.X, character.Location.Y + 1),
            _ => throw new ArgumentOutOfRangeException("Character doesn't have a valid Facing direction!")
        };

        return Condition switch {
            UntilConditions.WallAhead => grid.IsWall(nextPos),
            UntilConditions.GridEdge => grid.IsGridEdge(nextPos),
            _ => throw new ArgumentOutOfRangeException("RepeatUntil command doesn't have a valid condition!")
        };
    }

    public override string LogMessage() => $"Repeat until {Condition}";

    // Visits this command and all nested commands
    public override void Accept(IVisitor visitor) {
        visitor.Visit(this);
        foreach (var instruction in Instructions)
            instruction.Accept(visitor);
    }
}
