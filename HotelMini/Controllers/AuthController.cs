using BCrypt.Net;

using HotelMini.DTOs;
using HotelMini.Helpers;
using HotelMini.Models;
using HotelMini.Repositories;

using Microsoft.AspNetCore.Mvc;

namespace HotelMini.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthRepository _repository;

        public AuthController()
        {
            _repository = new AuthRepository();
        }

        // =========================================
        // REGISTER
        // =========================================

        [HttpPost("register")]
        public IActionResult Register(
            RegisterDto dto
        )
        {
            try
            {
                var exists =
                    _repository.GetByEmail(
                        dto.Email
                    );

                if (exists != null)
                {
                    return BadRequest(
                        new ApiResponse<string>
                        {
                            Success = false,

                            Message =
                                "Email already exists"
                        }
                    );
                }

                _repository.Register(dto);

                return Ok(
                    new ApiResponse<string>
                    {
                        Success = true,

                        Message =
                            "Register success"
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(
                    new ApiResponse<string>
                    {
                        Success = false,

                        Message = ex.Message
                    }
                );
            }
        }

        // =========================================
        // LOGIN
        // =========================================

        [HttpPost("login")]
        public IActionResult Login(
            LoginDto dto
        )
        {
            try
            {
                var user =
                    _repository.GetByEmail(
                        dto.Email
                    );

                if (user == null)
                {
                    return Unauthorized(
                        new ApiResponse<string>
                        {
                            Success = false,

                            Message =
                                "Email not found"
                        }
                    );
                }

                bool isCorrectPassword =
                    BCrypt.Net.BCrypt.Verify(
                        dto.Password,
                        user.PasswordHash
                    );

                if (!isCorrectPassword)
                {
                    return Unauthorized(
                        new ApiResponse<string>
                        {
                            Success = false,

                            Message =
                                "Wrong password"
                        }
                    );
                }

                var token =
                    JwtHelper.GenerateToken(
                        user.UserId,
                        user.Email,
                        user.Role
                    );

                return Ok(
                    new ApiResponse<object>
                    {
                        Success = true,

                        Message =
                            "Login success",

                        Data = new
                        {
                            token,

                            user = new
                            {
                                user.UserId,
                                user.FullName,
                                user.Email,
                                user.Role
                            }
                        }
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(
                    new ApiResponse<string>
                    {
                        Success = false,

                        Message =
                            ex.Message
                    }
                );
            }
        }

        // =========================================
        // FORGOT PASSWORD
        // =========================================

        //[HttpPost("forgot-password")]
        //public IActionResult ForgotPassword(
        //    ForgotPasswordDto dto
        //)
        //{
        //    var user =
        //        _repository.GetByEmail(
        //            dto.Email
        //        );

        //    if (user == null)
        //    {
        //        return BadRequest(
        //            new ApiResponse<string>
        //            {
        //                Success = false,

        //                Message =
        //                    "Email not found"
        //            }
        //        );
        //    }

        //    string resetToken =
        //        Guid.NewGuid().ToString();

        //    _repository.SaveResetToken(
        //        user.UserId,
        //        resetToken
        //    );

        //    return Ok(
        //        new ApiResponse<object>
        //        {
        //            Success = true,

        //            Message =
        //                "Reset token generated",

        //            Data = new
        //            {
        //                resetToken
        //            }
        //        }
        //    );
        //}

        // =========================================
        // RESET PASSWORD
        // =========================================

        //[HttpPost("reset-password")]
        //public IActionResult ResetPassword(
        //    ResetPasswordDto dto
        //)
        //{
        //    bool valid =
        //        _repository.ValidateResetToken(
        //            dto.Token
        //        );

        //    if (!valid)
        //    {
        //        return BadRequest(
        //            new ApiResponse<string>
        //            {
        //                Success = false,

        //                Message =
        //                    "Invalid token"
        //            }
        //        );
        //    }

        //    _repository.ResetPassword(
        //        dto.Token,
        //        dto.NewPassword
        //    );

        //    return Ok(
        //        new ApiResponse<string>
        //        {
        //            Success = true,

        //            Message =
        //                "Password reset success"
        //        }
        //    );
        //}

        // =========================================
        // REFRESH TOKEN
        // =========================================

        [HttpPost("refresh-token")]
        public IActionResult RefreshToken(
            RefreshTokenDto dto
        )
        {
            var user =
                _repository.GetByRefreshToken(
                    dto.RefreshToken
                );

            if (user == null)
            {
                return Unauthorized(
                    new ApiResponse<string>
                    {
                        Success = false,

                        Message =
                            "Invalid refresh token"
                    }
                );
            }

            var newAccessToken =
                JwtHelper.GenerateToken(
                    user.UserId,
                    user.Email,
                    user.Role
                );

            var newRefreshToken =
                Guid.NewGuid().ToString();

            _repository.UpdateRefreshToken(
                user.UserId,
                newRefreshToken
            );

            return Ok(
                new ApiResponse<object>
                {
                    Success = true,

                    Data = new
                    {
                        accessToken =
                            newAccessToken,

                        refreshToken =
                            newRefreshToken
                    }
                }
            );
        }
    }
}