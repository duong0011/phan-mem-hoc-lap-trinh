using Project.Lessons;
using TMPro;
using UnityEngine;

namespace Project.Quiz
{
    public class QuizController : MonoBehaviour
    {
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text feedbackText;

        private LessonData lesson;
        private int questionIndex;
        private int score;

        public int Score => score;
        public int TotalQuestions => lesson != null && lesson.quiz.questions != null ? lesson.quiz.questions.Length : 0;

        public void Load(LessonData lessonData)
        {
            lesson = lessonData;
            questionIndex = 0;
            score = 0;
            ShowCurrentQuestion();
        }

        public void SubmitOption(int optionIndex)
        {
            QuizQuestionData question = lesson.quiz.questions[questionIndex];
            bool correct = question.correctOptionIndex == optionIndex;
            if (correct)
            {
                score++;
            }

            feedbackText.text = correct ? "Dung. " + question.explanation : "Sai. " + question.explanation;
        }

        public void NextQuestion()
        {
            questionIndex++;
            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            if (lesson == null || questionIndex >= lesson.quiz.questions.Length)
            {
                questionText.text = "Da hoan thanh bai kiem tra.";
                return;
            }

            QuizQuestionData question = lesson.quiz.questions[questionIndex];
            questionText.text = question.questionText;
            feedbackText.text = string.Empty;
        }
    }
}
