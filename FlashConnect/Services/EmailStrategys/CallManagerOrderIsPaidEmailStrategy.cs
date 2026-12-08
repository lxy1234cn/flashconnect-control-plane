using FlashConnect.Interfaces;
namespace FlashConnect.Services.EmailStrategys
{
    public class CallManagerOrderIsPaidEmailStrategy : IEmailStrategy
    {
        public string Subject => "ClipFlow 订单支付完成通知";
        string IEmailStrategy.BuildBody(string captchaSTR, string effectiveTime) => "";
        public string BuildBody(string outTradeNo, string accountId, string productName, string price) => $@"
<html>
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>ClipFlow 订单支付完成通知</title>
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
        .order-details {{
            margin: 20px 0;
            padding: 20px;
            background-color: #f0f8ff;
            border-radius: 4px;
        }}
        .order-details p {{
            margin: 8px 0;
            font-size: 16px;
        }}
        .highlight {{
            color: rgb(34, 9, 218);
            font-weight: bold;
        }}
        .divider {{
            height: 1px;
            background-color: #eee;
            margin: 20px 0;
        }}
        .button {{
            display: inline-block;
            padding: 10px 20px;
            margin-top: 15px;
            background-color: #2c3e50;
            color: #fff;
            text-decoration: none;
            border-radius: 4px;
            font-weight: bold;
        }}
    </style>
</head>
<body>
    <div class=""email-container"">
        <div class=""email-header"">
            <h1>ClipFlow</h1>
        </div>
        <div class=""email-body"">
            <h3>尊敬的管理员，您好！</h3>
            <p>用户 <span class=""highlight"">{accountId}</span> 的订单已支付完成：</p>
            
            <div class=""order-details"">
                <p>订单号：<span class=""highlight"">{outTradeNo}</span></p>
                <p>商品名称：<span class=""highlight"">{productName}</span></p>
                <p>金额：<span class=""highlight"">{price}</span></p>
            </div>

            <p>请及时登录后台确认订单并处理后续事宜。</p>

            <a href=""https://your-admin-dashboard-url.com/orders"" class=""button"">查看订单</a>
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
//accountId用户ID，productName商品名称，price价格，outTradeNo订单号