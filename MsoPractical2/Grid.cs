namespace MsoPractical2;

// Stores the latest position of each character
public class Grid
{
    // Store character positions in a Dictionary so there are no bounds if no level is used
    private readonly Dictionary<int, Position> charPositions = new();
    public bool IsInfinite = true;
    public CellType[,]? Cells { get; }
    public int? EdgeX { get; }
    public int? EdgeY { get; }

    public Grid(Level? level = null) {
        if (level is not null) {
            IsInfinite = false;
            Cells = level.cells;
            EdgeX = level.width;
            EdgeY = level.height;
        }
    }

    public bool IsGridEdge(Coordinate location) {
        if (IsInfinite) return false;

        if (location.X < 0) return true;
        if (location.X >= EdgeX) return true;
        if (location.Y < 0) return true;
        if (location.Y >= EdgeY) return true;

        // false if no edge in any direction
        return false;
    }

    public bool IsWall(Coordinate location) {
        if (IsInfinite) return false;

        // IsWall check also counts grid edges
        if (IsGridEdge(location)) return true;
        if (Cells?[location.X, location.Y] == CellType.Blocked) return true;

        return false;
    }

    // Saves or updates a character's position
    public void UpdatePosition(int characterId, Position position) {
        charPositions[characterId] = position;
    }

    // Get an entity's position by Id
    public Position GetPosition(int characterId) {
        return charPositions[characterId];
    }
}


