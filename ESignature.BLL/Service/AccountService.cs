using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.Dto;
using ESignature.BLL.Dto.Enum;
using ESignature.BLL.Service.Interface;
using ESignature.DAL.Entities;
using ESignature.DAL.Repository.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ESignature.BLL.Service
{
    public class AccountService : IAccountService
    {
        private readonly IGenericRepository<FizikiPerson> _fizikiPersonRepository;
        private readonly IGenericRepository<HuquqiPerson> _huquqiPersonRepository;

        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountService(
            IGenericRepository<FizikiPerson> fizikiPersonRepository,
            IGenericRepository<HuquqiPerson> huquqiPersonRepository,
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            SignInManager<AppUser> signInManager)
        {
            _fizikiPersonRepository = fizikiPersonRepository;
            _huquqiPersonRepository = huquqiPersonRepository;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }

        public async Task<bool> LogInAsync(LogInDto logInDto)
        {
            var fizikiPerson = await _fizikiPersonRepository
                .GetByConditionAsync(x => x.FinCode == logInDto.FinOrVoen);

            var huquqiPerson = await _huquqiPersonRepository
                .GetByConditionAsync(x => x.VoenCode == logInDto.FinOrVoen);

            if (fizikiPerson is null && huquqiPerson is null)
                return false;

            int personId = fizikiPerson?.Id ?? huquqiPerson!.Id;

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PersonId == personId);

            if (user is null)
                return false;

            var result = await _signInManager.PasswordSignInAsync(
                user, logInDto.Password, logInDto.RememberMe, lockoutOnFailure: false);

            return result.Succeeded;
        }

        public async Task<bool> LogOutAsync()
        {
            await _signInManager.SignOutAsync();
            return true;
        }

        public async Task<bool> SignInAsync(SignInDto signInDto)
        {
            // 1. Şifrə təsdiqini yoxla
            if (signInDto.Password != signInDto.ConfirmPassword)
                return false;

            // 2. Bu FIN/VÖEN artıq istifadə olunubmu, yoxla
            var existingFiziki = await _fizikiPersonRepository
                .GetByConditionAsync(x => x.FinCode == signInDto.FinOrVoen);

            var existingHuquqi = await _huquqiPersonRepository
                .GetByConditionAsync(x => x.VoenCode == signInDto.FinOrVoen);

            if (existingFiziki is not null || existingHuquqi is not null)
                return false;

            // 3. Email artıq istifadə olunubmu, yoxla
            var existingUser = await _userManager.FindByEmailAsync(signInDto.Email);
            if (existingUser is not null)
                return false;

            // 4. PersonType-a görə uyğun entity yaradılır
            int personId;

            switch (signInDto.PersonType)
            {
                case PersonType.Fiziki:
                    if (string.IsNullOrWhiteSpace(signInDto.Name) ||
                        string.IsNullOrWhiteSpace(signInDto.Surname) ||
                        string.IsNullOrWhiteSpace(signInDto.FatherName))
                        return false;

                    if (string.IsNullOrWhiteSpace(signInDto.FinOrVoen) || signInDto.FinOrVoen.Length != 7)
                        return false;

                    var fizikiPerson = new FizikiPerson
                    {
                        Name = signInDto.Name,
                        Surname = signInDto.Surname,
                        FatherName = signInDto.FatherName,
                        FinCode = signInDto.FinOrVoen,
                    };

                    await _fizikiPersonRepository.AddAsync(fizikiPerson);
                    personId = fizikiPerson.Id;
                    break;

                case PersonType.Huquqi:
                    if (string.IsNullOrWhiteSpace(signInDto.CompanyName) ||
                        string.IsNullOrWhiteSpace(signInDto.PersonInfo))
                        return false;

                    if (string.IsNullOrWhiteSpace(signInDto.FinOrVoen) || signInDto.FinOrVoen.Length != 10)
                        return false;

                    var huquqiPerson = new HuquqiPerson
                    {
                        CompanyName = signInDto.CompanyName,
                        PersonInformation = signInDto.PersonInfo,
                        VoenCode = signInDto.FinOrVoen,
                    };

                    await _huquqiPersonRepository.AddAsync(huquqiPerson);
                    personId = huquqiPerson.Id;
                    break;

                default:
                    return false; // naməlum PersonType
            }

            // 5. AppUser yarat
            var user = new AppUser
            {
                UserName = signInDto.FinOrVoen,
                Email = signInDto.Email,
                PersonId = personId
            };

            var result = await _userManager.CreateAsync(user, signInDto.Password);

            return result.Succeeded;
        }
    }
}