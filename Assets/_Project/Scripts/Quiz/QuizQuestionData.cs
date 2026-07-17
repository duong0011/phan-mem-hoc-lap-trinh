using System;

namespace Project.Quiz
{
    [Serializable]
    public class QuizQuestionData
    {
        public QuizQuestionType type;
        public string questionText;
        public string[] options;
        public int correctOptionIndex;
        public string correctTextAnswer;
        public string explanation;
    }
}
