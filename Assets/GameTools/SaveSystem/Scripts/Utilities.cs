using System;
using System.Collections.Generic;
using System.IO;

namespace GameTools.SaveSystem 
{
    internal static class Utilities
    {
        private static readonly char[] pathSeps = { '/', '\\' };
        private static readonly char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
        private static readonly HashSet<string> reservedDeviceNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL", "CONIN$", "CONOUT$",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "COM¹", "COM²", "COM³",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9", "LPT¹", "LPT²", "LPT³",
        };

        public static string ValidAndNormalizePath(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
                throw new ArgumentException("path cannot be null, empty, or whitespace.");
            string[] splits = rawPath.Split(pathSeps);
            for (int i = 0; i < splits.Length; i++)
            {
                string part = splits[i].Trim();
                if (string.IsNullOrWhiteSpace(part)) throw new ArgumentException($"Empty path segment is not allowed\n original path: '{rawPath}'");
                if (part.EndsWith('.'))  //屏蔽掉 "." ".." ".. .." "xxx." 等写法
                {
                    throw new ArgumentException($"Path segment: '{part}' is not allowed\n original path: '{rawPath}'");
                }
                if (part.IndexOfAny(invalidFileNameChars) >= 0)
                {
                    throw new ArgumentException($"Path segment: '{part}' contain invalid File name char\n original path: '{rawPath}'");
                }
                int firstDot = part.IndexOf('.');
                string baseName = firstDot < 0 ? part : part.Substring(0, firstDot).TrimEnd(' ');
                if (reservedDeviceNames.Contains(baseName))
                {
                    throw new ArgumentException($"Path segment: '{part}' uses a reserved Windows device name\n original path: '{rawPath}'", nameof(rawPath));
                }
                splits[i] = part;
            }
            string normalizedPath = string.Join("/",  splits);
            return normalizedPath;
        }
    }
}
