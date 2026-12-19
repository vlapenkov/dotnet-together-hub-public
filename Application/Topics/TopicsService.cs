using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics
{
    public class TopicsService : ITopicsService
    {
        private readonly IApplicationDbContext _dbContext;

        public TopicsService(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Topic>> GetTopicsAsync()
        {
            return await _dbContext.Topics.AsNoTracking().ToListAsync();
        }
    }
}
