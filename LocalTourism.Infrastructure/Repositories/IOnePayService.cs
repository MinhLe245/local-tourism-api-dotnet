using LocalTourism.Domain.Entities;
using Microsoft.AspNetCore.Http;

public interface IOnePayService
{
    string CreatePaymentUrl(Payment payment, HttpContext context);
    bool ValidateSignature(IQueryCollection query);
}