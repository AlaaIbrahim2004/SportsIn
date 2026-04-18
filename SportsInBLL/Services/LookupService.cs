using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Services
{
    public class LookupService : ILookupService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LookupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<LookupItemDto>> GetCertificationsAsync()
        {
            try
            {
                return await _unitOfWork.GetRepository<Certification>().GetQueryable()
                    .AsNoTracking()
                    .Select(c => new LookupItemDto
                    {
                        Id = c.Id,
                        Name = c.Name
                    })
                    .ToListAsync();
            }
            catch (Exception)
            {
                return new List<LookupItemDto>(); 
            }
        }
    }
}
