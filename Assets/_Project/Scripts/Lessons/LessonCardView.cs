using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lessons
{
    public class LessonCardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private Button openButton;

        private LessonData lesson;
        private Action<LessonData> clicked;

        public void Bind(LessonData lessonData, Action<LessonData> onClicked)
        {
            lesson = lessonData;
            clicked = onClicked;
            titleText.text = lesson.title;
            descriptionText.text = lesson.description;
            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(() => clicked?.Invoke(lesson));
        }
    }
}
