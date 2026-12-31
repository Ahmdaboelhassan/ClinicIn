namespace ClinicIn.Domain.Utilities;

public static class ConnectionStringsKeys
{
    // Which entry of ConnectionStrings in appsettings.json the app uses.
    public const string CurrentConnection = AutoChoose;

    // Production if it is set, otherwise Default.
    public const string AutoChoose = "AutoChoose";
    // Always encrypted. Make the value with: dotnet run --project ClinicIn -- encrypt "<connection string>"
    public const string Production = "Production";
    public const string Default = "Default";
}
