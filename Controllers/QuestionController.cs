using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using test_app_api.Contacts.Requests;
using test_app_api.Contacts.Responses;
using test_app_api.Services.Interfaces;

namespace test_app_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class QuestionController : ControllerBase
    {
        private IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateQuestionAndAnswer(CreateQuestionReq request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid request data");
                }

                await _questionService.CreateQuestionAndAnswer(request);

                return Ok(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Get")]
        public async Task<IActionResult> GetQuestionAndAnswer()
        {
            try
            {
                List<QuestionResp> response = new List<QuestionResp>();

                response = await _questionService.GetQuestions();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Delete")]
        public async Task<IActionResult> DeleteQuestionAndAnswer(int id)
        {
            try
            {
                await _questionService.DeleteQuestionAndAnswer(id);

                return Ok(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
