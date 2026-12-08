using FlashConnect.Interfaces;
namespace FlashConnect.Services
{
    //使用MD5加密，不可逆，加密不属于通用需求，所以不放在IRepositoryBase，应该单独注册一个服务而不是接口，然后在VerifyPasswordAsync中调用
    //在VerifyPasswordAsync中直接对比加密后的密码
    /// <summary>
    /// 密码加密/验证服务（MD5不可逆加密），2026-5-19
    /// </summary>
    public class PasswordService:IPasswordService
    {
        public async Task<string> HashPasswordAsync(string password)//MD5加密
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                var inputBytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes); // .NET 5+ only
            }
        }
        //providedPassword是用户输入的密码,hashedPassword是数据库中存储的加密后的密码
        public async Task<bool> VerifyHashedPasswordAsync(string providedPassword, string hashedPassword)//验证密码
        {
            var providedHashed = await HashPasswordAsync(providedPassword);
            return hashedPassword == providedHashed;
        }
    }
}
