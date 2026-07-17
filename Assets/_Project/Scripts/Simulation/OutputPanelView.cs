using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class OutputPanelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text outputText;

        public void Render(string output)
        {
            outputText.text = output;
        }

        public void Clear()
        {
            outputText.text = string.Empty;
        }
    }
}
