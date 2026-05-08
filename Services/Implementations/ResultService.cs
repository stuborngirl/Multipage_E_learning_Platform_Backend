using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Services.Implementations
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _resultRepository;
        private readonly IMapper _mapper;

        public ResultService(IResultRepository resultRepository, IMapper mapper)
        {
            _resultRepository = resultRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ResultDto>> GetByUserIdAsync(int userId)
        {
            var results = await _resultRepository.GetAllResultsAsync();
            var userResults = results.Where(r => r.UserId == userId);
            return _mapper.Map<IEnumerable<ResultDto>>(userResults);
        }
    }
}