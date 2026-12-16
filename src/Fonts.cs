using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace ProbablyStolenZhTW
{
    // Swaps the game's Simplified Chinese TMP fonts for Traditional Chinese ones built from the mod's font files.
    internal static class Fonts
    {
        internal sealed class Spec
        {
            public string File;
            public float Spacing;         // TMP normalSpacingOffset, in 1/100 em
            public string MetricsFrom;    // game font asset whose line metrics the text layout expects
            public string LatinFrom;      // game font asset that draws the characters the font file leaves out
            public float Grow = 1;        // texts enlarged up to this much, as far as their boxes allow
            public float MinSize;         // smaller texts enlarged toward this size (pixels at 1080p), as far as their boxes allow
        }

        // Game font asset name -> replacement.
        private static readonly Dictionary<string, Spec> Specs = new Dictionary<string, Spec>
        {
            // Body text. Glyphs need a little air at the game's small sizes, and the smallest sizes (guide books)
            // suit Latin text but are too small for Chinese. The UI (e.g. the notebook's ruled lines) is laid out
            // for Noto Sans; Source Han-style metrics are ~6% taller, so Chinese lines would drift off the rules.
            ["NotoSansSC-VariableFont_wght"] = new Spec
            {
                File = "GenYoGothic2TW-M.otf", Spacing = 3.7f, MetricsFrom = "NotoSans-Medium SDF", MinSize = 16,
            },
            // Titles, buttons and notes: a little larger where their boxes have room.
            ["WDXLLubrifontSC-Regular SDF"] = new Spec
            {
                File = "WDXLLubrifontTC-Regular.ttf", Grow = 1.1f,
            },
            // Notes and signatures are laid out for Ma Shan Zheng's 1 em lines; the pen font's own are ~1.37 em.
            // English words and numbers on notes (e.g. the chemist's card) are sized for the narrow Caveat, so
            // the font file has no ASCII (tools/subset-handwriting.py) and Caveat draws it.
            ["MaShanZheng-Regular SDF"] = new Spec
            {
                File = "JasonHandwriting5p.ttf", MetricsFrom = "MaShanZheng-Regular SDF", LatinFrom = "Caveat-Medium SDF",
            },
        };

        private const string BodyFont = "NotoSansSC-VariableFont_wght";

        private static readonly Dictionary<string, TMP_FontAsset> Built = new Dictionary<string, TMP_FontAsset>();
        private static readonly Dictionary<TMP_FontAsset, Spec> SpecOfBuilt = new Dictionary<TMP_FontAsset, Spec>();

        private static string _folder;

        internal static void Load()
        {
            _folder = ModHelper.GetModFolder(ZhTwMod.ModId);
            foreach (var spec in Specs.Values)
            {
                if (!ModHelper.ModFileExists(ZhTwMod.ModId, "fonts/" + spec.File))
                    throw new FileNotFoundException("找不到字型 fonts/" + spec.File);
            }
            foreach (var asset in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
                Replacement(asset);
            // Western fonts show the language menu entry and mod UI; let them fall back to the body font.
            if (Built.TryGetValue(BodyFont, out var body) && !TMP_Settings.fallbackFontAssets.Contains(body))
                TMP_Settings.fallbackFontAssets.Add(body);
        }

        // The Traditional Chinese asset for a game font asset, or null if the asset is not one we replace.
        internal static TMP_FontAsset Replacement(TMP_FontAsset original)
        {
            if (original == null || _folder == null || !Specs.TryGetValue(original.name, out var spec))
                return null;
            if (Built.TryGetValue(original.name, out var built))
                return built;
            try
            {
                built = Build(spec, original);
            }
            catch (System.Exception e)
            {
                ZhTwMod.Log.Error($"建立字型 {spec.File} 失敗，保留原字型：{e}");
                built = null;
            }
            Built[original.name] = built;
            if (built != null)
            {
                SpecOfBuilt[built] = spec;
                ReplaceInFallbacks(original, built);
            }
            return built;
        }

        // The spec a replacement asset was built from, or null for any other font.
        internal static Spec SpecOf(TMP_FontAsset font)
        {
            return font != null && SpecOfBuilt.TryGetValue(font, out var spec) ? spec : null;
        }

        private static TMP_FontAsset Build(Spec spec, TMP_FontAsset original)
        {
            var font = new Font(Path.Combine(_folder, "fonts", spec.File)) { hideFlags = HideFlags.DontUnloadUnusedAsset };
            int pointSize = (int)original.faceInfo.pointSize;
            var asset = TMP_FontAsset.CreateFontAsset(font, pointSize, original.atlasPadding, original.atlasRenderMode,
                original.atlasWidth, original.atlasHeight, AtlasPopulationMode.Dynamic, true);
            if (asset == null)
                throw new System.InvalidOperationException("TMP 無法讀取字型檔");
            asset.name = Path.GetFileNameWithoutExtension(spec.File) + " (zh-TW)";
            asset.hideFlags = HideFlags.DontUnloadUnusedAsset;
            asset.normalSpacingOffset = spec.Spacing;

            // Keep the game's material settings (outline, softness, ...) with the new atlas.
            var material = new Material(original.material) { hideFlags = HideFlags.DontUnloadUnusedAsset };
            material.SetTexture(ShaderUtilities.ID_MainTex, asset.atlasTexture);
            // The game thickens its thin Noto Sans SC with a face dilate of 0.35; our fonts carry their own weight.
            material.SetFloat(ShaderUtilities.ID_FaceDilate, 0);
            ShaderUtilities.UpdateShaderRatios(material);
            asset.material = material;
            asset.atlasTexture.hideFlags = HideFlags.DontUnloadUnusedAsset;

            if (spec.MetricsFrom != null)
                CopyLineMetrics(asset, spec.MetricsFrom);
            if (spec.LatinFrom != null)
            {
                var latin = Find(spec.LatinFrom);
                if (latin != null)
                    asset.fallbackFontAssetTable = new List<TMP_FontAsset> { latin };
                else
                    ZhTwMod.Log.Warning($"找不到 {spec.LatinFrom}，{asset.name} 的英數字改由內文字型顯示");
            }
            ZhTwMod.Log.Log($"字型 {spec.File} 取代 {original.name}（取樣 {pointSize}、行高 {asset.faceInfo.lineHeight:0.#}）");
            return asset;
        }

        private static TMP_FontAsset Find(string name)
        {
            foreach (var a in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (a.name == name)
                    return a;
            }
            return null;
        }

        private static void CopyLineMetrics(TMP_FontAsset asset, string metricsFrom)
        {
            var reference = Find(metricsFrom);
            if (reference == null)
            {
                ZhTwMod.Log.Warning($"找不到 {metricsFrom}，{asset.name} 沿用原本的行高");
                return;
            }
            var face = asset.faceInfo;
            var from = reference.faceInfo;
            float scale = face.pointSize / from.pointSize;
            face.lineHeight = from.lineHeight * scale;
            face.ascentLine = from.ascentLine * scale;
            face.descentLine = from.descentLine * scale;
            // TMP_FontAsset.faceInfo has no public setter; overwrite the serialized field instead.
            JsonUtility.FromJsonOverwrite("{\"m_FaceInfo\":" + JsonUtility.ToJson(face) + "}", asset);
        }

        private static void ReplaceInFallbacks(TMP_FontAsset from, TMP_FontAsset to)
        {
            foreach (var asset in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                var table = asset.fallbackFontAssetTable;
                int i = table?.IndexOf(from) ?? -1;
                if (i >= 0)
                    table[i] = to;
            }
            int g = TMP_Settings.fallbackFontAssets?.IndexOf(from) ?? -1;
            if (g >= 0)
                TMP_Settings.fallbackFontAssets[g] = to;
        }

        // Texts that were given the game's font before the mod loaded, or that set it in the scene.
        internal static void SwapTexts()
        {
            if (!ZhTwMod.Active)
                return;
            foreach (var text in Resources.FindObjectsOfTypeAll<TMP_Text>())
            {
                var replacement = Replacement(text.font);
                if (replacement != null)
                    text.font = replacement;
                else if (text.isActiveAndEnabled)
                    text.SetAllDirty();
            }
        }
    }
}
