using System;
using System.Collections.Generic;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine.Localization.Settings;

namespace ProbablyStolenZhTW
{
    // Text the game shows from its code because its string tables have no entry for the key yet (the official
    // Simplified Chinese shows the English too).
    internal static class Fallbacks
    {
        private const string DataFile = "data/fallbacks.json";

        // Table collection -> key -> [FNV-1a hash of the English fallback in the game code, zh-TW text].
        private static Dictionary<string, Dictionary<string, string[]>> _tables;

        internal static void Load()
        {
            string json = ModHelper.ReadModFileText(ZhTwMod.ModId, DataFile);
            if (json == null)
                throw new System.IO.FileNotFoundException("找不到 " + DataFile);
            _tables = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string[]>>>(json);
        }

        // The translation for a fallback the game is about to show, or null. A changed English fallback keeps
        // the English rather than showing an outdated line.
        internal static string Translate(string table, string key, string englishFallback)
        {
            if (_tables == null || !ZhTwMod.Active || key == null
                || !_tables.TryGetValue(table, out var rows) || !rows.TryGetValue(key, out var row)
                || Strings.Hash(englishFallback) != row[0])
                return null;
            // A game update that adds the key to its tables takes over; the next mod build moves it to rev/.
            if (LocalizationSettings.StringDatabase.GetTable(table)?.GetEntry(key) != null)
                return null;
            return row[1];
        }
    }

    [HarmonyPatch(typeof(LocHelper), nameof(LocHelper.GetLocalizedOrDefault))]
    internal static class GetLocalizedOrDefaultPatch
    {
        private static bool Prefix(string table, string key, string englishFallback, object[] arguments, ref string __result)
        {
            string text = Fallbacks.Translate(table, key, englishFallback);
            if (text == null)
                return true;
            if (arguments == null || arguments.Length == 0)
            {
                __result = text;
                return false;
            }
            try
            {
                __result = string.Format(text, arguments);
            }
            catch (FormatException)
            {
                __result = text;
            }
            return false;
        }
    }
}
