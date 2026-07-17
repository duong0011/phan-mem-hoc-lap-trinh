using System.Text;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lessons
{
    public class LessonDetailPanel : BasePanel
    {
        [SerializeField] private LessonManager lessonManager;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text objectivesText;
        [SerializeField] private TMP_Text theoryText;
        [SerializeField] private Button startSimulationButton;

        private void Awake()
        {
            startSimulationButton.onClick.RemoveAllListeners();
            startSimulationButton.onClick.AddListener(lessonManager.StartSimulation);
        }

        public void Load(LessonData lesson)
        {
            titleText.text = lesson.title;
            theoryText.text = lesson.theoryText;

            var builder = new StringBuilder();
            foreach (string objective in lesson.objectives)
            {
                builder.AppendLine("- " + objective);
            }

            objectivesText.text = builder.ToString();
        }
    }
}
