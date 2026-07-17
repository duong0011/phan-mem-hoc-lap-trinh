using Project.Flowchart;
using Project.Quiz;
using Project.Simulation;
using UnityEngine;

namespace Project.Lessons
{
    [CreateAssetMenu(menuName = "Project/Lesson Data")]
    public class LessonData : ScriptableObject
    {
        public string id;
        public string title;
        [TextArea(2, 5)] public string description;
        public string[] objectives;
        [TextArea(5, 15)] public string theoryText;
        public InputFieldData[] inputFields;
        public FlowchartData flowchart;
        public QuizData quiz;
    }
}
