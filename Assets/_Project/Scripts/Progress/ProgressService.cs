using System;
using UnityEngine;

namespace Project.Progress
{
    public class ProgressService
    {
        private const string Prefix = "lesson_progress_";

        public void SaveLessonResult(string lessonId, int score, bool completed)
        {
            LessonProgress current = LoadLessonProgress(lessonId);
            current.lessonId = lessonId;
            current.completed = current.completed || completed;
            current.bestScore = Math.Max(current.bestScore, score);
            current.lastPlayedAt = DateTime.UtcNow.ToString("O");
            PlayerPrefs.SetString(Prefix + lessonId, JsonUtility.ToJson(current));
            PlayerPrefs.Save();
        }

        public LessonProgress LoadLessonProgress(string lessonId)
        {
            string key = Prefix + lessonId;
            if (!PlayerPrefs.HasKey(key))
            {
                return new LessonProgress { lessonId = lessonId, completed = false, bestScore = 0, lastPlayedAt = string.Empty };
            }

            return JsonUtility.FromJson<LessonProgress>(PlayerPrefs.GetString(key));
        }
    }
}
