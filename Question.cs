namespace Examination_System
{
    public enum QuestionLevelEnum
    {
        Hard = 1,
        Medium = 2,
        Easy = 3
    }



    abstract class Question
    {
        protected Question(string questionType, QuestionLevelEnum questionLevel,string questionHeader, int questionMarks , string correctQuestionAnswer)
        {
            _questionType = questionType;
            QuestionLevel = questionLevel;
            QuestionHeader = questionHeader;
            QuestionMarks = questionMarks;
            CorrectQuestionAnswer = correctQuestionAnswer;
        }


        private string _questionType;

        public string QuestionType
        {
            get
            {
                return _questionType switch
                {
                    "1" => "True/False",
                    "2" => "Choose multiple answers",
                    "3" => "choose one answer",
                    _ => "invalid input"
                };


            }
            set { }

        }

        public QuestionLevelEnum QuestionLevel { get; set; }

        public string  CorrectQuestionAnswer { get; set; }

        public string QuestionHeader { get; set; }
        public int QuestionMarks { get; set; }

        public abstract bool CheckAnswer(string StudentAnswer);

        //public abstract string Display(Question q);


    }

}
