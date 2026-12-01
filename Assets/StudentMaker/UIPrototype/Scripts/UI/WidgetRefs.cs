using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>위젯 내부 참조 (프리팹과 코드 생성 위젯이 같은 구조를 공유).</summary>
    public class WidgetRefs : MonoBehaviour
    {
        public TMP_Text label;
        public TMP_Text sub;
        public TMP_Text mark;
        public Image border;
        public Image fill;
        public RectTransform cells;
    }

    /// <summary>글자 크기 100/115% 적용을 위한 기준 크기.</summary>
}
