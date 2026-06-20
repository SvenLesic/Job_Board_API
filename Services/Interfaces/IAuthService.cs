using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;

namespace Job_Board_API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginBindingModel model);
        Task<UserViewModel> RegisterAsync(RegisterUserBinding model);
    }
}