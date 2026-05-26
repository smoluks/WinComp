using System.Diagnostics;

namespace WinComp.helpers
{
    internal static class FileHelper
    {
        public static int GetFilesCount(string folderPath)
        {
            //TODO: optimize
            return GetFiles(folderPath).Count();
        }

        public static IEnumerable<string> GetFiles(string folderPath)
        {
            var pending = new Stack<string>();
            pending.Push(folderPath);

            while (pending.Count > 0)
            {
                string path = pending.Pop();

                string[] files = [];
                string[] dirs = [];

                try
                {
                    files = Directory.GetFiles(path);
                }
                catch { 
                //TODO: log?
                }

                try
                {
                    dirs = Directory.GetDirectories(path);
                }
                catch { }

                foreach (var file in files)
                    yield return file;

                foreach (var dir in dirs)
                    pending.Push(dir);
            }
        }

        public static void RunCommandInOS(string filePath)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }
    }
}
