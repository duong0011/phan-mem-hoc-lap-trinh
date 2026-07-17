using System;
using Project.Simulation;
using UnityEngine;

namespace Project.Lessons
{
    public class LessonManager : MonoBehaviour
    {
        [SerializeField] private LessonDatabase database;
        [SerializeField] private LessonDetailPanel detailPanel;
        [SerializeField] private SimulationPanel simulationPanel;

        public LessonDatabase Database => database;
        public LessonData CurrentLesson { get; private set; }
        public event Action<LessonData> LessonSelected;

        public void SelectLesson(LessonData lesson)
        {
            CurrentLesson = lesson;
            LessonSelected?.Invoke(lesson);
            detailPanel.Load(lesson);
            detailPanel.Show();
        }

        public void StartSimulation()
        {
            if (CurrentLesson == null)
            {
                return;
            }

            simulationPanel.LoadLesson(CurrentLesson);
            simulationPanel.Show();
        }
    }
}
