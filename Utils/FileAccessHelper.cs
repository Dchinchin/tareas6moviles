using System;
using System.Collections.Generic;
using System.Text;

namespace S5dchinchin.Utils
{
   public class FileAccessHelper
    {
        public static string GetFolderPath(string filename)
        {
            return System.IO.Path.Combine(FileSystem.AppDataDirectory, filename);

        }
    }
}
