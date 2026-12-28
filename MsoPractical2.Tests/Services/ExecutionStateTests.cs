using MsoPractical2.Commands;

namespace MsoPractical2.Tests.Services;

public class ExecutionStateTests
{
    [Test]
    public void ExecutionStateInitializedSuccessfully() {
        var program = new Program();
        var executionState = new ExecutionState(program);

        Assert.That(executionState, Is.Not.Null);
        using (Assert.EnterMultipleScope()) {
            Assert.That(executionState.Grid, Is.Not.Null);
            Assert.That(executionState.Characters, Is.Not.Empty);
            Assert.That(executionState.Characters[0], Is.TypeOf<MovableCharacter>());
            Assert.That(executionState.ActionLog, Is.Empty);
        }
    }

    [Test]
    public void ExecutionStateThrowExceptionWithoutProgram() {
        Assert.Throws<ArgumentNullException>(() => new ExecutionState(null!));
    }

    [Test]
    public void ExecutionStateRunsProgram() {
        var commands = new List<Command> {
            new Move(5),
            new Turn(TurnDirection.Right)
        };
        var program = new Program(instructions: commands);
        var executionState = new ExecutionState(program);

        Assert.DoesNotThrow(() => executionState.FullyExecute());
        Assert.That(executionState.ActionLog, Has.Count.EqualTo(2));
        Assert.That(executionState.ActionLog[0], Is.EqualTo("Move 5"));
        Assert.That(executionState.ActionLog[1], Is.EqualTo("Turn right"));
    }

    [Test]
    public void ExecutionStateLoadsLevel() {
        var level = new Level("test", new CellType[3, 2]);
        var executionState = new ExecutionState(new Program());

        executionState.AttachLevel(level);

        using (Assert.EnterMultipleScope()) {
            Assert.That(executionState.Grid.Cells, Is.SameAs(level.cells));
            Assert.That(executionState.Grid.EdgeX, Is.EqualTo(3));
            Assert.That(executionState.Grid.EdgeY, Is.EqualTo(2));
            Assert.That(executionState.Grid.IsGridEdge(new Coordinate(0, 0)), Is.False);
            Assert.That(executionState.Grid.IsGridEdge(new Coordinate(2, 1)), Is.False);
            Assert.That(executionState.Grid.IsGridEdge(new Coordinate(-1, 0)), Is.True);
            Assert.That(executionState.Grid.IsGridEdge(new Coordinate(0, -1)), Is.True);
            Assert.That(executionState.Grid.IsGridEdge(new Coordinate(3, 1)), Is.True);
            Assert.That(executionState.Grid.IsGridEdge(new Coordinate(2, 2)), Is.True);
        }
    }

    [Test]
    public void ExecutionStateRepeatsUntilWallAhead() {
        var cells = new CellType[4, 1];
        cells[3, 0] = CellType.Blocked;
        var repeatUntil = new RepeatUntil(UntilConditions.WallAhead, new List<Command> { new Move(1) });
        var executionState = new ExecutionState(new Program(instructions: new List<Command> { repeatUntil }));
        executionState.AttachLevel(new Level("test", cells));

        executionState.FullyExecute();

        using (Assert.EnterMultipleScope()) {
            Assert.That(executionState.Characters[0].Location, Is.EqualTo(new Coordinate(2, 0)));
            Assert.That(executionState.ActionLog, Has.Count.EqualTo(2));
        }
    }

    [Test]
    public void ExecutionStateRepeatsUntilGridEdge() {
        var repeatUntil = new RepeatUntil(UntilConditions.GridEdge, new List<Command> { new Move(1) });
        var executionState = new ExecutionState(new Program(instructions: new List<Command> { repeatUntil }));
        executionState.AttachLevel(new Level("test", new CellType[3, 1]));

        executionState.FullyExecute();

        Assert.That(executionState.Characters[0].Location, Is.EqualTo(new Coordinate(2, 0)));
    }
}
