using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<IEnumerable<QuizDto>>> GetQuizzes(int courseId)
        {
            var quizzes = await _quizService.GetByCourseIdAsync(courseId);
            return Ok(quizzes);
        }

        [HttpPost]
        public async Task<ActionResult<QuizDto>> CreateQuiz(CreateQuizDto quizDto)
        {
            var createdQuiz = await _quizService.CreateAsync(quizDto);
            return CreatedAtAction(nameof(GetQuizzes), new { courseId = createdQuiz.CourseId }, createdQuiz);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuiz(int id)
        {
            await _quizService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{quizId}/submit")]
        public async Task<ActionResult<ResultDto>> SubmitQuiz(int quizId, SubmitQuizDto dto)
        {
            var result = await _quizService.SubmitQuizAsync(quizId, dto);
            return Ok(result);
        }

        [HttpGet("{quizId}/debug-questions")]
        public async Task<ActionResult<IEnumerable<dynamic>>> GetDebugQuestions(int quizId)
        {
            var questions = await _quizService.GetQuestionsByQuizIdAsync(quizId);
            return Ok(questions.Select(q => new { q.Id, q.QuestionText, q.OptionA, q.OptionB, q.OptionC, q.OptionD, q.CorrectAnswer }));
        }
    }
}