namespace MsoPractical2.Tests.Models;

public class GridTests
{
    [Test]
    public void GridCreatedSuccessfully() {
        var grid = new Grid();

        Assert.That(grid, Is.Not.Null);
    }

    [Test]
    public void GridUpdatePosition() {
        var grid = new Grid();
        var position = new Position(new Coordinate(5, 5), Direction.East);

        Assert.DoesNotThrow(() => grid.UpdatePosition(42, position));
        Assert.That(grid.GetPosition(42), Is.EqualTo(position));
    }

    [Test]
    public void GridDetectsWallsAndEdges() {
        var cells = new CellType[2, 1];
        cells[1, 0] = CellType.Blocked;
        var grid = new Grid(new Level("test", cells));

        using (Assert.EnterMultipleScope()) {
            Assert.That(grid.IsWall(new Coordinate(1, 0)), Is.True);
            Assert.That(grid.IsWall(new Coordinate(0, 0)), Is.False);
            Assert.That(grid.IsWall(new Coordinate(2, 0)), Is.True);
        }
    }
}
