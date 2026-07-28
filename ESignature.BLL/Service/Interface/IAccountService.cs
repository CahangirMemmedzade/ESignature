using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.Dto;

namespace ESignature.BLL.Service.Interface
{
    public interface IAccountService
    {
        Task<bool> SignInAsync(SignInDto signInDto);
        Task<bool> LogInAsync(LogInDto logInDto);
        Task<bool> LogOutAsync();
    }
}
