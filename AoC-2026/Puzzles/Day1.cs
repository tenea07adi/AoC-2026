using AoC_2026.Abstractions;
using AoC_2026.Constants;
using AoC_2026.Enums;
using AoC_2026.Puzzles.Base;

namespace AoC_2026.Puzzles
{
    public class Day1 : PuzzleTemplate
    {
        private const int TOP_K = 3;

        public Day1(IComunicationService comunicationService, IDataReaderService dataReaderService) 
            : base(comunicationService, dataReaderService, PuzzleIdentifier.Day1)
        {
            
        }

        protected override void RunPartOne(string data)
        {
            var dataLines = data.Split(FileConstants.EndOfLine);

            Dictionary<string, int> occurrences = ExtractOccurrences(dataLines);

            var multiplyedIds = MultiplyTopKByRule(occurrences);

            _comunicationService.WritePuzzlePartOneText(multiplyedIds.ToString(), true);
        }

        protected override void RunPartTwo(string data)
        {
            var dataLines = data.Split(FileConstants.EndOfLine);

            Dictionary<string, int> occurrences = ExtractOccurrences(dataLines);

            var multiplyedIds = MultiplyTopKByRule(occurrences, TopKRule.LeastCommon);

            _comunicationService.WritePuzzlePartOneText(multiplyedIds.ToString(), true);
        }

        private Dictionary<string, int> ExtractOccurrences(string[] dataLines)
        {
            Dictionary<string, int> occurrences = new Dictionary<string, int>();

            for (int i = 0; i < dataLines.Length; i++)
            {
                string currentNumberAstring = dataLines[i] ?? string.Empty;
                if (occurrences.ContainsKey(currentNumberAstring))
                {
                    occurrences[currentNumberAstring]++;
                }
                else
                {
                    occurrences[currentNumberAstring] = 1;
                }
            }

            return occurrences;
        }
    
        private int MultiplyTopKByRule(Dictionary<string, int> occurrences, TopKRule rule = TopKRule.MostCommon)
        {
            var multiplyedIds = 1;

            for (int i = 0; i < TOP_K; i++)
            {
                var defaultValue = rule == TopKRule.MostCommon ? 0 : int.MaxValue;
                var top = new KeyValuePair<string, int>(key: string.Empty, value: defaultValue);

                foreach (var occurrence in occurrences)
                {
                    if (rule == TopKRule.MostCommon && occurrence.Value > top.Value)
                    {
                        top = occurrence;
                    }
                    else if(rule == TopKRule.LeastCommon && occurrence.Value < top.Value)
                    {
                        top = occurrence;
                    }
                }

                occurrences.Remove(top.Key);

                multiplyedIds = multiplyedIds * Int32.Parse(top.Key);
            }

            return multiplyedIds;
        }

        protected enum TopKRule
        {
            MostCommon,
            LeastCommon
        }
    }
}
