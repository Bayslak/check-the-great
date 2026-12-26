using CheckTheGreat.Domain.Matches;
using CheckTheGreat.Domain.Pieces.Movement;

namespace CheckTheGreat.Domain.Pieces;

public sealed record Piece(
    int Id,
    Side Owner,
    PieceType Type,
    IReadOnlyList<IMovePattern> Patterns,
    PieceAbility Abilities = PieceAbility.None)
{
    public bool HasMoved { get; init; }

    public bool Has(PieceAbility ability) => (Abilities & ability) == ability;

    [Obsolete(LegacyApi.Message)]
    public PieceType GetPieceType() => Type;
}
