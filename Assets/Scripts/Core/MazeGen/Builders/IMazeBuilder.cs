namespace KRL.Core.MazeGen.Builders
{
    public interface IMazeBuilder
    {
        public MazeChunk[][] BuildMaze(Maze maze);
    }
}