using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;


    public class LanguageService
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Translations =
            new Dictionary<string, Dictionary<string, string>>
        {
            {
                "es", new Dictionary<string, string>
                {
                    {"Loading", "Cargando datos..."},
                    {"UserAgentAnalysis", "Análisis del User-Agent"},
                    {"UserAgent", "User-Agent"},
                    {"Type", "Tipo"},
                    {"Name", "Nombre"},
                    {"Version", "Versión"},
                    {"VersionMajor", "Versión Principal"},
                    {"DeviceType", "Tipo de Dispositivo"},
                    {"DeviceBrand", "Marca del Dispositivo"},
                    {"DeviceModel", "Modelo del Dispositivo"},
                    {"Engine", "Motor de Renderizado"},
                    {"EngineVersion", "Versión del Motor"},
                    {"Os", "Sistema Operativo"},
                    {"OsVersion", "Versión del SO"},
                    {"OsFamily", "Familia del SO"},
                    {"IsMobile", "Es Móvil"},
                    {"IsTablet", "Es Tablet"},
                    {"IsDesktop", "Es Escritorio"},
                    {"IsBot", "Es Bot"},
                    {"AnalysisDate", "Fecha de Análisis"},
                    {"Yes", "Sí"},
                    {"No", "No"},
                    {"Error", "Error"},
                    {"ApiError", "Error al consultar la API. Por favor, inténtelo de nuevo más tarde."},
                    {"NetworkError", "Error de conexión. Verifique su conexión a internet."},
                    {"Retry", "Reintentar"},
                    {"Close", "Cerrar"}
                }
            },
            {
                "en", new Dictionary<string, string>
                {
                    {"Loading", "Loading data..."},
                    {"UserAgentAnalysis", "User-Agent Analysis"},
                    {"UserAgent", "User-Agent"},
                    {"Type", "Type"},
                    {"Name", "Name"},
                    {"Version", "Version"},
                    {"VersionMajor", "Major Version"},
                    {"DeviceType", "Device Type"},
                    {"DeviceBrand", "Device Brand"},
                    {"DeviceModel", "Device Model"},
                    {"Engine", "Rendering Engine"},
                    {"EngineVersion", "Engine Version"},
                    {"Os", "Operating System"},
                    {"OsVersion", "OS Version"},
                    {"OsFamily", "OS Family"},
                    {"IsMobile", "Is Mobile"},
                    {"IsTablet", "Is Tablet"},
                    {"IsDesktop", "Is Desktop"},
                    {"IsBot", "Is Bot"},
                    {"AnalysisDate", "Analysis Date"},
                    {"Yes", "Yes"},
                    {"No", "No"},
                    {"Error", "Error"},
                    {"ApiError", "Error querying API. Please try again later."},
                    {"NetworkError", "Connection error. Check your internet connection."},
                    {"Retry", "Retry"},
                    {"Close", "Close"}
                }
            }
        };

        public string GetCurrentLanguage()
        {
            var language = HttpContext.Current.Request.UserLanguages?[0];

            if (!string.IsNullOrEmpty(language))
            {
                // Extraer el código de idioma (es-ES -> es)
                var langCode = language.Split('-')[0].ToLower();

                if (Translations.ContainsKey(langCode))
                {
                    return langCode;
                }
            }

            return "en"; // Idioma por defecto
        }

        public string GetTranslation(string key)
        {
            var langCode = GetCurrentLanguage();

            if (Translations.ContainsKey(langCode) && Translations[langCode].ContainsKey(key))
            {
                return Translations[langCode][key];
            }

            // Fallback a inglés
            return Translations["en"].ContainsKey(key) ? Translations["en"][key] : key;
        }

        public Dictionary<string, string> GetAllTranslations()
        {
            var langCode = GetCurrentLanguage();
            return Translations.ContainsKey(langCode) ? Translations[langCode] : Translations["en"];
        }
    }
