using WebApplication1.Models.Login;
namespace WebApplication1.Interface
{
    public interface IUserRepository
    {
        bool Login(LoginRequest request);
    }
}
