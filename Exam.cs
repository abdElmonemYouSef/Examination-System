namespace Examination_System

{

    public class Exam
    {
        public Exam(int noOfQuestions, int examMarks, string examType)
        {
            NoOfQuestions = noOfQuestions;
            ExamMarks = examMarks;
            ExamType = examType;
        }
        public int NoOfQuestions { get; set; }
        public int ExamMarks { get; set; }
        public string ExamType { get; set; }
    }



}



