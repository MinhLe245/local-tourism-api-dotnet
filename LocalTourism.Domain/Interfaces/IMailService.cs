using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Application.Interfaces
{
    public interface IMailService
    {
        Task SendBusinessApprovedEmailAsync(string toEmail, string businessName);
        Task SendPaymentReminderEmailAsync(string toEmail, string customerName, string bookingCode, decimal totalPrice, DateTime checkInDate, string paymentUrl);
        Task SendOtpEmailAsync(string toEmail, string otp);
    }
}
