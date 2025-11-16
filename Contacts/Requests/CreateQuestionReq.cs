using System.ComponentModel.DataAnnotations;

namespace test_app_api.Contacts.Requests
{
    public class CreateQuestionReq
    {
        [Required]
        public string QuestionText { get; set; }

        public List<CreateAnswerReq> Answers { get; set; }
    }
}
