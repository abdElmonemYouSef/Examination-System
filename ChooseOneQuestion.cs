namespace Examination_System
{
    class ChooseOneQuestion : Question
    {

        public ChooseOneQuestion(
            string questionType,
            QuestionLevelEnum questionLevel,
            string questionHeader,
            int questionMarks,
            string correctQuestionAnswer
            ) : base(questionType, questionLevel, questionHeader, questionMarks , correctQuestionAnswer) { }




        public string SudentAnswer { get; set; }


        public override bool CheckAnswer(string StudentAnswer)
        {
            return base.CorrectQuestionAnswer.ToLower() == StudentAnswer.ToLower();

        }


    }

}
