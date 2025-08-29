using System.Net;
using System.Security;

namespace SchlagkampIT.Extensions;

public static class SecurityExtensions
{
    /// <summary>
    /// Convert a string value to SecureString
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static SecureString ToSecureString(this string value)
    {
        var secPsswd = new NetworkCredential("", value).SecurePassword;
        secPsswd.MakeReadOnly();
        return secPsswd;
    }

    /// <summary>
    /// Convert a SecureString back to string
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string FromSecureString(this SecureString value)
    {
        return new NetworkCredential("", value).Password;
    }
}
