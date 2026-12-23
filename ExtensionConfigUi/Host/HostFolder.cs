using System;
using System.Diagnostics;
using System.IO;

namespace ExtensionConfigUi.Host;

/// <summary>The folder of the program that runs the library. In Streamer.bot it is the folder of Streamer.bot.</summary>
internal static class HostFolder
{
    /// <summary>The folder, or <c>null</c> if it cannot be found. It never throws, the window must open without it.</summary>
    public static string? Find()
    {
        try
        {
            using var process = Process.GetCurrentProcess();
            string? file = process.MainModule?.FileName;
            return file is null ? null : Path.GetDirectoryName(file);
        }
        catch (Exception exception)
            when (exception
                    is InvalidOperationException
                        or System.ComponentModel.Win32Exception
                        or NotSupportedException
            )
        {
            return null;
        }
    }
}
