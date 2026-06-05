using LocalTourism.Application.DTOs;
using LocalTourism.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentAsync(
             CreatePaymentDTO dto,
             HttpContext context);


        Task<bool> ProcessVNPayReturn(IQueryCollection query);

    }
}
