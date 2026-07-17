using UnityEngine;

namespace Project.Lessons
{
    [CreateAssetMenu(menuName = "Project/Lesson Database")]
    public class LessonDatabase : ScriptableObject
    {
        public LessonData[] lessons;
    }
}
