# Sprint 3 user-story tests

| User story | Test class | Test method |
|---|---|---|
| Choose board size and type | `ChooseBoardSizeAndTypeTests` | `ChosenBoardTypeAndSize_CreatesMatchingBoard_AndInvalidSizeIsRejected` |
| Start a new game of the chosen board size and type | `StartNewGameTests` | `NewGame_UsesChosenBoard_AndStartsWithOnlyCenterEmpty` |
| Making a move | `MakeMoveTests` | `ValidMove_JumpsAndRemovesPeg_InvalidMoveIsRefused` |
| Checking the end of game | `EndOfGameTests` | `GameEnds_WhenNoValidMovesRemain_AndIsRated` |

## Run them

- From the command line: `dotnet test tests/PegSolitaire.UserStoryTests`
- In Visual Studio: Test Explorer, project `PegSolitaire.UserStoryTests`.
