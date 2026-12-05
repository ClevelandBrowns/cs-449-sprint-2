using PegSolitaire.Core;

namespace PegSolitaire.UserStoryTests;

/// <summary>
/// User story: Choose board size and type.
/// The player can choose any board type (English, Hexagon, Diamond) with any valid size
/// (odd, from Board.MinSize to Board.MaxSize); invalid sizes are rejected.
/// </summary>
public class ChooseBoardSizeAndTypeTests
{
    [Fact]
    public void ChosenBoardTypeAndSize_CreatesMatchingBoard_AndInvalidSizeIsRejected()
    {
        foreach (BoardType type in Enum.GetValues<BoardType>())
        {
            foreach (int size in new[] { 5, 7, 9 })
            {
                Board board = BoardFactory.Create(type, size);
                Assert.Equal(type, board.Type);
                Assert.Equal(size, board.Size);
            }
        }

        // Even, too small and too large sizes are not allowed.
        foreach (int badSize in new[] { 4, 6, Board.MinSize - 2, Board.MaxSize + 2 })
        {
            Assert.False(Board.IsValidSize(badSize), $"Size {badSize} should be invalid");
            Assert.Throws<ArgumentOutOfRangeException>(() => BoardFactory.Create(BoardType.English, badSize));
        }
    }
}
