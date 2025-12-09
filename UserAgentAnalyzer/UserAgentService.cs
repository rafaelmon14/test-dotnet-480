using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Net;
using System.Web.Script.Serialization;


    public class UserAgentService
    {
        private readonly string _apiUrl;
        private readonly string _userId;
        private readonly string _apiKey;

        public UserAgentService()
        {
            _apiUrl = ConfigurationManager.AppSettings["NeutrinoApiUrl"];
            _userId = ConfigurationManager.AppSettings["NeutrinoApiUserId"];
            _apiKey = ConfigurationManager.AppSettings["NeutrinoApiKey"];
        }

        public UserAgentInfo AnalyzeUserAgent(string userAgentString)
        {
            try
            {
                using (var client = new WebClient())
                {
                    // Configurar credenciales
                    var parameters = new NameValueCollection
                    {
                        {"user-id", _userId},
                        {"api-key", _apiKey},
                        {"user-agent", userAgentString},
                        {"output-case", "camel"}
                    };

                    // Enviar solicitud a la API
                    var response = client.UploadValues(_apiUrl, parameters);
                    var responseString = System.Text.Encoding.UTF8.GetString(response);

                    // Deserializar respuesta
                    var serializer = new JavaScriptSerializer();
                    var result = serializer.Deserialize<dynamic>(responseString);

                    // Mapear a nuestro modelo
                    return MapToUserAgentInfo(userAgentString, result);
                }
            }
            catch (WebException ex)
            {
                throw new ApplicationException("API_ERROR", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("UNKNOWN_ERROR", ex);
            }
        }

        private UserAgentInfo MapToUserAgentInfo(string userAgentString, dynamic apiResult)
        {
            return new UserAgentInfo
            {
                UserAgent = userAgentString,
                Type = apiResult.ContainsKey("type") ? apiResult["type"] : "Unknown",
                Name = apiResult.ContainsKey("name") ? apiResult["name"] : "Unknown",
                Version = apiResult.ContainsKey("version") ? apiResult["version"] : "Unknown",
                VersionMajor = apiResult.ContainsKey("versionMajor") ? apiResult["versionMajor"] : "Unknown",
                DeviceType = apiResult.ContainsKey("deviceType") ? apiResult["deviceType"] : "Unknown",
                DeviceBrand = apiResult.ContainsKey("deviceBrand") ? apiResult["deviceBrand"] : "Unknown",
                DeviceModel = apiResult.ContainsKey("deviceModel") ? apiResult["deviceModel"] : "Unknown",
                Engine = apiResult.ContainsKey("engine") ? apiResult["engine"] : "Unknown",
                EngineVersion = apiResult.ContainsKey("engineVersion") ? apiResult["engineVersion"] : "Unknown",
                Os = apiResult.ContainsKey("os") ? apiResult["os"] : "Unknown",
                OsVersion = apiResult.ContainsKey("osVersion") ? apiResult["osVersion"] : "Unknown",
                OsFamily = apiResult.ContainsKey("osFamily") ? apiResult["osFamily"] : "Unknown",
                IsMobile = apiResult.ContainsKey("isMobile") ? apiResult["isMobile"] : false,
                IsTablet = apiResult.ContainsKey("isTablet") ? apiResult["isTablet"] : false,
                IsDesktop = apiResult.ContainsKey("isDesktop") ? apiResult["isDesktop"] : false,
                IsBot = apiResult.ContainsKey("isBot") ? apiResult["isBot"] : false,
                AnalysisDate = DateTime.Now
            };
        }

        public UserAgentInfo GetFallbackData(string userAgentString)
        {
            // Datos de fallback en caso de error de API
            return new UserAgentInfo
            {
                UserAgent = userAgentString,
                Type = "Browser",
                Name = GetBrowserNameFromUserAgent(userAgentString),
                Version = "Unknown",
                VersionMajor = "Unknown",
                DeviceType = "Unknown",
                DeviceBrand = "Unknown",
                DeviceModel = "Unknown",
                Engine = "Unknown",
                EngineVersion = "Unknown",
                Os = GetOsFromUserAgent(userAgentString),
                OsVersion = "Unknown",
                OsFamily = "Unknown",
                IsMobile = userAgentString.ToLower().Contains("mobile"),
                IsTablet = userAgentString.ToLower().Contains("tablet"),
                IsDesktop = !userAgentString.ToLower().Contains("mobile") && !userAgentString.ToLower().Contains("tablet"),
                IsBot = userAgentString.ToLower().Contains("bot"),
                AnalysisDate = DateTime.Now
            };
        }

        private string GetBrowserNameFromUserAgent(string userAgent)
        {
            if (userAgent.Contains("Chrome")) return "Chrome";
            if (userAgent.Contains("Firefox")) return "Firefox";
            if (userAgent.Contains("Edge")) return "Edge";
            if (userAgent.Contains("Safari")) return "Safari";
            if (userAgent.Contains("Opera")) return "Opera";
            return "Unknown";
        }

        private string GetOsFromUserAgent(string userAgent)
        {
            if (userAgent.Contains("Windows")) return "Windows";
            if (userAgent.Contains("Mac OS")) return "macOS";
            if (userAgent.Contains("Linux")) return "Linux";
            if (userAgent.Contains("Android")) return "Android";
            if (userAgent.Contains("iOS")) return "iOS";
            return "Unknown";
        }
    }