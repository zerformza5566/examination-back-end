using System.ComponentModel.DataAnnotations;

namespace test_app_api.Contacts.Requests
{
    public class CreateAnswerReq
    {
        [Required]
        public string AnswerText { get; set; }
    }
}
