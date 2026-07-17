using Project.UI;
using TMPro;
using UnityEngine;

namespace Project.Quiz
{
    public class QuizResultPanel : BasePanel
    {
        [SerializeField] private TMP_Text resultText;

        public void Render(int score, int total)
        {
            resultText.text = $"Diem: {score}/{total}";
        }
    }
}
