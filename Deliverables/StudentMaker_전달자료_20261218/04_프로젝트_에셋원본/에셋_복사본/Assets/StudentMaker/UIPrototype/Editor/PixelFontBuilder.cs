using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            var regular = Create("Galmuri11.ttf", "CampusPixelKorean");
            var bold = Create("Galmuri11-Bold.ttf", "CampusPixelKoreanBold");
            regular.fontWeightTable[7].regularTypeface = bold;
            regular.fontWeightTable[7].italicTypeface = bold;
            var legacy = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/StudentMaker/UIPrototype/Fonts/KoreanUI SDF v3.asset");
            if (legacy) { regular.fallbackFontAssetTable = new List<TMP_FontAsset> { legacy }; bold.fallbackFontAssetTable = new List<TMP_FontAsset> { legacy }; }
            EditorUtility.SetDirty(regular); EditorUtility.SetDirty(bold); AssetDatabase.SaveAssets();
            Debug.Log("Pixel Korean font assets generated: regular and real bold, point-filtered bitmap atlases.");
        }
        static TMP_FontAsset Create(string file, string name)
        {
            string path = Output + "/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing) return existing;
            var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/StudentMaker/UIPrototype/Fonts/Galmuri/" + file);
            var asset = TMP_FontAsset.CreateFontAsset(font, 22, 1, GlyphRenderMode.RASTER_HINTED, 2048, 2048, AtlasPopulationMode.Dynamic, true);
            asset.name = name; asset.isMultiAtlasTexturesEnabled = true;
            var charset = new HashSet<char>();
            for (int i=32; i<127; i++) charset.Add((char)i);
            foreach(var source in Directory.GetFiles("Assets/StudentMaker/UIPrototype/Scripts", "*.cs", SearchOption.AllDirectories))
                foreach(char ch in File.ReadAllText(source)) if(!char.IsControl(ch) && !char.IsWhiteSpace(ch)) charset.Add(ch);
            asset.TryAddCharacters(new string(charset.OrderBy(c=>c).ToArray()), out string missing);
            asset.material.shader = Shader.Find("TextMeshPro/Bitmap");
            asset.material.mainTexture = asset.atlasTexture;
            AssetDatabase.CreateAsset(asset,path);
            foreach(var texture in asset.atlasTextures)
                if(texture) { texture.filterMode=FilterMode.Point; texture.wrapMode=TextureWrapMode.Clamp; if(!AssetDatabase.IsSubAsset(texture)) AssetDatabase.AddObjectToAsset(texture,asset); }
            if(!AssetDatabase.IsSubAsset(asset.material)) AssetDatabase.AddObjectToAsset(asset.material,asset);
            EditorUtility.SetDirty(asset);
            Debug.Log(name + ": cached " + asset.characterTable.Count + " glyphs, fallback characters=" + missing);
            return asset;
        }
    }
}
