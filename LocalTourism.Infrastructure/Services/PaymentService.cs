using AutoMapper;
using LocalTourism.Application.DTOs;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;

namespace LocalTourism.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IOnePayService _onePayService;

        public PaymentService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IOnePayService onePayService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _onePayService = onePayService;
        }

        public async Task<string> CreatePaymentAsync(
            CreatePaymentDTO dto,
            HttpContext context)
        {
            var payment = _mapper.Map<Payment>(dto);

            payment.CommissionAmount = dto.TotalAmount * 0.1m;
            payment.BusinessAmount = dto.TotalAmount * 0.9m;
            payment.TransactionDate = DateTime.Now;
            payment.Status = 2;
            payment.PaymentMethod = 1;
            payment.PaymentType = 1;
            payment.TransactionCode = DateTime.Now.ToString("yyyyMMddHHmmss") + dto.BookingId;
            await _unitOfWork.Payments.CreatePaymentAsync(payment);
            await _unitOfWork.CompleteAsync();

            return _onePayService.CreatePaymentUrl(payment, context);
        }

        public async Task<bool> ProcessVNPayReturn(IQueryCollection query)
        {
            bool valid = _onePayService.ValidateSignature(query);
            if (!valid) return false;

            string responseCode = query["vpc_TxnResponseCode"];
            string txnRef = query["vpc_MerchTxnRef"];

            var payment = await _unitOfWork.Payments
                .GetPaymentByTransactionCodeAsync(txnRef);

            if (payment == null) return false;

            payment.ResponseCode = responseCode;

            if (responseCode == "0") // OnePay dùng "0" thay vì "00"
            {
                payment.Status = 1;

                var booking = await _unitOfWork.Bookings
                    .GetByIdAsync(payment.BookingId);

                if (booking != null)
                    booking.PaymentStatus = 2;

                var adminWallet = await _unitOfWork.Payments.GetAdminWalletAsync();
                var businessWallet = await _unitOfWork.Payments
                    .GetBusinessWalletByBizIdAsync(payment.BusinessId);

                if (adminWallet != null)
                {
                    adminWallet.TotalBalance += payment.TotalAmount;
                    adminWallet.CommissionBalance += payment.CommissionAmount;
                    adminWallet.PendingPayout += payment.BusinessAmount;
                }

                if (businessWallet != null)
                    businessWallet.TotalRevenue += payment.BusinessAmount;
            }
            else
            {
                payment.Status = 0;
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}