using System;
using System.IO;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public static class AppLog
    {
        private static string FolderPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudentRecordsApp");

        public static string LogFile => Path.Combine(FolderPath, "app.log");

        public static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                              " | " + level +
                              " | v" + Application.ProductVersion +
                              " | " + message;
                File.AppendAllText(LogFile, line + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}