using System;
using System.IO;

namespace Week3_Prototype
{
    public static class SettingsStore
    {
        private static string FolderPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudentRecordsApp");

        private static string FilePath => Path.Combine(FolderPath, "lastcourse.txt");

        public static void SaveLastCourse(string course)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                File.WriteAllText(FilePath, course ?? "");
            }
            catch (UnauthorizedAccessException)
            {
                AppLog.Write("ERROR", "No permission to save settings.");
            }
            catch (IOException)
            {
                AppLog.Write("ERROR", "Could not save settings.");
            }
        }

        public static string LoadLastCourse()
        {
            try
            {
                return File.Exists(FilePath) ? File.ReadAllText(FilePath).Trim() : "";
            }
            catch (IOException)
            {
                return "";
            }
            catch (UnauthorizedAccessException)
            {
                return "";
            }
        }
    }
}