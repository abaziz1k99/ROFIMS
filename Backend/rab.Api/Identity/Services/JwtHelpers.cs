using Identity.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ViewModels;

namespace Services
{
    public static class JwtHelpers
    {

        public static IEnumerable<Claim> GetClaims(this UserTokens userAccounts, Guid Id)
        {
            var claims = new List<Claim>
            {
                new Claim("Id", userAccounts.UserId ?? Id.ToString()),
                new Claim(ClaimTypes.Name, userAccounts.UserName),
                new Claim(ClaimTypes.Email, userAccounts.EmailId),
                new Claim(ClaimTypes.NameIdentifier, userAccounts.UserId ?? userAccounts.Id.ToString()),
                new Claim(ClaimTypes.Role, userAccounts.RoleName),
                new Claim(ClaimTypes.Expiration, userAccounts.ExpiredTime.ToString())
            };

            if (!string.IsNullOrEmpty(userAccounts.RoleId))
                claims.Add(new Claim("RoleId", userAccounts.RoleId));

            if (!string.IsNullOrEmpty(userAccounts.SecurityStamp))
                claims.Add(new Claim("SecurityStamp", userAccounts.SecurityStamp));

            return claims;
        }
        public static IEnumerable<Claim> GetClaims(this UserTokens userAccounts, out Guid Id)
        {
            Id = Guid.TryParse(userAccounts.UserId, out var parsed) ? parsed : Guid.NewGuid();
            return userAccounts.GetClaims(Id);
        }
        public static UserTokens GenTokenkey(UserTokens model, JwtSettings jwtSettings)
        {
            UserTokens UserToken = new UserTokens();
            try
            {
                
                if (model == null)
                    return UserToken;
                UserToken = model;

                var key = System.Text.Encoding.UTF8.GetBytes(jwtSettings.IssuerSigningKey);
                Guid Id = Guid.Empty;
                DateTime expireTime = model.ExpiredTime;   //(Convert.ToInt32(UserConstant.TokenLive)) ;
                UserToken.Validity = model.Validity;
                var JWToken = new JwtSecurityToken(
                    issuer: jwtSettings.ValidIssuer,
                    audience: jwtSettings.ValidAudience,
                    claims: model.GetClaims(out Id).Append(new Claim("token_use", "access")),
                    // notBefore: DateTime.UtcNow,
                    expires: expireTime,
                    signingCredentials: new SigningCredentials
                    (new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256) // SecurityAlgorithms.HmacSha512
                ) ;

                expireTime = DateTime.UtcNow.AddMinutes(Convert.ToInt32(GlobalVar.RefreshTokenLive));  //(Convert.ToInt32(UserConstant.RefeshTokenLive));
                var JWTokenRefresh = new JwtSecurityToken(
                    issuer: jwtSettings.ValidIssuer,
                    audience: jwtSettings.ValidAudience,
                    claims: model.GetClaims(out Id).Append(new Claim("token_use", "refresh")),
                    //notBefore: DateTime.UtcNow,
                    expires: expireTime,
                    signingCredentials: new SigningCredentials
                    (new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256) // SecurityAlgorithms.HmacSha512
                );
                UserToken.Token = new JwtSecurityTokenHandler().WriteToken(JWToken);
                UserToken.RefreshToken = new JwtSecurityTokenHandler().WriteToken(JWTokenRefresh);
                return UserToken;
            }
            catch (Exception)
            {
                // Token failures must never be returned as credentials or configuration values.
                throw;
            }
        }

    }
}
