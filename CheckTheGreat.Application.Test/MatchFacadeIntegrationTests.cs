using System.Diagnostics;
using CheckTheGreat.AI.Evaluation;
using CheckTheGreat.AI.Search;
using CheckTheGreat.Application.Matches;
using CheckTheGreat.Application.Matches.Dtos;
using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces;
using CheckTheGreat.Domain.Rules;
using CheckTheGreat.Testing;
using Xunit.Abstractions;

namespace CheckTheGreat.Application.Test;

public class MatchFacadeIntegrationTests(ITestOutputHelper output)
{
    private static readonly TimeSpan MaxAllowedDuration = TimeSpan.FromSeconds(1);

    [Fact]
    public async Task PlayCpuMoveAsync_OpeningPosition_Depth3_CompletesUnderOneSecond()
    {
        var facade = CreateRealMatch(InitialPositionFactory.CreateStandard());

        var humanMove = new MoveDto(new SquareDto(4, 1), new SquareDto(4, 3));
        facade.PlayHumanMove(humanMove);

        var sw = Stopwatch.StartNew();
        var cpuTurn = await facade.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 3));
        sw.Stop();

        output.WriteLine($"Opening (depth 3): {sw.ElapsedMilliseconds} ms | Move: {cpuTurn.Move.From} -> {cpuTurn.Move.To}");

        Assert.Equal(3, facade.GetHistory().Count);
        Assert.True(sw.Elapsed < MaxAllowedDuration, $"CPU took {sw.ElapsedMilliseconds} ms (limit: {MaxAllowedDuration.TotalMilliseconds} ms).");
    }

    [Fact]
    public async Task PlayCpuMoveAsync_OpenMidgamePosition_Depth3_CompletesUnderOneSecond()
    {
        var midgame = new GameStateBuilder()
            .WithPiece(6, 0, PieceType.King, Side.White, hasMoved: true)
            .WithPiece(3, 0, PieceType.Rook, Side.White, hasMoved: true)
            .WithPiece(5, 0, PieceType.Rook, Side.White, hasMoved: true)
            .WithPiece(3, 2, PieceType.Queen, Side.White, hasMoved: true)
            .WithPiece(2, 3, PieceType.Bishop, Side.White, hasMoved: true)
            .WithPiece(4, 2, PieceType.Bishop, Side.White, hasMoved: true)
            .WithPiece(2, 2, PieceType.Knight, Side.White, hasMoved: true)
            .WithPiece(5, 2, PieceType.Knight, Side.White, hasMoved: true)
            .WithPiece(0, 1, PieceType.Pawn, Side.White)
            .WithPiece(1, 1, PieceType.Pawn, Side.White)
            .WithPiece(4, 3, PieceType.Pawn, Side.White, hasMoved: true)
            .WithPiece(5, 1, PieceType.Pawn, Side.White)
            .WithPiece(6, 1, PieceType.Pawn, Side.White)
            .WithPiece(7, 1, PieceType.Pawn, Side.White)
            .WithPiece(6, 7, PieceType.King, Side.Black, hasMoved: true)
            .WithPiece(3, 7, PieceType.Rook, Side.Black, hasMoved: true)
            .WithPiece(5, 7, PieceType.Rook, Side.Black, hasMoved: true)
            .WithPiece(3, 5, PieceType.Queen, Side.Black, hasMoved: true)
            .WithPiece(2, 4, PieceType.Bishop, Side.Black, hasMoved: true)
            .WithPiece(4, 5, PieceType.Bishop, Side.Black, hasMoved: true)
            .WithPiece(2, 5, PieceType.Knight, Side.Black, hasMoved: true)
            .WithPiece(5, 5, PieceType.Knight, Side.Black, hasMoved: true)
            .WithPiece(0, 6, PieceType.Pawn, Side.Black)
            .WithPiece(1, 6, PieceType.Pawn, Side.Black)
            .WithPiece(4, 4, PieceType.Pawn, Side.Black, hasMoved: true)
            .WithPiece(5, 6, PieceType.Pawn, Side.Black)
            .WithPiece(6, 6, PieceType.Pawn, Side.Black)
            .WithPiece(7, 6, PieceType.Pawn, Side.Black)
            .WithSideToMove(Side.Black)
            .Build();

        var facade = CreateRealMatch(midgame);

        var sw = Stopwatch.StartNew();
        var cpuTurn = await facade.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 3));
        sw.Stop();

        output.WriteLine($"Open midgame (depth 3): {sw.ElapsedMilliseconds} ms | Move: {cpuTurn.Move.From} -> {cpuTurn.Move.To}");

        Assert.Equal(2, facade.GetHistory().Count);
        Assert.True(sw.Elapsed < MaxAllowedDuration, $"CPU took {sw.ElapsedMilliseconds} ms (limit: {MaxAllowedDuration.TotalMilliseconds} ms).");
    }

    [Fact]
    public async Task PlayCpuMoveAsync_MultipleConsecutiveTurns_EachCompletesUnderOneSecond()
    {
        var rules = new GameRulesFacade();
        var settings = new MatchSettings(ControllerType.Cpu, ControllerType.Cpu);
        var ai = new MinimaxAi(rules, new Evaluator());
        var facade = new MatchFacade(InitialPositionFactory.CreateStandard(), rules, settings, ai, ai);

        const int turns = 6;
        for (var i = 0; i < turns; i++)
        {
            var sw = Stopwatch.StartNew();
            var result = await facade.PlayCpuMoveAsync(new SearchOptions(MaxDepth: 3));
            sw.Stop();

            output.WriteLine($"Turn {i + 1} ({result.Move.From} -> {result.Move.To}): {sw.ElapsedMilliseconds} ms");

            Assert.True(sw.Elapsed < MaxAllowedDuration,
                $"Turn {i + 1} took {sw.ElapsedMilliseconds} ms (limit: {MaxAllowedDuration.TotalMilliseconds} ms).");

            if (result.Status.Outcome.IsOver)
                break;
        }
    }

    private static MatchFacade CreateRealMatch(GameState initialState)
    {
        var rules = new GameRulesFacade();
        var settings = new MatchSettings(ControllerType.Human, ControllerType.Cpu);
        var ai = new MinimaxAi(rules, new Evaluator());
        return new MatchFacade(initialState, rules, settings, ai, ai);
    }
}
