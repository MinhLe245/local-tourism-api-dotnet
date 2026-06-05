using LocalTourism.Application.Interfaces;
using MailKit.Net.Smtp;    // Thư viện gửi mail chính
using MailKit.Security;    // Để dùng SecureSocketOptions
using MimeKit;             // Để tạo nội dung email (MimeMessage)
namespace LocalTourism.Infrastructure.Services
{

    // hàm gửi mail thông báo tiếp nhận hồ sơ đối tác cho doanh nghiệp khi đăng ký trở thành đối tác trên hệ thống
    public class MailService :IMailService
    {
        private readonly string _hostEmail = "lesyminh2004@gmail.com"; 
        private readonly string _appPassword = "zciq cmbw tlta nwqt";

        public async Task SendBusinessApprovedEmailAsync(string toEmail, string businessName)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Local Tourism Management Team", _hostEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "🎊 CHÚC MỪNG: Hồ sơ đối tác " + businessName + " đã được phê duyệt!";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.HtmlBody = $@"
    <div style='background-color: #f0f2f5; padding: 40px 20px; font-family: ""Helvetica Neue"", Helvetica, Arial, sans-serif;'>
        <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 16px; overflow: hidden; box-shadow: 0 10px 25px rgba(0,0,0,0.05);'>
            
            <!-- Header Header -->
            <div style='background-color: #1a472a; padding: 40px 30px; text-align: center; background-image: linear-gradient(135deg, #1a472a 0%, #2f6b3f 100%);'>
                <img src='https://res.cloudinary.com/dbuvs6bsv/image/upload/v1774623393/logoapp_h6endg.png' alt='Logo' style='width: 70px; margin-bottom: 20px; filter: brightness(0) invert(1);'>
                <h1 style='color: #ffffff; margin: 0; font-size: 26px; font-weight: 700; text-transform: uppercase; letter-spacing: 2px;'>Welcome On Board!</h1>
            </div>

            <!-- Nội dung chính -->
            <div style='padding: 40px 35px; color: #333333;'>
                <p style='font-size: 18px; color: #1a472a; font-weight: 600; margin-bottom: 25px;'>Xin chào Quý đối tác, {businessName}!</p>
                
                <p style='font-size: 15px; line-height: 1.6; color: #555555;'>
                    Chúng tôi rất vui mừng thông báo rằng hồ sơ đăng ký của bạn đã vượt qua quy trình kiểm duyệt và chính thức trở thành <b>Đối tác chiến lược</b> của mạng lưới du lịch <b>Local Tourism</b>.
                </p>

                <!-- Box trạng thái -->
                <div style='background-color: #f8fff9; border: 1px solid #c2e7c7; border-radius: 12px; padding: 25px; margin: 30px 0; text-align: center;'>
                    <div style='font-size: 40px; margin-bottom: 10px;'>✅</div>
                    <p style='margin: 0; font-size: 16px; font-weight: bold; color: #1e4620;'>Tài khoản doanh nghiệp đã kích hoạt</p>
                    <p style='margin: 10px 0 0 0; font-size: 14px; color: #666;'>Trạng thái: <span style='color: #28a745; font-weight: bold;'>Đã phê duyệt (Active)</span></p>
                </div>

                <p style='font-size: 15px; line-height: 1.6; color: #555555;'>
                    Từ bây giờ, bạn có thể đăng nhập vào hệ thống quản trị để:
                </p>
                <ul style='font-size: 14px; color: #555555; padding-left: 20px; line-height: 2;'>
                    <li>Thiết lập hồ sơ dịch vụ và hình ảnh điểm đến.</li>
                    <li>Quản lý dịch vụ và nhận yêu cầu đặt chỗ từ du khách.</li>
                    <li>Theo dõi doanh thu và phản hồi từ khách hàng.</li>
                </ul>

                <!-- Nút bấm Action -->
                <div style='text-align: center; margin: 40px 0 20px;'>
                    <a href='#' style='background-color: #ec5b13; color: #ffffff; padding: 16px 40px; text-decoration: none; border-radius: 30px; font-weight: bold; font-size: 16px; display: inline-block; transition: background 0.3s ease;'>TRUY CẬP HỆ THỐNG NGAY</a>
                </div>
            </div>

            <!-- Footer -->
            <div style='background-color: #f9fafb; padding: 30px; text-align: center; border-top: 1px solid #eeeeee;'>
                <p style='margin: 0; font-size: 13px; color: #888888; font-weight: bold;'>Đội ngũ hỗ trợ đối tác Local Tourism</p>
                <p style='margin: 8px 0 0 0; font-size: 12px; color: #aaaaaa;'>Hotline: (+VN) 971 297 501 | Email: support@localtourism.vn</p>
                <div style='margin-top: 20px; border-top: 1px solid #eeeeee; pt: 20px;'>
                    <p style='font-size: 11px; color: #cccccc;'>© 2026 LocalTourism Team. All rights reserved.</p>
                </div>
            </div>
        </div>
    </div>";

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_hostEmail, _appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi gửi Mail duyệt thành công: " + ex.Message);
            }
        }
        // hàm gửi mail nhắc thanh toán cho khách hàng khi còn 3 ngày checkin
        public async Task SendPaymentReminderEmailAsync(string toEmail, string customerName, string bookingCode, decimal totalPrice, DateTime checkInDate, string paymentUrl)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Local Tourism Team", _hostEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = $"🔔 [Nhắc thanh toán] Hoàn tất đặt chỗ {bookingCode} cho chuyến đi sắp tới";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.HtmlBody = $@"
<div style='background-color: #f4f4f4; padding: 20px; font-family: ""Segoe UI"", Tahoma, Geneva, Verdana, sans-serif;'>
    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1); border: 1px solid #e0e0e0;'>
        
        <div style='background-color: #D48806; padding: 30px; text-align: center;'>
            <img src='https://res.cloudinary.com/dbuvs6bsv/image/upload/v1774623393/logoapp_h6endg.png' alt='Logo' style='width: 80px; margin-bottom: 10px;'>
            <h1 style='color: #ffffff; margin: 0; font-size: 22px; letter-spacing: 1px;'>NHẮC THANH TOÁN</h1>
        </div>

        <div style='padding: 30px; color: #444444; line-height: 1.8;'>
            <h2 style='color: #D48806; margin-top: 0;'>Chào {customerName},</h2>
            <p>Chỉ còn <b>3 ngày nữa</b> là đến chuyến hành trình của bạn tại <b>Local Tourism</b> (Ngày {checkInDate:dd/MM/yyyy}).</p>
            
            <div style='background-color: #fffbe6; border: 1px solid #ffe58f; padding: 15px; border-radius: 8px; margin: 20px 0;'>
                <p style='margin: 0; color: #856404;'>Để đảm bảo dịch vụ được giữ chỗ thành công, vui lòng hoàn tất thanh toán cho đơn hàng này:</p>
                <ul style='margin: 10px 0; padding-left: 20px;'>
                    <li>Mã đặt chỗ: <b>{bookingCode}</b></li>
                    <li>Tổng tiền: <b style='color: #d4380d;'>{totalPrice:N0} VNĐ</b></li>
                </ul>
            </div>

            <div style='text-align: center; margin: 30px 0;'>
                <a href='{paymentUrl}' style='background-color: #2F6B3F; color: #ffffff; padding: 15px 35px; text-decoration: none; border-radius: 6px; font-weight: bold; font-size: 16px; box-shadow: 0 4px 6px rgba(0,0,0,0.2);'>KIỂM TRA VÀ THANH TOÁN</a>
            </div>

            <p style='font-size: 13px; color: #666;'><i>*Lưu ý: Nếu quá 24h kể từ khi nhận email này mà chưa nhận được thanh toán, hệ thống sẽ tự động hủy đơn hàng để ưu tiên cho khách hàng khác.</i></p>
        </div>

        <div style='background-color: #f8f8f8; padding: 20px; text-align: center; border-top: 1px solid #eeeeee; font-size: 12px; color: #888888;'>
            <p style='margin: 0;'>© 2026 LocalTourism Team</p>
            <p style='margin: 5px 0 0 0;'>Hotline hỗ trợ: (+VN) 971 297 501</p>
        </div>
    </div>
</div>";

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_hostEmail, _appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Có thể log lỗi vào database ở đây
                Console.WriteLine("Lỗi gửi Mail thanh toán: " + ex.Message);
            }
        }

        public async Task SendOtpEmailAsync(string toEmail, string otp)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Local Tourism Management Team", _hostEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "🔐 Mã xác nhận đặt lại mật khẩu";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = $@"
<div style='background-color: #f0f2f5; padding: 40px 20px; font-family: ""Helvetica Neue"", Helvetica, Arial, sans-serif;'>
    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 16px; overflow: hidden; box-shadow: 0 10px 25px rgba(0,0,0,0.05);'>
        
        <!-- Header -->
        <div style='background-image: linear-gradient(135deg, #1a472a 0%, #2f6b3f 100%); padding: 40px 30px; text-align: center;'>
            <img src='https://res.cloudinary.com/dbuvs6bsv/image/upload/v1774623393/logoapp_h6endg.png' alt='Logo' style='width: 70px; margin-bottom: 20px; filter: brightness(0) invert(1);'>
            <h1 style='color: #ffffff; margin: 0; font-size: 24px; font-weight: 700; letter-spacing: 2px;'>ĐẶT LẠI MẬT KHẨU</h1>
        </div>

        <!-- Nội dung -->
        <div style='padding: 40px 35px; color: #333333;'>
            <p style='font-size: 15px; line-height: 1.6; color: #555555;'>
                Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.<br>
                Vui lòng sử dụng mã OTP dưới đây để xác nhận:
            </p>

            <!-- Mã OTP -->
            <div style='background-color: #f8fff9; border: 1px solid #c2e7c7; border-radius: 12px; padding: 30px; margin: 30px 0; text-align: center;'>
                <p style='margin: 0 0 10px 0; font-size: 14px; color: #666;'>Mã xác nhận của bạn</p>
                <p style='margin: 0; font-size: 42px; font-weight: 700; letter-spacing: 10px; color: #1a472a;'>{otp}</p>
                <p style='margin: 15px 0 0 0; font-size: 13px; color: #e53935;'>⏱ Mã có hiệu lực trong <b>10 phút</b></p>
            </div>

            <p style='font-size: 13px; color: #999999; line-height: 1.6;'>
                Nếu bạn không yêu cầu đặt lại mật khẩu, hãy bỏ qua email này.<br>
                Tài khoản của bạn vẫn an toàn.
            </p>
        </div>

        <!-- Footer -->
        <div style='background-color: #f9fafb; padding: 30px; text-align: center; border-top: 1px solid #eeeeee;'>
            <p style='margin: 0; font-size: 13px; color: #888888; font-weight: bold;'>Đội ngũ hỗ trợ Local Tourism</p>
            <p style='margin: 8px 0 0 0; font-size: 12px; color: #aaaaaa;'>Hotline: (+VN) 971 297 501 | Email: support@localtourism.vn</p>
            <p style='font-size: 11px; color: #cccccc; margin-top: 15px;'>© 2026 LocalTourism Team. All rights reserved.</p>
        </div>
    </div>
</div>";

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_hostEmail, _appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi gửi Mail OTP: " + ex.Message);
            }
        }
    }

}
