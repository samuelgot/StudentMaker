using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public static class FontService
    {
        static readonly string[] Families = { "Malgun Gothic", "맑은 고딕", "NanumGothic", "Noto Sans KR", "Noto Sans CJK KR", "Gulim", "AppleSDGothicNeo" };
        static TMP_FontAsset cached;
        public const string GlyphTest = "대학생 키우기 학점 체력 스트레스 돈 0123456789 ,.%원 → ← ↑ ↓ ● ○ ▼ — · ± + -";

        public static TMP_FontAsset Resolve(TMP_FontAsset preferred)
        {
            var pixel = Resources.Load<TMP_FontAsset>("PixelFonts/CampusPixelKorean");
            if (pixel) return pixel;
            if (preferred) return preferred;
            if (cached) return cached;
            foreach (var f in Families)
            {
                try
                {
                    var fa = TMP_FontAsset.CreateFontAsset(f, "Regular");
                    if (fa) { fa.name = f + " (OS Dynamic)"; cached = fa; return fa; }
                }
                catch (Exception e) { Debug.LogWarning("[FontService] " + f + ": " + e.Message); }
            }
            Debug.LogWarning("[FontService] 한글 시스템 폰트를 찾지 못했습니다. 기본 TMP 폰트를 사용합니다.");
            return TMP_Settings.defaultFontAsset;
        }

        /// <summary>테스트 문자열 중 폰트에 없는 글리프 목록.</summary>
        public static string MissingGlyphs(TMP_FontAsset fa)
        {
            if (!fa) return "(폰트 없음)";
            fa.HasCharacters(GlyphTest, out var missing, true, true);
            if (missing == null || missing.Length == 0) return "";
            var sb = new System.Text.StringBuilder();
            foreach (var c in missing) sb.Append((char)c);
            return sb.ToString();
        }
    }
}
