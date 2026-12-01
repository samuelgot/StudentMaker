using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public static class RunView
    {
        public static Stats FinalStats(CompletedRun c) => new Stats(c.finalGpa10, c.hp, c.stress, c.money, c.career);
        public static string Label(CompletedRun c) => $"{c.name} · {Rules.ModeName(c.mode)} · 엔딩 {c.endingId:00} {Rules.Ending(c.endingId).name}";
        public static string EntryTitle(HistoryEntry h) => h.kind == EntryKind.QuestReward
            ? $"퀘스트 완료: {h.questTitle}" + (string.IsNullOrEmpty(h.form) ? "" : $" ({h.form} 참가)")
            : h.label;
        public static string When(HistoryEntry h) => $"{Rules.TermLabel(h.term)} {h.week}주";
    }

    // ───────────── 15 Semester ─────────────
}
