using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public enum ScreenId
    {
        None = 0,
        Title = 1, Admission = 2, Tutorial = 3, Week = 4, Schedule = 5, Outcome = 6, Quests = 7,
        Scholarship = 8, Career = 9, Contest = 10, Import = 11, Review = 12, Verify = 13, LinkedQuest = 14,
        Semester = 15, Ending = 16, Final = 17, Portfolio = 18, History = 19, Collection = 20, Replay = 21,
        Profile = 22, ResultsIndex = 23, Settings = 24
    }

    public enum NavLock { None, Locked }

    /// <summary>ScreenHost 아래 화면 ID별로 한 번 생성되는 View. 내용은 표시할 때마다 상태에서 다시 그린다.</summary>
    public abstract class ScreenView : MonoBehaviour
    {
        public ScreenId id;
        public TMP_Text titleText;
        public RectTransform body;
        public RectTransform footer;
        public ScrollRect scroll;

        public object Payload { get; set; }
        protected GameFlow Flow => GameFlow.Instance;
        protected RunStore Store => GameFlow.Instance.Store;
        protected RunState Run => GameFlow.Instance.Store.Run;
        protected RectTransform Ctx => GameFlow.Instance.ContextBody;

        public abstract string Heading { get; }
        /// <summary>좌측 진행 메뉴 잠금 사유 (null이면 잠그지 않음).</summary>
        public virtual string NavLockReason => null;
        /// <summary>헤더 HUD 값. null이면 현재 회차 값, hideStats면 ‘—’.</summary>
        public virtual bool HideStats => false;
        public virtual string ActivityPreview => null;
        public virtual CharacterGender? GenderPreview => null;
        public virtual Stats? HeaderOverride => null;
        public virtual string TermOverride => null;

        public abstract void BuildBody();
        public virtual void BuildFooter() { }
        public virtual void BuildContext() { }
        /// <summary>Esc/뒤로. true면 처리됨.</summary>
        public virtual bool OnBack() => false;
        public virtual void OnShown() { }

        /// <summary>오른쪽 정보와 하단 버튼만 다시 그림 (선택 변경 즉시 갱신용).</summary>
        protected void RefreshSide() => Flow.RefreshSide();
        protected void Rebuild() => Flow.Rebuild();

        // ── 하단 버튼 영역 도우미 ──
        protected TMP_Text FooterReason(string text)
        {
            var t = UIKit.Text(footer, text ?? "", 20, UIKit.Bad, false, TextAlignmentOptions.MidlineLeft, "Reason");
            t.maxVisibleLines = 2; t.overflowMode = TextOverflowModes.Ellipsis;
            UIKit.LE(t, -1, -1, 0, -1, 1);
            return t;
        }

        protected Button FooterButton(string label, UnityAction onClick, bool primary = true, bool interactable = true)
            => UIKit.ActionButton(footer, label, () => Flow.Guard(onClick), primary, interactable);

        protected TMP_Text CtxHeading(string s) => UIKit.Text(Ctx, s, UIKit.BodySize, UIKit.TitleC, true);
        protected TMP_Text CtxLine(string s) => UIKit.Text(Ctx, s, UIKit.SubSize, UIKit.BodyC);
        protected TMP_Text CtxMuted(string s) => UIKit.Text(Ctx, s, UIKit.SubSize, UIKit.Muted);
        protected void CtxGap() { var r = UIKit.Rect("Gap", Ctx); UIKit.LE(r, 8, 8); }

        protected TMP_Text Para(string s, float size = UIKit.BodySize, Color? c = null, bool bold = false) => UIKit.Text(body, s, size, c, bold);
        protected TMP_Text Sub(string s) => UIKit.Text(body, s, UIKit.SubSize, UIKit.Muted);
        protected void Gap(float h = 8) { var r = UIKit.Rect("Gap", body); UIKit.LE(r, h, h); }

        protected static string StatsLine(Stats s) =>
            $"학점 {Rules.Gpa(s.gpa10)} · 체력 {s.hp} · 스트레스 {s.stress} · {Rules.Won(s.money)}";

        /// <summary>네 능력치 이전·이후·차이 표.</summary>
        protected void StatTable(Transform parent, Stats before, Stats after, bool showCareer)
        {
            var w = new float[] { -1.2f, -1, -1, -1 };
            UIKit.DataRow(parent, "hdr", new[] { "능력치", "이전", "이후", "변화" }, w, null, false, true);
            Row(parent, "학점", Rules.Gpa(before.gpa10), Rules.Gpa(after.gpa10), Rules.SignedGpa(after.gpa10 - before.gpa10), after.gpa10 - before.gpa10, true, w);
            Row(parent, "체력", before.hp.ToString(), after.hp.ToString(), Rules.Signed(after.hp - before.hp), after.hp - before.hp, true, w);
            Row(parent, "스트레스", before.stress.ToString(), after.stress.ToString(), Rules.Signed(after.stress - before.stress), after.stress - before.stress, false, w);
            Row(parent, "돈", Rules.Won(before.money), Rules.Won(after.money), Rules.SignedWon(after.money - before.money), after.money - before.money, true, w);
            if (showCareer)
                Row(parent, "진로역량", before.career.ToString(), after.career.ToString(), Rules.Signed(after.career - before.career), after.career - before.career, true, w);
        }

        void Row(Transform parent, string name, string a, string b, string d, int delta, bool upIsGood, float[] w)
        {
            var good = delta == 0 ? (Color?)null : (delta > 0) == upIsGood ? UIKit.Good : UIKit.Bad;
            string dd = good.HasValue ? UIKit.ColorTag(d + (good == UIKit.Good ? " 유리" : " 불리"), good.Value) : d;
            var row = UIKit.DataRow(parent, "stat_" + name, new[] { name, a, b, dd }, w, null, false);
            row.interactable = false;
            var cb = row.colors; cb.disabledColor = Color.white; row.colors = cb;
            row.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        protected static Button StaticRow(Transform parent, string key, string[] cells, float[] w)
        {
            var row = UIKit.DataRow(parent, key, cells, w, null, false);
            row.interactable = false;
            var cb = row.colors; cb.disabledColor = Color.white; row.colors = cb;
            row.navigation = new Navigation { mode = Navigation.Mode.None };
            return row;
        }
    }
}
