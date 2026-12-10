using System.Text;

namespace MyMc;

public class MyMcRegistration
{
    public static void Register(MyMcRegistrationOptions options = default)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }
}

public readonly record struct MyMcRegistrationOptions(
    bool EnableEccChecks = false
);
