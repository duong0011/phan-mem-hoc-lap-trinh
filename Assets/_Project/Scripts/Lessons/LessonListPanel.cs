using Project.UI;
using UnityEngine;

namespace Project.Lessons
{
    public class LessonListPanel : BasePanel
    {
        [SerializeField] private LessonManager lessonManager;
        [SerializeField] private LessonCardView cardPrefab;
        [SerializeField] private Transform cardRoot;

        private void Start()
        {
            BuildList();
        }

        private void BuildList()
        {
            foreach (Transform child in cardRoot)
            {
                Destroy(child.gameObject);
            }

            foreach (LessonData lesson in lessonManager.Database.lessons)
            {
                LessonCardView card = Instantiate(cardPrefab, cardRoot);
                card.Bind(lesson, lessonManager.SelectLesson);
            }
        }
    }
}
