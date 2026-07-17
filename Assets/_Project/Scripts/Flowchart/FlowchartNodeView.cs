using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Flowchart
{
    public class FlowchartNodeView : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text contentText;
        [SerializeField] private Image background;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color activeColor = new Color(1f, 0.82f, 0.25f);
        [SerializeField] private Color completedColor = new Color(0.65f, 0.9f, 0.65f);

        public string NodeId { get; private set; }

        public void Bind(FlowchartNodeData data)
        {
            NodeId = data.id;
            titleText.text = data.title;
            contentText.text = data.content;
            ((RectTransform)transform).anchoredPosition = data.position;
            SetNormal();
        }

        public void SetNormal()
        {
            background.color = normalColor;
        }

        public void SetActive()
        {
            background.color = activeColor;
        }

        public void SetCompleted()
        {
            background.color = completedColor;
        }
    }
}
