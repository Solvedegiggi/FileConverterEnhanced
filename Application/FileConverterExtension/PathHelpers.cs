// <copyright file="FileConverterExtension.cs" company="AAllard">License: http://www.gnu.org/licenses/gpl.html GPL version 3.</copyright>

namespace FileConverterExtension
{
    using System.IO;
    using System;
    using Microsoft.Win32;

    public static class PathHelpers
    {
        private static RegistryKey fileConverterRegistryKey;
        private static string fileConverterPath;

        public static string UserSettingsFilePath => Path.Combine(PathHelpers.GetUserDataFolderPath, "Settings.user.xml");

        public static string DefaultSettingsFilePath
        {
            get
            {
                string pathToFileConverterExecutable = PathHelpers.FileConverterPath;
                if (!string.IsNullOrEmpty(pathToFileConverterExecutable))
                {
                    return Path.Combine(Path.GetDirectoryName(pathToFileConverterExecutable), "Settings.default.xml");
                }

                string assemblyDirectory = Path.GetDirectoryName(typeof(PathHelpers).Assembly.Location);
                if (!string.IsNullOrEmpty(assemblyDirectory))
                {
                    string fallbackSettingsPath = Path.Combine(assemblyDirectory, "Settings.default.xml");
                    if (File.Exists(fallbackSettingsPath))
                    {
                        return fallbackSettingsPath;
                    }
                }

                return null;
            }
        }

        public static RegistryKey FileConverterRegistryKey
        {
            get
            {
                if (PathHelpers.fileConverterRegistryKey == null)
                {
                    PathHelpers.fileConverterRegistryKey = TryOpenSubKey(Registry.CurrentUser, @"Software\FileConverter")
                        ?? TryOpenSubKey(Registry.LocalMachine, @"Software\FileConverter");
                }

                return PathHelpers.fileConverterRegistryKey;
            }
        }

        public static string FileConverterPath
        {
            get
            {
                if (string.IsNullOrEmpty(PathHelpers.fileConverterPath))
                {
                    PathHelpers.fileConverterPath = TryGetRegistryStringValue(PathHelpers.FileConverterRegistryKey, "Path");

                    if (string.IsNullOrEmpty(PathHelpers.fileConverterPath))
                    {
                        string assemblyDirectory = Path.GetDirectoryName(typeof(PathHelpers).Assembly.Location);
                        if (!string.IsNullOrEmpty(assemblyDirectory))
                        {
                            string fallbackExecutablePath = Path.Combine(assemblyDirectory, "FileConverter.exe");
                            if (File.Exists(fallbackExecutablePath))
                            {
                                PathHelpers.fileConverterPath = fallbackExecutablePath;
                            }
                        }
                    }
                }

                return PathHelpers.fileConverterPath;
            }
        }

        public static string GetUserDataFolderPath
        {
            get
            {
                string path = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
                path = Path.Combine(path, "FileConverter");

                if (!Directory.Exists(path))
                {
                    try
                    {
                        Directory.CreateDirectory(path);
                    }
                    catch
                    {
                        // Ignore directory creation failures in restricted contexts.
                    }
                }

                return path;
            }
        }

        internal static RegistryKey TryOpenSubKey(RegistryKey root, string subKey)
        {
            try
            {
                return root?.OpenSubKey(subKey);
            }
            catch (System.Security.SecurityException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        internal static string TryGetRegistryStringValue(RegistryKey key, string valueName)
        {
            try
            {
                return key?.GetValue(valueName) as string;
            }
            catch (System.Security.SecurityException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
