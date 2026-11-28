using obrazo.DTO;
using obrazo.Models.Entities;

namespace obrazo.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> GetById(int id);
        Task<User> Create(RegisterRequest newUser);

        Task<bool> ChangePassword(int id, ChangePasswordRequest updated);

        Task<bool> Delete(int id);
    }
}