using Project.Lessons;
using Project.UI;
using UnityEngine;

namespace Project.Quiz
{
    public class QuizPanel : BasePanel
    {
        [SerializeField] private QuizController controller;

        public void LoadLesson(LessonData lesson)
        {
            controller.Load(lesson);
        }
    }
}
