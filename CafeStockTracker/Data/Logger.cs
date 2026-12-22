using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;

namespace CafeStockTracker.Data
{
    /// <summary>
    /// Habit 7 (Week 13): record failures for later. Every catch block that shows
    /// an error to the user also writes the full exception here (logs\app.log).
    /// </summary>
    public static class Logger
    {
        private static readonly string LogPath =
            ConfigurationManager.AppSettings["LogFile"] ?? @"logs\app.log";

        public static void Info(string message) => Write("INFO ", message);

        public static void Error(string message, Exception ex) => Write("ERROR", message + Environment.NewLine + ex);

        private static void Write(string level, string message)
        {
            try
            {
                string folder = Path.GetDirectoryName(Path.GetFullPath(LogPath));
                Directory.CreateDirectory(folder);
                File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
            }
            catch (IOException ex)
            {
                // logging must never crash the app; at least show it in the debugger
                Debug.WriteLine("Could not write log: " + ex.Message);
            }
        }
    }
}
