using FlashConnect.Interfaces;

namespace FlashConnect.Services.EmailStrategys
{
    public class AccountLoginEmailStrategy: IEmailStrategy
    {
        public string Subject => "ClipFlow登录验证码";
        public string BuildBody(string captchaSTR, string effectiveTime) => $@"
<html>
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>ClipFlow 验证码邮件</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            line-height: 1.6;
            color: #333;
            margin: 0;
            padding: 20px;
            background-color: #f5f5f5;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
            border-radius: 4px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
            overflow: hidden;
        }}
        .email-header {{
            background-color: #2c3e50;
            color: white;
            padding: 20px;
            text-align: center;
        }}
        .email-body {{
            padding: 30px;
        }}
        .email-footer {{
            padding: 20px;
            text-align: center;
            font-size: 12px;
            color: #777;
            border-top: 1px solid #eee;
            background-color: #f9f9f9;
        }}
        .captcha-container {{
            margin: 20px 0;
            text-align: center;
        }}
        .note {{
            font-size: 14px;
            color: #777;
            margin-top: 20px;
        }}
        .divider {{
            height: 1px;
            background-color: #eee;
            margin: 20px 0;
        }}
    </style>
</head>
<body>
    <div class=""email-container"">
        <div class=""email-header"">
            <h1>ClipFlow</h1>
        </div>
        <div class=""email-body"">
            <h3>尊敬的用户，您好！</h3>
            <p>您正在进行 ClipFlow 登录操作，请使用以下验证码完成登录：</p>
            
            <div class=""captcha-container"">
                <span style='color:rgb(34, 9, 218);font-size:24px;'>{captchaSTR}</span>
            </div>
            
            <div class=""note"">
                <p>此验证码 {effectiveTime} 分钟内有效，请勿将验证码透露给他人。</p>
            </div>
        </div>
        
        <div class=""divider""></div>
        
        <div class=""email-footer"">
            <p>此为系统邮件，请勿回复</p>
            <p>© 2025 ClipFlow 团队 版权所有</p>
        </div>
    </div>
</body>
</html>";
    
    }
}
