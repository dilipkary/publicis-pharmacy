using System.Diagnostics;
using System.Runtime.InteropServices;

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║       💊 ABC Pharmacy Launcher           ║");
Console.WriteLine("╚══════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine();

var rootDir = FindRootDirectory();
var apiDir = Path.Combine(rootDir, "PharmacyApi");
var clientDir = Path.Combine(rootDir, "pharmacy-client");

if (!Directory.Exists(apiDir))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"ERROR: PharmacyApi directory not found at {apiDir}");
    Console.ResetColor();
    return;
}

if (!Directory.Exists(clientDir))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"ERROR: pharmacy-client directory not found at {clientDir}");
    Console.ResetColor();
    return;
}

Console.WriteLine("Select an option:");
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("  [1] Start API only          (http://localhost:5251)");
Console.WriteLine("  [2] Start React client only  (http://localhost:3000)");
Console.WriteLine("  [3] Start both API + React");
Console.WriteLine("  [4] Build React & copy to API wwwroot, then start API");
Console.WriteLine("  [5] Exit");
Console.ResetColor();
Console.WriteLine();
Console.Write("Enter choice (1-5): ");

var choice = Console.ReadLine()?.Trim();
Console.WriteLine();

switch (choice)
{
    case "1":
        await StartApiAsync(apiDir);
        break;
    case "2":
        await StartReactAsync(clientDir);
        break;
    case "3":
        await StartBothAsync(apiDir, clientDir);
        break;
    case "4":
        await BuildAndServeAsync(apiDir, clientDir);
        break;
    case "5":
        Console.WriteLine("Goodbye!");
        return;
    default:
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid choice. Exiting.");
        Console.ResetColor();
        return;
}

// ─── Launch functions ────────────────────────────────────────────

async Task StartApiAsync(string workingDir)
{
    PrintStatus("Starting .NET API server...", "http://localhost:5251");
    var process = StartProcess("dotnet", "run", workingDir);
    await WaitForExitAsync(process, "API");
}

async Task StartReactAsync(string workingDir)
{
    PrintStatus("Starting React dev server...", "http://localhost:3000");
    var npmCmd = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "npm.cmd" : "npm";
    var process = StartProcess(npmCmd, "start", workingDir);
    await WaitForExitAsync(process, "React");
}

async Task StartBothAsync(string apiPath, string clientPath)
{
    PrintStatus("Starting API + React dev server...", "API: http://localhost:5251 | React: http://localhost:3000");

    var apiProcess = StartProcess("dotnet", "run", apiPath);

    var npmCmd = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "npm.cmd" : "npm";
    var reactProcess = StartProcess(npmCmd, "start", clientPath);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Both servers are starting. Press Ctrl+C to stop.");
    Console.ResetColor();

    Console.CancelKeyPress += (_, e) =>
    {
        e.Cancel = true;
        KillProcess(apiProcess, "API");
        KillProcess(reactProcess, "React");
    };

    await Task.WhenAny(
        WaitForExitAsync(apiProcess, "API"),
        WaitForExitAsync(reactProcess, "React")
    );

    KillProcess(apiProcess, "API");
    KillProcess(reactProcess, "React");
}

async Task BuildAndServeAsync(string apiPath, string clientPath)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("[1/3] Building React production bundle...");
    Console.ResetColor();

    var npmCmd = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "npm.cmd" : "npm";
    var buildProcess = StartProcess(npmCmd, "run build", clientPath);
    await WaitForExitAsync(buildProcess, "React Build");

    if (buildProcess.ExitCode != 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("React build failed. Aborting.");
        Console.ResetColor();
        return;
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("[2/3] Copying build output to PharmacyApi/wwwroot...");
    Console.ResetColor();

    var buildDir = Path.Combine(clientPath, "build");
    var wwwrootDir = Path.Combine(apiPath, "wwwroot");

    if (Directory.Exists(wwwrootDir))
        Directory.Delete(wwwrootDir, true);

    CopyDirectory(buildDir, wwwrootDir);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("  ✓ Files copied to wwwroot");
    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("[3/3] Starting API server (serves both API + SPA)...");
    Console.ResetColor();

    PrintStatus("Application ready!", "http://localhost:5251");
    var apiProcess = StartProcess("dotnet", "run", apiPath);
    await WaitForExitAsync(apiProcess, "API");
}

// ─── Helpers ─────────────────────────────────────────────────────

Process StartProcess(string fileName, string arguments, string workingDir)
{
    var psi = new ProcessStartInfo
    {
        FileName = fileName,
        Arguments = arguments,
        WorkingDirectory = workingDir,
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
    };

    var process = new Process { StartInfo = psi };

    process.OutputDataReceived += (_, e) =>
    {
        if (!string.IsNullOrEmpty(e.Data))
            Console.WriteLine(e.Data);
    };
    process.ErrorDataReceived += (_, e) =>
    {
        if (!string.IsNullOrEmpty(e.Data))
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(e.Data);
            Console.ResetColor();
        }
    };

    process.Start();
    process.BeginOutputReadLine();
    process.BeginErrorReadLine();
    return process;
}

async Task WaitForExitAsync(Process process, string name)
{
    await process.WaitForExitAsync();
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine($"[{name}] process exited with code {process.ExitCode}");
    Console.ResetColor();
}

void KillProcess(Process process, string name)
{
    try
    {
        if (!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"[{name}] process stopped.");
            Console.ResetColor();
        }
    }
    catch { }
}

void PrintStatus(string message, string url)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"  ✓ {message}");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"  → {url}");
    Console.ResetColor();
    Console.WriteLine();
}

void CopyDirectory(string sourceDir, string destDir)
{
    Directory.CreateDirectory(destDir);

    foreach (var file in Directory.GetFiles(sourceDir))
    {
        var destFile = Path.Combine(destDir, Path.GetFileName(file));
        File.Copy(file, destFile, true);
    }

    foreach (var dir in Directory.GetDirectories(sourceDir))
    {
        var destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
        CopyDirectory(dir, destSubDir);
    }
}

string FindRootDirectory()
{
    // Navigate from the launcher's directory up to find the root containing both projects
    var dir = AppContext.BaseDirectory;
    for (int i = 0; i < 6; i++)
    {
        var parent = Directory.GetParent(dir)?.FullName;
        if (parent == null) break;
        dir = parent;

        if (Directory.Exists(Path.Combine(dir, "PharmacyApi")) &&
            Directory.Exists(Path.Combine(dir, "pharmacy-client")))
        {
            return dir;
        }
    }

    // Fallback: assume current working directory
    return Directory.GetCurrentDirectory();
}
