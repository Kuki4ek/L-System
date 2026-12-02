using System;
using System.Collections.Generic;
using System.Text;

namespace L_System
{
    internal static class RuleParser
    {
        public static Dictionary<char, List<Tuple<string, int>>> Parse(string input)
        {
            Dictionary<char, List<Tuple<string, int>>> output = new Dictionary<char, List<Tuple<string, int>>>();
            string withoutSpaces = input.Replace(" ", "").Replace("\r", "");
            string[] rules = withoutSpaces.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (string rule in rules)
            {
                string[] partsRule = new string[3];
                string[] firstSplit = rule.Split(':', StringSplitOptions.RemoveEmptyEntries);
                string[] secondSplit = firstSplit[0].Split('=', StringSplitOptions.RemoveEmptyEntries);
                if (firstSplit.Length == 2 && secondSplit.Length == 2)
                {
                    partsRule[0] = secondSplit[0];
                    partsRule[1] = secondSplit[1];
                    partsRule[2] = firstSplit[1];
                }
                else
                {
                    continue;
                }
                if (!output.ContainsKey(partsRule[0][0]))
                {
                    List<Tuple<string, int>> list = new List<Tuple<string, int>>();
                    output.Add(partsRule[0][0], list);
                }
                int chance = 0;
                int.TryParse(partsRule[2].ToString(), out chance);
                output[partsRule[0][0]].Add(Tuple.Create(partsRule[1], chance));
            }
            return output;
        }
        public static Dictionary<char, List<RuleOption>> ParseStohastic(string input)
        {
            Dictionary<char, List<RuleOption>> output = new Dictionary<char, List<RuleOption>>();
            string withoutSpaces = input.Replace(" ", "").Replace("\r", "");
            string[] rules = withoutSpaces.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (string rule in rules)
            {
                string[] partsRule = new string[3];
                string[] firstSplit = rule.Split(':', StringSplitOptions.RemoveEmptyEntries);
                string[] secondSplit = firstSplit[0].Split('=', StringSplitOptions.RemoveEmptyEntries);
                if (firstSplit.Length == 2 && secondSplit.Length == 2)
                {
                    partsRule[0] = secondSplit[0];
                    partsRule[1] = secondSplit[1];
                    partsRule[2] = firstSplit[1];
                }
                else
                {
                    continue;
                }
                if (!output.ContainsKey(partsRule[0][0]))
                {
                    List<RuleOption> list = new List<RuleOption>();
                    output.Add(partsRule[0][0], list);
                }
                int chance = 0;
                int.TryParse(partsRule[2].ToString(), out chance);
                output[partsRule[0][0]].Add(new RuleOption { Output = partsRule[1], Probability = chance/100f});
            }
            return output;
        }
    }
}
