using Scorer.Dtos;
using Scorer.Model;
namespace Scorer.Services.AdminSvc
{
    public interface IAdminService
    {
        Task<LoginResponse> LoginAsync(AdminLoginRequest request);
        Task<RegisterResponse> RegisterAdminAsync(AdminRegisterRequest request);
        Task<Admin?> GetAdminByIdAsync(int id);
        Task<List<Admin>> GetAllAdminsAsync();
        // Task<RegisterResponse> RegisterAdminAsync(AdminRegisterRequest request);

    }
}
