using System;


    public class UserAgentInfo
    {
        public string UserAgent { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public string VersionMajor { get; set; }
        public string DeviceType { get; set; }
        public string DeviceBrand { get; set; }
        public string DeviceModel { get; set; }
        public string Engine { get; set; }
        public string EngineVersion { get; set; }
        public string Os { get; set; }
        public string OsVersion { get; set; }
        public string OsFamily { get; set; }
        public bool IsMobile { get; set; }
        public bool IsTablet { get; set; }
        public bool IsDesktop { get; set; }
        public bool IsBot { get; set; }

        public DateTime AnalysisDate { get; set; }
    }
