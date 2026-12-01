using AoC_2026.Enums;
using AoC_2026.Puzzles.Base;

namespace AoC_2026.Abstractions
{
    public interface IPuzzleFactory
    {
        public PuzzleTemplate? Create(PuzzleIdentifier identifier);
    }
}
