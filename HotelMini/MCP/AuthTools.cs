using BCrypt.Net;

using HotelMini.DTOs;
using HotelMini.Helpers;
using HotelMini.Repositories;

using ModelContextProtocol.Server;

namespace HotelMini.MCP;

[McpServerToolType]
public class AuthTools
{
    private readonly AuthRepository _repo =
        new AuthRepository();

    // =====================================
    // REGISTER
    // =====================================

    [McpServerTool]
    public object Register(
        string fullName,
        string email,
        string password,
        string phone = ""
    )
    {
        try
        {
            var exists =
                _repo.GetByEmail(email);

            if (exists != null)
            {
                return new
                {
                    success = false,
                    message =
                        "Email already exists"
                };
            }

            var dto =
                new RegisterDto
                {
                    FullName = fullName,
                    Email = email,
                    Password = password,
                    Phone = phone
                };

            _repo.Register(dto);

            return new
            {
                success = true,
                message =
                    "Register success"
            };
        }
        catch (Exception ex)
        {
            return new
            {
                success = false,
                message = ex.Message
            };
        }
    }

    // =====================================
    // LOGIN
    // =====================================

    [McpServerTool]
    public object Login(
        string email,
        string password
    )
    {
        try
        {
            var user =
                _repo.GetByEmail(email);

            if (user == null)
            {
                return new
                {
                    success = false,
                    message =
                        "Email not found"
                };
            }

            bool valid =
                BCrypt.Net.BCrypt.Verify(
                    password,
                    user.PasswordHash
                );

            if (!valid)
            {
                return new
                {
                    success = false,
                    message =
                        "Wrong password"
                };
            }

            string token =
                JwtHelper.GenerateToken(
                    user.UserId,
                    user.Email,
                    user.Role
                );

            return new
            {
                success = true,

                token,

                user = new
                {
                    user.UserId,
                    user.FullName,
                    user.Email,
                    user.Role
                }
            };
        }
        catch (Exception ex)
        {
            return new
            {
                success = false,
                message = ex.Message
            };
        }
    }
}

