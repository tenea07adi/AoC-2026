using AoC_2026.Abstractions;
using AoC_2026.Constants;
using AoC_2026.Enums;
using AoC_2026.Puzzles.Base;

namespace AoC_2026.Puzzles
{
    public class Day12 : PuzzleTemplate
    {
        public Day12(IComunicationService comunicationService, IDataReaderService dataReaderService) 
            : base(comunicationService, dataReaderService, PuzzleIdentifier.Day1)
        {
            
        }

        protected override void RunPartOne(string data)
        {
            _comunicationService.WritePuzzlePartOneText(TextConstants.MissingPuzzleSolution, true);
        }

        protected override void RunPartTwo(string data)
        {
            _comunicationService.WritePuzzlePartOneText(TextConstants.MissingPuzzleSolution, true);
        }
    }
}
