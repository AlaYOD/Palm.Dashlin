using Palm.Dashlin.Debugging;

namespace Palm.Dashlin;

public class DashlinConsts
{
    public const string LocalizationSourceName = "Dashlin";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = false;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "e25fb3f9b7f94a50b1b848f74dd4c592";
}
