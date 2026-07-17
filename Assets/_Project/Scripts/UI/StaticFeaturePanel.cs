using TMPro;
using UnityEngine;

namespace Project.UI
{
    public class StaticFeaturePanel : BasePanel
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private string title;
        [TextArea(5, 15)]
        [SerializeField] private string body;

        private void Awake()
        {
            ApplyText();
        }

        private void OnValidate()
        {
            ApplyText();
        }

        private void ApplyText()
        {
            if (titleText != null)
            {
                titleText.text = title;
            }

            if (bodyText != null)
            {
                bodyText.text = body;
            }
        }
    }
}
