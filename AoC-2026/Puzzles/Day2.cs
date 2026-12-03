using AoC_2026.Abstractions;
using AoC_2026.Constants;
using AoC_2026.Enums;
using AoC_2026.ExtensionMethods;
using AoC_2026.Puzzles.Base;

namespace AoC_2026.Puzzles
{
    public class Day2 : PuzzleTemplate
    {
        protected const string MAP_SEQUENCE_PATTERN = "roygbv";
        protected const string LONG_PATTERN_ORDER = "rvbgyo";

        public Day2(IComunicationService comunicationService, IDataReaderService dataReaderService) 
            : base(comunicationService, dataReaderService, PuzzleIdentifier.Day2)
        {
            
        }

        protected override void RunPartOne(string data)
        {
            var pattern = data;

            var distance = CalculateDistance(pattern);

            _comunicationService.WritePuzzlePartOneText(distance.ToString(), true);
        }

        protected override void RunPartTwo(string data)
        {
            var pattern = data;

            var newPattern = ReArrangePatternForLongRun(pattern);

            var distance = CalculateDistance(newPattern);

            _comunicationService.WritePuzzlePartTwoText(distance.ToString(), true);
        }

        protected int CalculateDistance(string pattern)
        {

            if (pattern == null)
            {
                return 0;
            }

            var map = MAP_SEQUENCE_PATTERN;

            int mapIndex = 1;
            int patternIndex = 0;
            int distance = 0;

            while (patternIndex < pattern.Count())
            {
                if (mapIndex >= map.Count())
                {
                    map += MAP_SEQUENCE_PATTERN;
                }

                if (map[mapIndex] == pattern[patternIndex])
                {
                    patternIndex++;
                }

                distance++;
                mapIndex++;
            }

            return distance;
        }
    
        protected string ReArrangePatternForLongRun(string pattern)
        {
            var newPattern = "";


            for (int i = 0; i < LONG_PATTERN_ORDER.Count(); i++)
            {
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (LONG_PATTERN_ORDER[i] == pattern[j])
                    {
                        newPattern += LONG_PATTERN_ORDER[i];
                    }
                }
            }

            return newPattern;
        }
    }
}
