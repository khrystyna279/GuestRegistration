using GuestRegistration.Business.Interfaces;
using GuestRegistration.Business.Models;

namespace GuestRegistration.Mvc.Authentication;

// Request-local adapter: encrypted ASP.NET authentication cookies own persistence.
public sealed class WebSessionStore : IRememberedSessionStore
{
    private RememberedSession? _ticket;
    public RememberedSession? Load() => _ticket;
    public void Save(RememberedSession session) => _ticket = session;
    public void Clear() => _ticket = null;
}
