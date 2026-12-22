using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace StudentMaker.Editor
{
    public static class PixelFontBuilder
    {
        const string Output = "Assets/StudentMaker/UIPrototype/Resources/PixelFonts";
        [MenuItem("StudentMaker/Mobile/Rebuild Pixel Korean Fonts")]
        public static void Build()
        {
            Directory.CreateDirectory(Output);
            var regular = Create("Galmuri11.ttf", "CampusMobile");
            var bold = Create("Galmuri11-Bold.ttf", "CampusMobileBold");
            regular.fontWeightTable[7].regularTypeface = bold;
            regular.fontWeightTable[7].italicTypeface = bold;
            var legacy = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/StudentMaker/UIPrototype/Fonts/KoreanUI SDF v3.asset");
            if (legacy) { regular.fallbackFontAssetTable = new List<TMP_FontAsset> { legacy }; bold.fallbackFontAssetTable = new List<TMP_FontAsset> { legacy }; }
            EditorUtility.SetDirty(regular); EditorUtility.SetDirty(bold); AssetDatabase.SaveAssets();
            Debug.Log("Pixel Korean font assets generated: regular and real bold, 48 px distance fields.");
        }
        static void TuneMaterial(TMP_FontAsset asset, string name)
        {
            // Keep the one-dot strokes readable when a 720-unit canvas shrinks to phone height.
            asset.material.SetFloat("_FaceDilate", name.EndsWith("Bold") ? 0f : .20f);
            asset.material.SetFloat("_Sharpness", .18f);
            EditorUtility.SetDirty(asset.material);
        }

        static TMP_FontAsset Create(string file, string name)
        {
            string path = Output + "/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing)
            {
                TuneMaterial(existing, name);
                return existing;
            }
            var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/StudentMaker/UIPrototype/Fonts/Galmuri/" + file);
            var asset = TMP_FontAsset.CreateFontAsset(font, 48, 5, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
            asset.name = name; asset.isMultiAtlasTexturesEnabled = true;
            // Dynamic atlases are populated as text appears. Keep the on-disk assets empty.
            TuneMaterial(asset, name);
            asset.material.mainTexture = asset.atlasTexture;
            AssetDatabase.CreateAsset(asset,path);
            foreach(var texture in asset.atlasTextures)
                if(texture) { texture.filterMode=FilterMode.Bilinear; texture.wrapMode=TextureWrapMode.Clamp; if(!AssetDatabase.IsSubAsset(texture)) AssetDatabase.AddObjectToAsset(texture,asset); }
            if(!AssetDatabase.IsSubAsset(asset.material)) AssetDatabase.AddObjectToAsset(asset.material,asset);
            EditorUtility.SetDirty(asset);
            Debug.Log(name + ": cached " + asset.characterTable.Count + " glyphs");
            return asset;
        }
    }
}
