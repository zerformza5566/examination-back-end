using test_app_api.Contacts.Requests;
using test_app_api.Contacts.Responses;

namespace test_app_api.Services.Interfaces
{
    public interface IQuestionService
    {
        Task CreateQuestionAndAnswer(CreateQuestionReq request);

        Task<List<QuestionResp>> GetQuestions();

        Task DeleteQuestionAndAnswer(int id);
    }
}
