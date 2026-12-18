using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class AdmissionView : ScreenView
    {
        public override string Heading => "입학 준비";
        public override string NavLockReason => "입학 준비 중에는 진행 메뉴가 잠겨 있습니다.";
        public override bool HideStats => true;

        const string DefaultName = "대학생";
        string nameValue = DefaultName, majorValue = Rules.GameMajor, nameError;
        CharacterGender gender = CharacterGender.Male;
        public override CharacterGender? GenderPreview => gender;
        Goal goal = Goal.Balance;
        GameMode mode = GameMode.Standard;
        TMP_InputField nameField;
        TMP_Text errorText;

        public override void BuildBody()
        {
            UIKit.Label(body, "이름 (1~12자)");
            nameField = UIKit.Input(body, "NameField", nameValue, "이름을 입력하세요", 12);
            nameField.onValueChanged.AddListener(v => { nameValue = v; if (nameError != null) { nameError = null; errorText.text = ""; errorText.gameObject.SetActive(false); } });
            errorText = UIKit.Text(body, nameError ?? "", UIKit.SubSize, UIKit.Bad, false, TextAlignmentOptions.TopLeft, "NameError");
            errorText.gameObject.SetActive(!string.IsNullOrEmpty(nameError));
            UIKit.Label(body, "캐릭터 성별");
            var gg = UIKit.Rect("GenderGroup", body); UIKit.HStack(gg, 12, 0, TextAnchor.MiddleLeft, true); UIKit.LE(gg, 96, 96);
            var gt = gg.gameObject.AddComponent<ToggleGroup>(); gt.allowSwitchOff = false;
            foreach (CharacterGender value in Enum.GetValues(typeof(CharacterGender)))
            {
                var selected = value;
                UIKit.ChoiceRow(gg, gt, "gender_" + value, value == CharacterGender.Female ? "여자 대학생" : "남자 대학생", null, gender == value, on => { if (on) { gender = selected; RefreshSide(); } });
            }
            UIKit.Label(body, "전공");
            var major = UIKit.Input(body, "MajorField", majorValue, "전공 (기본 게임공학)", 20);
            major.onValueChanged.AddListener(v => { majorValue = v; RefreshSide(); });
            UIKit.Label(body, "학년");
            Para("신입생 (1학년 1학기, 고정)", UIKit.BodySize, UIKit.TitleC);

            UIKit.Label(body, "목표");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = false;
            foreach (Goal gv in Enum.GetValues(typeof(Goal)))
            {
                var cap = gv;
                UIKit.ChoiceRow(body, g, "goal_" + gv, Rules.GoalName(gv), "학기 결과 안내 기준: " + Rules.GoalRule(gv), goal == gv, on => { if (on) { goal = cap; RefreshSide(); } });
            }
            UIKit.Label(body, "모드");
            var mg = UIKit.Rect("ModeGroup", body); UIKit.VStack(mg, UIKit.RowGap);
            var mtg = mg.gameObject.AddComponent<ToggleGroup>(); mtg.allowSwitchOff = false;
            foreach (GameMode m in Enum.GetValues(typeof(GameMode)))
            {
                var cap = m;
                UIKit.ChoiceRow(mg, mtg, "mode_" + m, Rules.ModeName(m), Rules.ModeLength(m), mode == m, on => { if (on) { mode = cap; RefreshSide(); } });
            }
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("타이틀로", () => Flow.Show(ScreenId.Title, null, false), false);
            FooterButton("입학하기", Submit);
        }

        void Submit()
        {
            var n = string.IsNullOrWhiteSpace(nameValue) ? DefaultName : nameValue.Trim();
            if (n.Length > 12)
            {
                nameError = "이름은 12자 이하로 입력하세요.";
                errorText.text = nameError;
                errorText.gameObject.SetActive(true);
                nameField.Select();
                return;
            }
            void Create()
            {
                Flow.Handle(Store.NewRun(n, majorValue, goal, mode, gender), Create, () =>
                {
                    nameValue = DefaultName; majorValue = Rules.GameMajor; nameError = null;
                    Flow.ClearBack();
                    Flow.Show(ScreenId.Tutorial, null, false);
                });
            }
            if (Store.HasRun)
                Flow.modal.Confirm("진행 교체", $"진행 중인 회차({Store.Run.name}, {Rules.TermLabel(Store.Run.term)})를 새 회차로 교체할까요?\n완료한 회차와 엔딩 도감은 유지됩니다.", "교체", "취소", Create);
            else Create();
        }

        public override void BuildContext()
        {
            CtxHeading("선택한 캐릭터");
            CtxLine(gender == CharacterGender.Female ? "여자 대학생" : "남자 대학생");
            CtxGap();
            CtxHeading("입학 조건");
            CtxLine($"초기 자금 {Rules.Won(Rules.StartMoney)}");
            CtxLine($"체력 {Rules.StartHp} · 스트레스 {Rules.StartStress} · 학점 {Rules.Gpa(Rules.StartGpa10)}");
            CtxGap();
            CtxHeading("선택한 모드");
            CtxLine($"{Rules.ModeName(mode)}: {Rules.ModeLength(mode)}");
            CtxMuted("회차 비교는 같은 모드끼리만 가능합니다.");
            CtxGap();
            CtxHeading("목표");
            CtxLine($"{Rules.GoalName(goal)}: {Rules.GoalRule(goal)}");
        }

        public override bool OnBack() { Flow.Show(ScreenId.Title, null, false); return true; }
    }

    // ───────────── 03 Tutorial ─────────────
}
