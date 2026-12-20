public static BoardState ProcessCascade(BoardState currentState)
{
    List<Match> findedMatches = FindMatches(currentState.Board);

    if (findedMatches.Count == 0)
        return currentState;
    

    BoardState afterRemovalState = RemoveMatches(currentState, matches);
    BoardState afterFillEmptySpacesState = FillEmptySpaces(afterRemoval);

    return ProcessCascade(afterFillEmptySpacesState);
}
