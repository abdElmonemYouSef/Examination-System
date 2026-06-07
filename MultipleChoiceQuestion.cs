namespace Examination_System
{
    class MultipleChoiceQuestion : Question
    {
        public MultipleChoiceQuestion(
            string questionType,
            QuestionLevelEnum questionLevel,
            string questionHeader,
            int questionMarks,
            string correctQuestionAnswer
            )
            : base(questionType, questionLevel, questionHeader, questionMarks , correctQuestionAnswer) { }




        public override bool CheckAnswer( string StudentAnswer)
        {
        
            return StudentAnswer.ToLower() == base.CorrectQuestionAnswer.ToLower();
        }



    }

}
