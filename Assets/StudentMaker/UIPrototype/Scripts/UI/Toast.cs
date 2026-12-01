using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class Toast : MonoBehaviour
    {
        public TMP_Text label;
        public CanvasGroup group;
        Coroutine co;

        public void Show(string msg)
        {
            label.text = msg;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (co != null) StopCoroutine(co);
            co = StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            group.alpha = 1;
            yield return new WaitForSecondsRealtime(2.6f);
            for (float t = 0; t < 0.3f; t += Time.unscaledDeltaTime) { group.alpha = 1 - t / 0.3f; yield return null; }
            gameObject.SetActive(false);
        }
    }
}
