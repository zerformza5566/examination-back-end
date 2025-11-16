using test_app_api.Models;

namespace test_app_api.Contacts.Responses
{
    public class QuestionResp : BaseResp
    {
        public string QuestionText { get; set; }
        public List<AnswerResp> Answers { get; set; }
    }
}
