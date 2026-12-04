using System;
using System.Runtime.InteropServices;

namespace XenoOS.Core;

public static class SystemInfo
{
    public static string OperatingSystem =>
        RuntimeInformation.OSDescription;

    public static string Architecture =>
        RuntimeInformation.ProcessArchitecture.ToString();

    public static string MachineName =>
        Environment.MachineName;

    public static string UserName =>
        Environment.UserName;

    public static int ProcessorCount =>
        Environment.ProcessorCount;

    public static string Framework =>
        RuntimeInformation.FrameworkDescription;

    public static string AppVersion =>
        "0.1.0";

    public static string GetSummary()
    {
        return
            $"XenoOS Version: {AppVersion}\n" +
            $"Host OS: {OperatingSystem}\n" +
            $"Architecture: {Architecture}\n" +
            $"Machine: {MachineName}\n" +
            $"User: {UserName}\n" +
            $"CPU Threads: {ProcessorCount}\n" +
            $"Runtime: {Framework}";
    }
}
