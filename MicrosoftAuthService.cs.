using System.Threading.Tasks;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft;

namespace PandaLauncher;

public class MicrosoftAuthService
{
    private readonly JELoginHandler loginHandler =
        JELoginHandlerBuilder.BuildDefault();

    public async Task<MSession> LoginAsync()
    {
        return await loginHandler.AuthenticateInteractively();
    }
}
