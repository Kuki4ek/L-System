using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace L_System
{
    internal static class PathGenerator
    {
        
        public static string Generate(string axiom, int gen, Dictionary<char, List<Tuple<string, int>>> rules)
        {
            string path = axiom;
            for (int i = 0; i < gen; i++)
            {
                string tempPath = "";
                for (int j = 0; j < path.Length; j++)
                {
                    if (rules.TryGetValue(path[j], out List<Tuple<string, int>>? value))
                    {
                        int sumChance = 0;
                        for(int k = 0; k < value.Count; k++)
                        {
                            sumChance += value[k].Item2;
                        }
                        Random rnd = new Random();
                        int randomInt = rnd.Next(sumChance);
                        for (int k = 0; k < value.Count; k++)
                        {
                            if(randomInt < value[k].Item2)
                            {
                                tempPath += value[k].Item1;
                                break;
                            }
                            else
                            {
                                randomInt -= value[k].Item2;
                            }
                        }
                    }
                    else
                    {
                        tempPath += path[j];
                    }
                }
                path = tempPath;
            }
            return path;
        }
        public static string GenerateStochastic(string axiom, Dictionary<char, List<RuleOption>> rules, int iterations)
        {
            string current = axiom;
            Random random = new Random();

            for (int i = 0; i < iterations; i++)
            {
                StringBuilder next = new StringBuilder();
                foreach (char c in current)
                {
                    if (rules.ContainsKey(c))
                    {
                        double roll = random.NextDouble();
                        double cumulative = 0.0;
                        bool ruleApplied = false;

                        foreach (var option in rules[c])
                        {
                            cumulative += option.Probability;
                            if (roll < cumulative)
                            {
                                next.Append(option.Output);
                                ruleApplied = true;
                                break;
                            }
                        }
                        if (!ruleApplied) next.Append(c);
                    }
                    else
                    {
                        next.Append(c);
                    }
                }
                current = next.ToString();
            }
            return current;
        }
        public static async Task<string> GenerateFastAsync(string axiom, int gen, Dictionary<char, List<Tuple<string, int>>> rules, int useThreads = 1)
        {
            string path = axiom;
            Task<string>[] tasks;
            Random rnd = new Random();
            string existinKeys = new string(rules.Keys.ToArray());
            for (int i = 0; i < gen; i++)
            {
                int needThreads = Math.Min(useThreads, path.Length);
                int charCount = (int)Math.Ceiling((double)path.Length / needThreads);
                tasks = new Task<string>[needThreads];
                string tempPath = "";
                string[] results;
                if (path.Length < 50)
                {
                    results = new string[1];
                    results[0] = ThreadGenerate(path, existinKeys, rules);
                }
                else
                {
                    for (int k = 0; k < needThreads; k++)
                    {
                        int kk = k;
                        int start = charCount * kk;
                        int end = Math.Min(path.Length, charCount * (kk + 1));
                        int len = Math.Max(0, end - start); // безопасная длина
                        tasks[k] = Task.Run(() => ThreadGenerate(path.Substring(start, len), existinKeys, rules));
                    }

                    results = await Task.WhenAll(tasks);
                }
                foreach(string str in results)
                {
                    tempPath += str;
                }
                path = tempPath;
            }
            return path;
        }
        private static string ThreadGenerate(string path, string existinKeys, Dictionary<char, List<Tuple<string, int>>> rules)
        {
            Random rnd = new Random();
            string tempPath = string.Empty;
            for (int j = 0; j < path.Length; j++)
            {
                if (existinKeys.Contains(path[j]))
                {
                    List<Tuple<string, int>>? value = rules[path[j]];
                    int sumChance = 0;
                    for (int k = 0; k < value.Count; k++)
                    {
                        sumChance += value[k].Item2;
                    }
                    int randomInt = rnd.Next(sumChance);
                    for (int k = 0; k < value.Count; k++)
                    {
                        if (randomInt < value[k].Item2)
                        {
                            tempPath += value[k].Item1;
                            break;
                        }
                        else
                        {
                            randomInt -= value[k].Item2;
                        }
                    }
                }
                else
                {
                    tempPath += path[j];
                }
            }
            return tempPath;
        }
    }
}
