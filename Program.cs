namespace Examination_System
{

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Question> Questions = new List<Question>();

            while (true)
            {

                Console.WriteLine("Examination System");
                Console.WriteLine("pLease Select form Options Below");
                Console.WriteLine("1. Doctor Mode\r\n2. Student Mode\r\n3. Exit");
                int userInput = Convert.ToInt32(Console.ReadLine());

                switch (userInput)
                {
                    case 1:
                        Console.WriteLine("Please Enter a Number of Question : ");
                        int QuestionsConut = Convert.ToInt32(Console.ReadLine());

                        for (int i = 0; i < QuestionsConut; i++)
                        {
                            Console.Write($"Q{i + 1} ");
                            Question q = DoctorMode.AddQuestion(Questions);
                            Questions.Add(q);
                        }

                        DoctorMode.DisplayQuestions(Questions);


                        break;


                    case 2:

                        StudentMode.AnswerExam(Questions);
                        break;

                    case 3:

                        Console.WriteLine("Exiting ..... ");
                        return;

                    default:
                        Console.WriteLine("Invalid input");
                        break;
                }
            }



        }




        static class DoctorMode
        {
            static public Question AddQuestion(List<Question> QuestionList)
            {



                Console.WriteLine("Please Select the Question Type (1- True/False , 2- multiple of choice , 3- single Choice ) :");
                string QuestionType = Console.ReadLine();

                while (QuestionType != "1" && QuestionType != "2" && QuestionType != "3")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please Select a VALID the Question Type (1- True/False , 2- multiple of choice , 3- single Choice ) :");
                    Console.ResetColor();
                    QuestionType = Console.ReadLine();
                }







                Console.WriteLine("Please Select A Question level (1-Easy, 2-Medium, 3-Hard).");
                string qLevel = Console.ReadLine();

                QuestionLevelEnum x;
                bool IsQuestionLevelEnum = Enum.TryParse(qLevel, out x) && Enum.IsDefined(typeof(QuestionLevelEnum), x);

                while (!IsQuestionLevelEnum)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please Select A VALID Question level (1-Easy, 2-Medium, 3-Hard).");
                    Console.ResetColor();
                    qLevel = Console.ReadLine();
                    IsQuestionLevelEnum = Enum.TryParse(qLevel, out x) && Enum.IsDefined(typeof(QuestionLevelEnum), x);
                }









                Console.WriteLine("please Enter a Question Header.");
                string QuestionHeader = Console.ReadLine();








                Console.WriteLine("Enter marks.");
                int QuestionMarks = Convert.ToInt32(Console.ReadLine());
                while (!(QuestionMarks < 10 && QuestionMarks > 0) && QuestionMarks != null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Question Marks shouldn't be less than 0 or greater than 10");
                    Console.ResetColor();
                    QuestionMarks = Convert.ToInt32(Console.ReadLine());

                }


                Console.WriteLine("Please Specify the Right Answer :");
                string CorrectAnswer = Console.ReadLine();





                return QuestionType switch
                {

                    "1" => new TrueFalseQuestion(QuestionType, x, QuestionHeader, QuestionMarks, CorrectAnswer),
                    "2" => new MultipleChoiceQuestion(QuestionType, x, QuestionHeader, QuestionMarks, CorrectAnswer),
                    "3" => new ChooseOneQuestion(QuestionType, x, QuestionHeader, QuestionMarks, CorrectAnswer)

                };






            }

            static public void DisplayQuestions(List<Question> QuestionList)
            {
                for (int j = 0; j < QuestionList.Count; j++)

                {
                    Console.WriteLine($"Question Number {j + 1}");
                    Console.Write($"Question Header :{QuestionList[j].QuestionHeader}  ");
                    Console.Write($"Marks :  {QuestionList[j].QuestionMarks}  ");
                    Console.Write($"Question Type : {QuestionList[j].QuestionType}  ");
                    Console.Write($"Question Level : {QuestionList[j].QuestionLevel}  \n");
                }
            }

        }


        static class StudentMode
        {
            public static void AnswerExam(List<Question> QuestionList)
            {
                int StudentMarks = 0;
                for (int i = 0; i < QuestionList.Count; i++)
                {
                    Console.WriteLine($"Q.{i + 1} : {QuestionList[i].QuestionLevel} _ ({QuestionList[i].QuestionMarks})");
                    Console.WriteLine($"Q.{i + 1} : {QuestionList[i].QuestionHeader} ");
                    string StudentAnswer = Console.ReadLine();
                    if (QuestionList[i].CorrectQuestionAnswer == StudentAnswer)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Correct");
                        Console.ResetColor();
                        StudentMarks += QuestionList[i].QuestionMarks;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("False");
                        Console.ResetColor();
                    }
                }
                Console.WriteLine($"Total Marks is : {StudentMarks} Mark");
            }

            static public void CheckAnswers()
            {

            }
        }



    }



}


