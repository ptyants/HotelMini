using Microsoft.IdentityModel.Tokens;

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HotelMini.Helpers
{
    public class JwtHelper
    {
        private static string _jwtSecret;

        public static void SetSecret(string secret)
        {
            _jwtSecret = secret;
        }

        public static string GenerateToken(
            int userId,
            string email,
            string role
        )
        {
            if (string.IsNullOrWhiteSpace(_jwtSecret))
            {
                throw new Exception(
                    "JWT Secret is missing."
                );
            }

            // Ensure minimum 256-bit key
            var keyBytes =
                Encoding.UTF8.GetBytes(_jwtSecret);

            if (keyBytes.Length < 32)
            {
                using (var sha = SHA256.Create())
                {
                    keyBytes =
                        sha.ComputeHash(
                            Encoding.UTF8.GetBytes(_jwtSecret)
                        );
                }
            }

            var tokenHandler =
                new JwtSecurityTokenHandler();

            var descriptor =
                new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(
                        new[]
                        {
                            new Claim(
                                "UserId",
                                userId.ToString()
                            ),

                            new Claim(
                                ClaimTypes.Email,
                                email
                            ),

                            new Claim(
                                ClaimTypes.Role,
                                role
                            )
                        }
                    ),

                    Expires =
                        DateTime.UtcNow.AddDays(7),

                    SigningCredentials =
                        new SigningCredentials(
                            new SymmetricSecurityKey(
                                keyBytes
                            ),
                            SecurityAlgorithms
                                .HmacSha256Signature
                        )
                };

            var token =
                tokenHandler.CreateToken(descriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}