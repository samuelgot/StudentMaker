using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>생성기가 저장한 프리팹 참조.</summary>
    public class UIPrefabLibrary : MonoBehaviour
    {
        public TMP_FontAsset font;
        public GameObject statCell, navButton, choiceRow, dataRow, actionButton, emptyState;
    }
}
