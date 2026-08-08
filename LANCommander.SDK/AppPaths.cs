using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace LANCommander.SDK {
    public static class AppPaths {
        private static readonly object Lock = new object();
        private static string _configDir = null!;
        private static string _dataDir = null!;
        
        public const string ConfigEnv = "LANCOMMANDER_CONFIG_DIR";
        public const string DataEnv = "LANCOMMANDER_DATA_DIR";

        public static string GetConfigDirectory() {
            if (_configDir != null) return _configDir;
            lock (Lock) {
                if(_configDir != null) return _configDir;
                
                var overrideDir = Environment.GetEnvironmentVariable(ConfigEnv);
                if (!string.IsNullOrEmpty(overrideDir)) {
                    _configDir = Path.GetFullPath(overrideDir);
                } else {
                    string root;
                    
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) {
                        var xdgConfig = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
                        root = !string.IsNullOrEmpty(xdgConfig) ? xdgConfig : 
                            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
                    } else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) {
                        root = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                            "Library", "Application Support");
                    } else { // Windows
                        root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                    }
                    
                    var asm = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
                    var companyAttr = asm.GetCustomAttribute<AssemblyCompanyAttribute>();
                    string company = (companyAttr != null) ? companyAttr.Company! : "LANCommander";
                    _configDir = Path.Combine(root, company, "config");
                }
                
                Directory.CreateDirectory(_configDir);
            }
            return _configDir;
        }

        public static string GetDataDirectory() {
            if (_dataDir != null) return _dataDir;
            lock (Lock) {
                if(_dataDir != null) return _dataDir;
                
                var overrideDir = Environment.GetEnvironmentVariable(DataEnv);
                if (!string.IsNullOrEmpty(overrideDir)) {
                    _dataDir = Path.GetFullPath(overrideDir);
                } else {
                    string root;
                    
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) {
                        var xdgData = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
                        root = !string.IsNullOrEmpty(xdgData) ? xdgData : 
                            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
                    } else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) {
                        root = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                            "Library", "Application Support");
                    } else { // Windows
                        root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    }
                    
                    var asm = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
                    var companyAttr = asm.GetCustomAttribute<AssemblyCompanyAttribute>();
                    string company = (companyAttr != null) ? companyAttr.Company! : "LANCommander";
                    _dataDir = Path.Combine(root, company, "data");
                }
                
                Directory.CreateDirectory(_dataDir);
            }
            return _dataDir;
        }

        public static string GetConfigPath(params string[] paths) {
            return Path.Combine(GetConfigDirectory(), Path.Combine(paths));
        }

        public static string GetDataPath(params string[] paths) {
            return Path.Combine(GetDataDirectory(), Path.Combine(paths));
        }

        public static bool ConfigDirectoryIsMounted() {
            var path = GetConfigDirectory();
            try {
                foreach (var line in File.ReadLines("/proc/self/mountinfo")) {
                    var parts = line.Split(' ');
                    if (parts.Length > 4 && string.Equals(parts[4], path, StringComparison.Ordinal))
                        return true;
                }
            } catch { /* Pas sur Linux ou non monté */ }
            return false;
        }
    }
}
