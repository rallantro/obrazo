using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Authentication;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using obrazo.Data;
using obrazo.DTO;
using obrazo.Models.Entities;
using obrazo.Services.Interfaces;

namespace obrazo.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext Context;

        public UserService(AppDbContext context)
        {
            Context = context;
        }

        public async Task<User> GetById(int id)
        {
            var user = await Context.Users.FindAsync(id) ?? throw new KeyNotFoundException("Este usuário não foi encontrado");
            return user;
        }
        public async Task<User> Create(RegisterRequest register)
        {
            string validName = ValidateName(register);
            if (!string.IsNullOrWhiteSpace(validName))
                throw new ArgumentException(validName);
            string validDuplicate = await ValidateDuplicate(register, null);
            if (!string.IsNullOrWhiteSpace(validDuplicate))
                throw new DuplicateNameException(validDuplicate);
            if (string.IsNullOrEmpty(register.Password))
                throw new ArgumentException("Insira uma senha válida.");
            string validPass = ValidatePassword(register.Password);
            if (!string.IsNullOrWhiteSpace(validPass))
                throw new ArgumentException(validPass);
            string hashedPassword = PasswordService.HashPassword(register.Password);
            var user = new User
            {
                Name = register.Name,
                PasswordHash = hashedPassword
            };
            await Context.Users.AddAsync(user);
            await Context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> ChangePassword(int id, ChangePasswordRequest changePasswordRequest)
        {
            var existing = await Context.Users.FindAsync(id) ??
                throw new KeyNotFoundException("Usuário não encontrado.");
            bool valid = PasswordService.VerifyPassword(changePasswordRequest.OldPassword, existing.PasswordHash);
            if (!valid)
                throw new InvalidCredentialException("Senha incorreta.");
            if (string.IsNullOrWhiteSpace(changePasswordRequest.NewPassword))
                throw new ArgumentException("Insira uma senha válida.");
            string validPass = ValidatePassword(changePasswordRequest.NewPassword);
            if (!string.IsNullOrWhiteSpace(validPass))
                throw new ArgumentException(validPass);
            if (changePasswordRequest.NewPassword == changePasswordRequest.OldPassword)
                throw new ArgumentException("A nova senha precisa ser diferente da original!");
            string newHashed = PasswordService.HashPassword(changePasswordRequest.NewPassword);
            existing.PasswordHash = newHashed;
            await Context.SaveChangesAsync();
            return true;
        }

        private string ValidatePassword(string Password)
        {
            if (Password.Length < 6)
                return "A senha precisa ter mais de 6 dígitos!";
            if (!Regex.Matches(Password, @".*\d.*").Any())
            {
                return "A senha precisa ter ao menos um número!";
            }
            return "";
        }

        private async Task<string> ValidateDuplicate(RegisterRequest newUser, int? id)
        {
            if (await Context.Users.AnyAsync(x => x.Name == newUser.Name && x.Id != id))
            {
                return "Este nome de usuário já existe.";
            }
            return "";
        }

        public async Task<bool> Delete(int id)
        {
            var existing = await Context.Users.FindAsync(id);
            if (existing == null) throw new KeyNotFoundException("Usuário não encontrado.");
            Context.Users.Remove(existing);
            await Context.SaveChangesAsync();
            return true;
        }

        private string ValidateName(RegisterRequest newUser)
        {
            if (string.IsNullOrWhiteSpace(newUser.Name))
            {
                return "Insira um nome válido.";
            }
            return "";
        }
    }
}