using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GuestRegistration.Business.Interfaces;
using GuestRegistration.Business.Models;

namespace GuestRegistration.Wpf.Infrastructure;

public sealed class WindowsSessionStore : IRememberedSessionStore
{
    private readonly string _path;
    private readonly byte[] _scope;

    public WindowsSessionStore(string connectionString, string? folder = null)
    {
        _scope = SHA256.HashData(Encoding.UTF8.GetBytes("GuestRegistration.Wpf/session/v1|" + connectionString));
        string directory = folder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GuestRegistration");
        _path = Path.Combine(directory, Convert.ToHexString(_scope) + ".session");
    }

    public RememberedSession? Load()
    {
        if (!File.Exists(_path)) return null;
        try
        {
            byte[] plaintext = ProtectedData.Unprotect(File.ReadAllBytes(_path), _scope, DataProtectionScope.CurrentUser);
            try
            {
                var session = JsonSerializer.Deserialize<RememberedSession>(plaintext);
                if (session is { UserId: > 0, CredentialStamp.Length: 64 }) return session;
            }
            finally { CryptographicOperations.ZeroMemory(plaintext); }
        }
        catch (Exception error) when (error is CryptographicException or JsonException or IOException or UnauthorizedAccessException)
        {
            // A damaged or inaccessible file cannot authenticate a user.
            return null;
        }
        return null;
    }

    public void Save(RememberedSession session)
    {
        byte[] plaintext = JsonSerializer.SerializeToUtf8Bytes(session);
        byte[] encrypted;
        try { encrypted = ProtectedData.Protect(plaintext, _scope, DataProtectionScope.CurrentUser); }
        finally { CryptographicOperations.ZeroMemory(plaintext); }
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        string temporary = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temporary, encrypted);
            File.Move(temporary, _path, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    public void Clear() { if (File.Exists(_path)) File.Delete(_path); }
}
