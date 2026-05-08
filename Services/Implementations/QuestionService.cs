using AutoMapper;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Services.Implementations
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly IQuizRepository _quizRepository;
        private readonly IMapper _mapper;

        public QuestionService(IQuestionRepository questionRepository, IQuizRepository quizRepository, IMapper mapper)
        {
            _questionRepository = questionRepository;
            _quizRepository = quizRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QuestionDto>> GetByQuizIdAsync(int quizId)
        {
            var questions = await _questionRepository.GetByQuizIdAsync(quizId);
            return _mapper.Map<IEnumerable<QuestionDto>>(questions);
        }

        public async Task<QuestionDto> GetByIdAsync(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                throw new KeyNotFoundException("Question not found");
            return _mapper.Map<QuestionDto>(question);
        }

        public async Task<QuestionDto> CreateAsync(CreateQuestionDto dto)
        {
            // ensure referenced quiz exists
            var quiz = await _quizRepository.GetQuizByIdAsync(dto.QuizId);
            if (quiz == null)
                throw new KeyNotFoundException($"Quiz with id {dto.QuizId} not found");

            var question = _mapper.Map<Question>(dto);
            await _questionRepository.AddAsync(question);
            return _mapper.Map<QuestionDto>(question);
        }

        public async Task UpdateAsync(int id, UpdateQuestionDto dto)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                throw new KeyNotFoundException("Question not found");
            
            _mapper.Map(dto, question);
            await _questionRepository.UpdateAsync(question);
        }

        public async Task DeleteAsync(int id)
        {
            await _questionRepository.DeleteAsync(id);
        }
    }
}
