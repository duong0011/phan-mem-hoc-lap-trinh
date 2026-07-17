using Project.Lessons;
using Project.UI;
using UnityEngine;

namespace Project.Simulation
{
    public class SimulationPanel : BasePanel
    {
        [SerializeField] private SimulationController controller;

        public void LoadLesson(LessonData lesson)
        {
            controller.Load(lesson.flowchart, lesson.inputFields);
        }
    }
}
