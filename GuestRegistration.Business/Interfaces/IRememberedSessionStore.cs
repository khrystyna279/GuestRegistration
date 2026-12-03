using GuestRegistration.Business.Models;

namespace GuestRegistration.Business.Interfaces;

public interface IRememberedSessionStore
{
    RememberedSession? Load();
    void Save(RememberedSession session);
    void Clear();
}
