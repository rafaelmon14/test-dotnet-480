<%@ Page Language="C#" %>
<%@ Import Namespace="System.Net" %>
<%@ Import Namespace="System.Collections.Specialized" %>
<%@ Import Namespace="System.Web.Script.Serialization" %>

<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string userId = ConfigurationManager.AppSettings["NeutrinoApiUserId"];
            string apiKey = ConfigurationManager.AppSettings["NeutrinoApiKey"];
            string apiUrl = "https://neutrinoapi.com/ua-lookupa";
            
            string testUserAgent = "Mozilla/5.0 (Linux; Android 11; SM-G9980U1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/87.0.4280.101 Mobile Safari/537.36";
            
            using (var client = new WebClient())
            {
                client.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                
                var parameters = new NameValueCollection
                {
                    {"user-id", userId},
                    {"api-key", apiKey},
                    {"ua", testUserAgent}
                };
                
                litInfo.Text = "<h3>Parámetros enviados:</h3>";
                litInfo.Text += $"<p>URL: {apiUrl}</p>";
                litInfo.Text += $"<p>User ID: {userId}</p>";
                litInfo.Text += $"<p>API Key: {apiKey.Substring(0, Math.Min(5, apiKey.Length))}...</p>";
                litInfo.Text += $"<p>User-Agent: {testUserAgent}</p>";
                
                try
                {
                    var responseBytes = client.UploadValues(apiUrl, "POST", parameters);
                    string responseString = System.Text.Encoding.UTF8.GetString(responseBytes);
                    
                    litInfo.Text += "<h3>Respuesta de la API:</h3>";
                    litInfo.Text += $"<pre>{WebUtility.HtmlEncode(responseString)}</pre>";
                    
                    // Intentar deserializar
                    try
                    {
                        var serializer = new JavaScriptSerializer();
                        var dict = serializer.Deserialize<Dictionary<string, object>>(responseString);
                        
                        litInfo.Text += "<h3>Datos parseados:</h3>";
                        litInfo.Text += "<table border='1'><tr><th>Clave</th><th>Valor</th></tr>";
                        foreach (var key in dict.Keys)
                        {
                            litInfo.Text += $"<tr><td>{key}</td><td>{dict[key]}</td></tr>";
                        }
                        litInfo.Text += "</table>";
                    }
                    catch (Exception parseEx)
                    {
                        litInfo.Text += $"<p>Error parseando JSON: {parseEx.Message}</p>";
                    }
                }
                catch (WebException wex)
                {
                    litInfo.Text += "<h3>Error WebException:</h3>";
                    litInfo.Text += $"<p>Mensaje: {wex.Message}</p>";
                    
                    if (wex.Response != null)
                    {
                        using (var response = (HttpWebResponse)wex.Response)
                        {
                            litInfo.Text += $"<p>Status: {response.StatusCode} ({response.StatusDescription})</p>";
                            
                            using (var reader = new System.IO.StreamReader(response.GetResponseStream()))
                            {
                                string errorText = reader.ReadToEnd();
                                litInfo.Text += $"<p>Detalles: {WebUtility.HtmlEncode(errorText)}</p>";
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            litInfo.Text = $"<p>Error general: {ex.Message}</p><pre>{ex.StackTrace}</pre>";
        }
    }
</script>

<!DOCTYPE html>
<html>
<head>
    <title>Test API</title>
</head>
<body>
    <h1>Prueba de conexión a NeutrinoAPI</h1>
    <asp:Literal ID="litInfo" runat="server" />
</body>
</html>