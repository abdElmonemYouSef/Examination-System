using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(
            string questionType,
            QuestionLevelEnum questionLevel,
            string questionHeader,
            int questionMarks,
            string correctQuestionAnswer
            ) : base(questionType, questionLevel, questionHeader, questionMarks , correctQuestionAnswer) { }
        public override bool CheckAnswer(string StudentAnswer)
        {
            return StudentAnswer.ToLower() == base.CorrectQuestionAnswer.ToLower();
        }


    }
}
