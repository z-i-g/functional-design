public static BoardState ProcessCascade(BoardState state)
{
    List<Match> matches = FindMatches(state.Board);

    if (matches.Count == 0)
        return state;

    return state
        .RemoveMatches(matches)
        .FillEmptySpaces()
        .ProcessCascade();
}