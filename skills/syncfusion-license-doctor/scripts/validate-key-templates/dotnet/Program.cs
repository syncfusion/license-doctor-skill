// Validates the key in .sf-license-check/syncfusion-license.txt (found by walking up from the working folder or the
// program folder, so it also works under a debugger) against the given platforms using
// SyncfusionLicenseProvider.ValidateLicense. A ./syncfusion-license.txt in the working folder is also accepted.
// The key itself is never printed. Optional first arguments "--key-file <path>" override the location.
using Syncfusion.Licensing;

static string FindKeyFile()
{
    var cwdFile = Path.Combine(Directory.GetCurrentDirectory(), "syncfusion-license.txt");
    if (File.Exists(cwdFile)) return cwdFile;
    foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
    {
        for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, ".sf-license-check", "syncfusion-license.txt");
            if (File.Exists(candidate)) return candidate;
        }
    }
    return cwdFile;
}

var keyFile = FindKeyFile();
if (args.Length >= 2 && args[0] == "--key-file")
{
    keyFile = Path.GetFullPath(args[1]);
    args = args[2..];
}
var key = File.Exists(keyFile) ? File.ReadAllText(keyFile).Trim() : null;
Console.WriteLine($"Key file: {keyFile} (found: {File.Exists(keyFile)}, key length: {key?.Length ?? 0})");
if (string.IsNullOrWhiteSpace(key))
{
    Console.WriteLine("syncfusion-license.txt is missing or empty at the path above. Paste the key into that file (do not paste it into chat), save it and run again, or pass --key-file <path>.");
    return 2;
}
if (args.Length == 0)
{
    Console.WriteLine("Pass one or more platforms, e.g.: UIComponent PDFViewer (v34.1.29+), WPF PDF (v31-v33), WPF FileFormats (v30 and earlier).");
    return 2;
}

SyncfusionLicenseProvider.RegisterLicense(key);
Console.WriteLine($"Syncfusion.Licensing {typeof(SyncfusionLicenseProvider).Assembly.GetName().Version}");
var allValid = true;
foreach (var name in args)
{
    if (!Enum.TryParse<Platform>(name, ignoreCase: true, out var platform))
    {
        Console.WriteLine($"{name}: not a platform name in this Syncfusion version. Valid names: {string.Join(", ", Enum.GetNames<Platform>())}");
        allValid = false;
        continue;
    }
#if SYNCFUSION_ARRAY_VALIDATION_API
    var valid = SyncfusionLicenseProvider.ValidateLicense(new[] { platform }, out var message);
#else
    var valid = SyncfusionLicenseProvider.ValidateLicense(platform, out var message);
#endif
    allValid &= valid;
    Console.WriteLine($"{platform}: {(valid ? "VALID" : "NOT VALID")}{(string.IsNullOrWhiteSpace(message) ? "" : " - " + message)}");
}
Console.WriteLine(allValid ? "Result: the key is valid for every platform checked." : "Result: share the lines above (they contain no key) with the assistant or Syncfusion support.");
return allValid ? 0 : 1;
