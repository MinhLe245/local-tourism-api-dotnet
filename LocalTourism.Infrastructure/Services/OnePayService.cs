using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace LocalTourism.Application.Services
{
    public class OnePayService : IOnePayService
    {
        private readonly IConfiguration _config;

        public OnePayService(IConfiguration config)
        {
            _config = config;
        }

        private byte[] HexToBytes(string hex)
        {
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }

        public string CreatePaymentUrl(Payment payment, HttpContext context)
        {
            var merchantId = _config["OnePay:MerchantId"]?.Trim();
            var accessCode = _config["OnePay:AccessCode"]?.Trim();
            var hashSecret = _config["OnePay:HashSecret"]?.Trim();
            var baseUrl = _config["OnePay:BaseUrl"]?.Trim();
            var returnUrl = _config["OnePay:ReturnUrl"]?.Trim();

            var ipAddr = context.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrEmpty(ipAddr) || ipAddr == "::1")
                ipAddr = "127.0.0.1";

            // ✅ Tất cả params - sort theo alphabet
            var allParams = new Dictionary<string, string>
            {
                { "AgainLink",          "http://localhost:5173" },
                { "Title",              "Thanh toan dat dich vu" },
                { "vpc_AccessCode",     accessCode! },
                { "vpc_Amount",         ((long)Math.Round(payment.TotalAmount * 100)).ToString() },
                { "vpc_CallbackURL",    returnUrl! },
                { "vpc_Command",        "pay" },
                { "vpc_Currency",       "VND" },
                { "vpc_Locale",         "vn" },
                { "vpc_Merchant",       merchantId! },
                { "vpc_MerchTxnRef", payment.TransactionCode! },
                { "vpc_OrderInfo",      payment.BookingId.ToString() },
                { "vpc_ReturnURL",      returnUrl! },
                { "vpc_TicketNo",       ipAddr },
                { "vpc_Version",        "2" },
            };

            // ✅ Sort theo alphabet như sample code
            var sortedParams = allParams.OrderBy(x => x.Key, StringComparer.Ordinal)
                                        .ToDictionary(x => x.Key, x => x.Value);

            // ✅ Chỉ hash các param vpc_* và user_* (không hash AgainLink, Title)
            string hashData = string.Join("&",
                sortedParams
                    .Where(x => x.Key.StartsWith("vpc_") || x.Key.StartsWith("user_"))
                    .Where(x => x.Key != "vpc_SecureHash" && x.Key != "vpc_SecureHashType")
                    .Where(x => x.Value.Length > 0)
                    .Select(x => $"{x.Key}={x.Value}"));

            // ✅ Dùng HexToBytes như sample code + UPPERCASE
            using var hmac = new HMACSHA256(HexToBytes(hashSecret!));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(hashData));
            string secureHash = BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();

            // ✅ Build query URL có encode
            string query = string.Join("&",
                sortedParams.Select(x => $"{x.Key}={Uri.EscapeDataString(x.Value)}"));

            var finalUrl = $"{baseUrl}?{query}&vpc_SecureHash={secureHash}";

            Console.WriteLine("==================");
            Console.WriteLine("HASH DATA: " + hashData);
            Console.WriteLine("SECURE HASH: " + secureHash);
            Console.WriteLine("FINAL URL: " + finalUrl);
            Console.WriteLine("==================");

            return finalUrl;
        }

        public bool ValidateSignature(IQueryCollection query)
        {

            var hashSecret = _config["OnePay:HashSecret"]?.Trim();
            var vnpSecureHash = query["vpc_SecureHash"].ToString();

            var sortedData = query
                .Where(x => x.Key.StartsWith("vpc_") || x.Key.StartsWith("user_"))
                .Where(x => x.Key != "vpc_SecureHash" && x.Key != "vpc_SecureHashType")
                .Where(x => x.Value.ToString().Length > 0)
                .OrderBy(x => x.Key, StringComparer.Ordinal);

            var hashData = string.Join("&",
                sortedData.Select(x => $"{x.Key}={x.Value}"));

            using var hmac = new HMACSHA256(HexToBytes(hashSecret!));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(hashData));
            var calculatedHash = BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();

            return calculatedHash == vnpSecureHash.ToUpper();
        }
    }
}