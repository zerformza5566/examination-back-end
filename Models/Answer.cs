using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace test_app_api.Models
{
    public class Answer : BaseEntity
    {
        [ForeignKey("Question")]
        public int QuestionId { get; set; }
        [Required]
        public string AnswerText { get; set; }
        public Question Question { get; set; }
    }
}
