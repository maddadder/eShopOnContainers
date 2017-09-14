using System.Threading.Tasks;

namespace Microsoft.eShopOnContainers.Services.Identity.API.Services
{
    public interface ILoginService<T>
    {
        Task<bool> ValidateCredentials(T user, string [REDACTED-kv_secret]);
        Task<T> FindByUsername(string user);
        Task SignIn(T user);
    }
}
