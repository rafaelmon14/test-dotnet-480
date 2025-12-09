using System;
using System.Collections.Generic;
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
                        {"ua", userAgentString},
                        //{"output-case", "camel"}
                    };

                // Enviar solicitud a la API
                var response = client.UploadValues(_apiUrl, parameters);
                var responseString = System.Text.Encoding.UTF8.GetString(response);

                System.Diagnostics.Debug.WriteLine("API Response: " + responseString);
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

    private UserAgentInfo MapToUserAgentInfo(string userAgentString, Dictionary<string, object> apiResponse)
    {
        var info = new UserAgentInfo
        {
            UserAgent = userAgentString,
            AnalysisDate = DateTime.Now
        };

        // Mapeo directo de propiedades existentes
        info.Type = GetValue(apiResponse, "type", "Unknown");
        info.Name = GetValue(apiResponse, "name", "Unknown");
        info.Version = GetValue(apiResponse, "version", "Unknown");
        info.VersionMajor = GetValue(apiResponse, "version-major", "Unknown");
        info.DeviceType = GetValue(apiResponse, "type", "Unknown");
        info.DeviceBrand = GetValue(apiResponse, "device-brand", "Unknown");
        info.DeviceModel = GetValue(apiResponse, "device-model", "Unknown");
        info.Engine = GetValue(apiResponse, "browser-engine", "Unknown");
        info.Os = GetValue(apiResponse, "os", "Unknown");
        info.OsVersion = GetValue(apiResponse, "os-version", "Unknown");
        info.OsFamily = GetValue(apiResponse, "os-family", "Unknown");

        // Valores booleanos
        info.IsMobile = GetBoolValue(apiResponse, "is-mobile", false);


        return info;
    }

    private string GetValue(Dictionary<string, object> dict, string key, string defaultValue)
    {
        return dict.ContainsKey(key) && dict[key] != null ?
               dict[key].ToString() : defaultValue;
    }

    private bool GetBoolValue(Dictionary<string, object> dict, string key, bool defaultValue)
    {
        if (dict.ContainsKey(key) && dict[key] != null)
        {
            try
            {
                return Convert.ToBoolean(dict[key]);
            }
            catch
            {
                return defaultValue;
            }
        }
        return defaultValue;
    }

    public UserAgentInfo GetFallbackData(string userAgentString)
    {
        var info = new UserAgentInfo
        {
            UserAgent = userAgentString,
            AnalysisDate = DateTime.Now
        };


        // Valores por defecto
        info.Type = "Browser";
        info.VersionMajor = ExtractMajorVersion(info.Version);
        info.DeviceType = InferDeviceTypeFromUserAgent(userAgentString);
        info.DeviceBrand = "Unknown";
        info.DeviceModel = "Unknown";
        info.Engine = GetEngineFromBrowser(info.Name);
        info.EngineVersion = "Unknown";
        info.OsVersion = "Unknown";
        info.OsFamily = GetOsFamily(info.Os);

        // Inferir booleanos
        info.IsMobile = userAgentString.ToLower().Contains("mobile");
        info.IsTablet = userAgentString.ToLower().Contains("tablet");
        info.IsDesktop = !info.IsMobile && !info.IsTablet;
        info.IsBot = userAgentString.ToLower().Contains("bot") ||
                     userAgentString.ToLower().Contains("crawler") ||
                     userAgentString.ToLower().Contains("spider");

        return info;
    }

    private string ExtractVersionFromUserAgent(string userAgent)
    {
        // Buscar patrones de versión comunes
        var match = System.Text.RegularExpressions.Regex.Match(
            userAgent,
            @"(Chrome|Firefox|Edge|Safari|Opera)[/\s](\d+[\.\d]*)"
        );

        return match.Success ? match.Groups[2].Value : "Unknown";
    }

    private string ExtractMajorVersion(string version)
    {
        if (string.IsNullOrEmpty(version) || version == "Unknown")
            return "Unknown";

        var parts = version.Split('.');
        return parts.Length > 0 ? parts[0] : "Unknown";
    }

    private string GetEngineFromBrowser(string browserName)
    {
        if (string.IsNullOrEmpty(browserName))
            return "Unknown";

        var lowerName = browserName.ToLower();

        if (lowerName.Contains("chrome") || lowerName.Contains("edge"))
            return "Blink";
        if (lowerName.Contains("firefox"))
            return "Gecko";
        if (lowerName.Contains("safari"))
            return "WebKit";
        if (lowerName.Contains("opera"))
            return "Blink"; // Opera moderno usa Blink

        return "Unknown";
    }

    private string GetOsFamily(string os)
    {
        if (string.IsNullOrEmpty(os))
            return "Unknown";

        var lowerOs = os.ToLower();

        if (lowerOs.Contains("windows")) return "Windows";
        if (lowerOs.Contains("mac") || lowerOs.Contains("ios")) return "Apple";
        if (lowerOs.Contains("android")) return "Android";
        if (lowerOs.Contains("linux")) return "Linux";

        return "Unknown";
    }

    private string InferDeviceTypeFromUserAgent(string userAgent)
    {
        var lowerUA = userAgent.ToLower();

        if (lowerUA.Contains("mobile")) return "phone";
        if (lowerUA.Contains("tablet")) return "tablet";
        if (lowerUA.Contains("tv")) return "tv";
        if (lowerUA.Contains("bot") || lowerUA.Contains("crawler")) return "bot";

        return "desktop";
    }
}
