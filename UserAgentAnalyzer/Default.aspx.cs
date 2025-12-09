using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;

namespace UserAgentAnalyzer
{
    public partial class Default : Page
    {
        private LanguageService _languageService;
        private UserAgentService _userAgentService;
        private UserAgentInfo _userAgentInfo;

        protected void Page_Load(object sender, EventArgs e)
        {
            _languageService = new LanguageService();
            _userAgentService = new UserAgentService();

            if (!IsPostBack)
            {
                InitializeLanguage();
                StoreUserAgent();
                LoadUserAgentData();
            }
            else
            {
                LoadStoredData();
            }

            ApplyTranslations();
        }

        private void InitializeLanguage()
        { 
            var culture = new CultureInfo(hfLanguage.Value);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        private void StoreUserAgent()
        {
            var userAgent = Request.UserAgent ?? "Unknown";
            hfUserAgent.Value = userAgent;
        }

        private void LoadUserAgentData()
        {
            try
            {
                var userAgent = hfUserAgent.Value;
                //var userAgent = "Mozilla/5.0 (Linux; Android 11; SM-G9980U1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/87.0.4280.101 Mobile Safari/537.36";
                _userAgentInfo = _userAgentService.AnalyzeUserAgent(userAgent);

                // Store in session for postbacks
                Session["UserAgentInfo"] = _userAgentInfo;
            }
            catch (ApplicationException ex)
            {
                // Log error
                System.Diagnostics.Trace.TraceError($"API Error: {ex.Message}");

                // Use fallback data
                var userAgent = hfUserAgent.Value;
                //var userAgent = "Mozilla/5.0 (Linux; Android 11; SM-G9980U1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/87.0.4280.101 Mobile Safari/537.36";
                _userAgentInfo = _userAgentService.GetFallbackData(userAgent);

                // Show error modal via JavaScript
                ClientScript.RegisterStartupScript(
                    GetType(),
                    "ShowError",
                    "showError('" + _languageService.GetTranslation("ApiError") + "');",
                    true
                );

                Session["UserAgentInfo"] = _userAgentInfo;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Unexpected Error: {ex.Message}");

                var userAgent = hfUserAgent.Value;
                _userAgentInfo = _userAgentService.GetFallbackData(userAgent);

                ClientScript.RegisterStartupScript(
                    GetType(),
                    "ShowError",
                    "showError('" + _languageService.GetTranslation("NetworkError") + "');",
                    true
                );

                Session["UserAgentInfo"] = _userAgentInfo;
            }
        }

        private void LoadStoredData()
        {
            _userAgentInfo = Session["UserAgentInfo"] as UserAgentInfo;

            if (_userAgentInfo == null)
            {
                LoadUserAgentData();
            }
        }

        private void ApplyTranslations()
        {
            var translations = _languageService.GetAllTranslations();

            // Page title and headers
            pageTitle.InnerText = translations["UserAgentAnalysis"];
            loadingText.InnerText = translations["Loading"];
            analysisTitle.InnerText = translations["UserAgentAnalysis"];
            summaryTitle.InnerText = "Summary";

            // Table headers
            thProperty.InnerText = "Property";
            thValue.InnerText = "Value";

            // Table cells
            tdUserAgent.InnerText = translations["UserAgent"];
            tdType.InnerText = translations["Type"];
            tdName.InnerText = translations["Name"];
            tdVersion.InnerText = translations["Version"];
            tdVersionMajor.InnerText = translations["VersionMajor"];
            tdDeviceType.InnerText = translations["DeviceType"];
            tdDeviceBrand.InnerText = translations["DeviceBrand"];
            tdDeviceModel.InnerText = translations["DeviceModel"];
            tdEngine.InnerText = translations["Engine"];
            tdEngineVersion.InnerText = translations["EngineVersion"];
            tdOs.InnerText = translations["Os"];
            tdOsVersion.InnerText = translations["OsVersion"];
            tdOsFamily.InnerText = translations["OsFamily"];
            

            // Error modal
            errorTitle.InnerText = translations["Error"];
            retryButton.InnerText = translations["Retry"];
            closeErrorButton.InnerText = translations["Close"];

            // Populate data if available
            if (_userAgentInfo != null)
            {
                lblUserAgent.Text = HttpUtility.HtmlEncode(_userAgentInfo.UserAgent);
                lblType.Text = _userAgentInfo.Type;
                lblName.Text = _userAgentInfo.Name;
                lblVersion.Text = _userAgentInfo.Version;
                lblVersionMajor.Text = _userAgentInfo.VersionMajor;
                lblDeviceType.Text = _userAgentInfo.DeviceType;
                lblDeviceBrand.Text = _userAgentInfo.DeviceBrand;
                lblDeviceModel.Text = _userAgentInfo.DeviceModel;
                lblEngine.Text = _userAgentInfo.Engine;
                lblEngineVersion.Text = _userAgentInfo.EngineVersion;
                lblOs.Text = _userAgentInfo.Os;
                lblOsVersion.Text = _userAgentInfo.OsVersion;
                lblOsFamily.Text = _userAgentInfo.OsFamily;
                analysisDate.InnerText = _userAgentInfo.AnalysisDate.ToString("yyyy-MM-dd HH:mm:ss");

                // Summary
                deviceText.InnerText = GetDeviceSummary();
                browserText.InnerText = $"{_userAgentInfo.Name} {_userAgentInfo.Version}";
                osText.InnerText = $"{_userAgentInfo.Os} {_userAgentInfo.OsVersion}";

                // Update icon based on device type
                UpdateDeviceIcon();
            }
        }

        private string GetDeviceSummary()
        {
            if (_userAgentInfo == null) return "Unknown";

            if (_userAgentInfo.IsMobile) return "Mobile Device";
            if (_userAgentInfo.IsTablet) return "Tablet";
            if (_userAgentInfo.IsDesktop) return "Desktop";

            return _userAgentInfo.DeviceType;
        }

        private void UpdateDeviceIcon()
        {
            if (_userAgentInfo == null) return;

            string iconClass = "fas fa-desktop"; // Default

            if (_userAgentInfo.IsMobile) iconClass = "fas fa-mobile-alt";
            else if (_userAgentInfo.IsTablet) iconClass = "fas fa-tablet-alt";
            else if (_userAgentInfo.DeviceType.ToLower().Contains("tv")) iconClass = "fas fa-tv";

            // Update via JavaScript
            ClientScript.RegisterStartupScript(
                GetType(),
                "UpdateDeviceIcon",
                $"document.querySelector('#deviceSummary i').className = '{iconClass}';",
                true
            );
        }

        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Force reload with new language
            Response.Redirect(Request.Url.AbsoluteUri);
        }
    }
}