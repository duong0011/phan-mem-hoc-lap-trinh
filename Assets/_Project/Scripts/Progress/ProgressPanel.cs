using Project.Lessons;
using Project.UI;
using TMPro;
using UnityEngine;

namespace Project.Progress
{
    public class ProgressPanel : BasePanel
    {
        [SerializeField] private LessonDatabase database;
        [SerializeField] private TMP_Text progressText;

        private readonly ProgressService progressService = new ProgressService();

        public override void Show()
        {
            base.Show();
            Render();
        }

        private void Render()
        {
            string text = "Tien do hoc tap\n";
            foreach (LessonData lesson in database.lessons)
            {
                LessonProgress progress = progressService.LoadLessonProgress(lesson.id);
                text += $"{lesson.title}: {(progress.completed ? "Hoan thanh" : "Chua hoan thanh")} - Diem tot nhat {progress.bestScore}\n";
            }

            progressText.text = text;
        }
    }
}
