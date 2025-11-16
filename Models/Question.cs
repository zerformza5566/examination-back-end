using System.ComponentModel.DataAnnotations;

namespace test_app_api.Models
{
    public class Question : BaseEntity
    {
        [Required]
        public string QuestionText { get; set; }
        public ICollection<Answer> Answers { get; set; }

        public bool IsDelete { get; set; }
    }
}
