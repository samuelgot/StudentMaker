using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>반투명 차단막 + 중앙 대화상자. 공통 모달은 최대 1개. 닫으면 호출 버튼으로 포커스 복귀.</summary>
    public class ModalHost : MonoBehaviour
    {
        public RectTransform dialog;
        public TMP_Text title;
        public RectTransform body;
        public RectTransform buttons;
        public CanvasGroup shellGroup;

        GameObject returnFocus;
        Action onCancel;
        public bool IsOpen => gameObject.activeSelf;

        public void Hide()
        {
            gameObject.SetActive(false);
            if (shellGroup) { shellGroup.interactable = true; shellGroup.blocksRaycasts = true; }
        }

        public void Open(string heading, Action<RectTransform> buildBody, (string label, Func<bool> click, bool primary)[] actions,
            GameObject focusReturn, int defaultIndex, Action cancel = null)
        {
            if (IsOpen) Close(false);
            returnFocus = focusReturn ? focusReturn : (EventSystem.current ? EventSystem.current.currentSelectedGameObject : null);
            onCancel = cancel;
            title.text = heading;
            UIKit.ClearChildren(body);
            UIKit.ClearChildren(buttons);
            buildBody?.Invoke(body);
            Button def = null;
            for (int i = 0; i < actions.Length; i++)
            {
                var a = actions[i];
                var b = UIKit.ActionButton(buttons, a.label, null, a.primary);
                b.onClick.AddListener(() =>
                {
                    bool close;
                    try { close = a.click == null || a.click(); }
                    catch (Exception e) { Debug.LogException(e); close = true; }
                    if (close) Close(true);
                });
                if (i == defaultIndex) def = b;
            }
            UIKit.ApplyFontAndScale(transform);
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (shellGroup) { shellGroup.interactable = false; shellGroup.blocksRaycasts = false; }
            LayoutRebuilder.ForceRebuildLayoutImmediate(dialog);
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(def ? def.gameObject : null);
        }

        /// <summary>확인/취소. 취소가 기본 선택.</summary>
        public void Confirm(string heading, string message, string ok, string cancel, Action onOk, Action onCancelled = null)
        {
            Open(heading, b => UIKit.Text(b, message, UIKit.BodySize, UIKit.BodyC),
                new (string, Func<bool>, bool)[]
                {
                    (cancel, () => { onCancelled?.Invoke(); return true; }, false),
                    (ok, () => { onOk?.Invoke(); return true; }, true),
                }, null, 0, onCancelled);
        }

        /// <summary>accepted=false면 취소 처리(Esc 포함).</summary>
        public void Close(bool accepted)
        {
            if (!IsOpen) return;
            var cancel = onCancel; onCancel = null;
            var focus = returnFocus; returnFocus = null;
            Hide();
            if (!accepted) cancel?.Invoke();
            if (EventSystem.current && focus && focus.activeInHierarchy) EventSystem.current.SetSelectedGameObject(focus);
            else GameFlow.Instance?.SelectFirst();
        }
    }
}
