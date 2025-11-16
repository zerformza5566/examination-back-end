using Microsoft.EntityFrameworkCore;
using test_app_api.Contacts.Requests;
using test_app_api.Contacts.Responses;
using test_app_api.Models;
using test_app_api.Services.Interfaces;

namespace test_app_api.Services.Implements
{
    public class QuestionService : IQuestionService
    {
        private AppDbContext _appDbContext;
        public QuestionService(AppDbContext appDbContext) 
        { 
            _appDbContext = appDbContext;    
        }

        public async Task CreateQuestionAndAnswer(CreateQuestionReq request)
        {
            using (var transaction = _appDbContext.Database.BeginTransaction())
            {
                try
                {
                    ValidateQuestion(request.QuestionText);

                    var question = new Question
                    {
                        QuestionText = request.QuestionText,
                        Answers = request.Answers?.Select(a => new Answer
                        {
                            AnswerText = a.AnswerText,
                        }).ToList() ?? new List<Answer>()
                    };

                    _appDbContext.Questions.Add(question);
                    await _appDbContext.SaveChangesAsync();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Error when create", ex);
                }
            }
        }

        public async Task<List<QuestionResp>> GetQuestions()
        {
            try
            {
                List<QuestionResp> response = new List<QuestionResp>();

                IQueryable<Question> query = _appDbContext.Questions
                                                            .AsNoTracking()
                                                            .Include(i => i.Answers)
                                                            .Where(w => !w.IsDelete)
                                                            .OrderBy(o => o.CreatedAt);

                response = await query.Select(q => new QuestionResp
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    CreatedAt = q.CreatedAt,
                    Answers = q.Answers.Select(a => new AnswerResp
                    {
                        Id = a.Id,
                        AnswerText = a.AnswerText,
                        CreatedAt = a.CreatedAt
                    }).ToList()
                }).ToListAsync();

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("Error when get", ex);
            }
        }

        public async Task DeleteQuestionAndAnswer(int id)
        {
            using (var transaction = _appDbContext.Database.BeginTransaction())
            {
                try
                {
                    IQueryable<Question> query = _appDbContext.Questions.Where(w => w.Id == id);
                    
                    Question question = query.SingleOrDefault();

                    if (question != null)
                    {
                        question.IsDelete = true;

                        _appDbContext.Update(question);
                        await _appDbContext.SaveChangesAsync();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    throw new Exception("Error when delete", ex);
                }
            }
        }

        public void ValidateQuestion(string question)
        {
            bool isExist = _appDbContext.Questions.AsNoTracking().Any(a => a.QuestionText.Equals(question));

            if (isExist)
            {
                throw new Exception("ไม่สามารถเพิ่มข้อสอบได้ เนื่องจากมีคำถามนี้ในระบบแล้ว");
            }
        }
    }
}
