using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using AutoMapper;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Services.Implementations
{
    public class QuizService : IQuizService
    {
        private readonly IQuizRepository _quizRepository;
        private readonly IQuestionRepository _questionRepository;
        private readonly IResultRepository _resultRepository;
        private readonly IMapper _mapper;

        public QuizService(IQuizRepository quizRepository, IQuestionRepository questionRepository, IResultRepository resultRepository, IMapper mapper)
        {
            _quizRepository = quizRepository;
            _questionRepository = questionRepository;
            _resultRepository = resultRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QuizDto>> GetByCourseIdAsync(int courseId)
        {
            var quizzes = await _quizRepository.GetAllQuizzesAsync();
            var courseQuizzes = quizzes.Where(q => q.CourseId == courseId);
            return _mapper.Map<IEnumerable<QuizDto>>(courseQuizzes);
        }

        public async Task<QuizDto> CreateAsync(CreateQuizDto dto)
        {
            var quiz = new Quiz
            {
                CourseId = dto.CourseId,
                Title = dto.Title,
                Description = dto.Title ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            
            var createdQuiz = await _quizRepository.CreateQuizAsync(quiz);
            return _mapper.Map<QuizDto>(createdQuiz);
        }

        public async Task DeleteAsync(int id)
        {
            await _quizRepository.DeleteQuizAsync(id);
        }

        public async Task<IEnumerable<Question>> GetQuestionsByQuizIdAsync(int quizId)
        {
            return await _questionRepository.GetByQuizIdAsync(quizId);
        }

        public async Task<ResultDto> SubmitQuizAsync(int quizId, SubmitQuizDto dto)
        {
            var quiz = await _quizRepository.GetQuizByIdAsync(quizId);
            if (quiz == null)
                throw new KeyNotFoundException($"Quiz with id {quizId} not found");

            var questions = (await _questionRepository.GetByQuizIdAsync(quizId)).ToDictionary(q => q.Id);

            var score = 0;
            foreach (var pair in dto.Answers)
            {
                var questionId = pair.Key;
                var given = pair.Value;
                if (questions.TryGetValue(questionId, out var question))
                {
                    if (!string.IsNullOrEmpty(question.CorrectAnswer) &&
                        string.Equals(question.CorrectAnswer.Trim(), given?.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        score++;
                    }
                }
            }

            var result = new Result
            {
                UserId = dto.UserId,
                QuizId = quizId,
                Score = score,
                DateTaken = DateTime.UtcNow
            };

            var saved = await _resultRepository.AddResultAsync(result);
            return _mapper.Map<ResultDto>(saved);
        }
    }
}