using System;

namespace Project.Progress
{
    [Serializable]
    public class LessonProgress
    {
        public string lessonId;
        public bool completed;
        public int bestScore;
        public string lastPlayedAt;
    }
}
