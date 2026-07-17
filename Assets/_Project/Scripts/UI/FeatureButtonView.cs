using System;
using Project.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class FeatureButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image background;
        [SerializeField] private Color normalColor = new Color(0.12f, 0.16f, 0.22f);
        [SerializeField] private Color activeColor = new Color(0.18f, 0.42f, 0.66f);

        private AppFeature feature;
        private Action<AppFeature> clicked;

        public void Initialize(AppFeature featureValue, string displayText, Action<AppFeature> onClicked)
        {
            feature = featureValue;
            clicked = onClicked;
            label.text = displayText;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => clicked?.Invoke(feature));
            SetActiveState(false);
        }

        public void SetActiveState(bool isActive)
        {
            if (background != null)
            {
                background.color = isActive ? activeColor : normalColor;
            }
        }
    }
}
