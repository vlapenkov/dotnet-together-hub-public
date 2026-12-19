using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics
{
    public interface ITopicsService
    {
        Task<List<Topic>> GetTopicsAsync();
    }
}
