<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="UserAgentAnalyzer.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User-Agent Analyzer</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <link href="Styles/main.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Loading Modal -->
        <div id="loadingModal" class="modal";">
            <div class="modal-content">
                <div class="spinner">
                    <i class="fas fa-spinner fa-spin"></i>
                </div>
                <h2 id="loadingText" runat="server">Loading data...</h2>
            </div>
        </div>

        <!-- Error Modal -->
        <div id="errorModal" class="modal" style="display: none;">
            <div class="modal-content error">
                <div class="error-icon">
                    <i class="fas fa-exclamation-triangle"></i>
                </div>
                <h2 id="errorTitle" runat="server">Error</h2>
                <p id="errorMessage" runat="server"></p>
                <div class="modal-actions">
                    <button type="button" id="retryButton" runat="server" class="btn btn-primary">Retry</button>
                    <button type="button" id="closeErrorButton" runat="server" class="btn btn-secondary">Close</button>
                </div>
            </div>
        </div>

        <!-- Main Content -->
        <div id="mainContent" style="display: none;">
            <div class="container">
                <header>
                    <h1 id="pageTitle" runat="server">User-Agent Analysis</h1>
                    <%--<div class="language-selector">
                        <asp:Label runat="server" AssociatedControlID="ddlLanguage">Language:</asp:Label>
                        <asp:DropDownList ID="ddlLanguage" runat="server" AutoPostBack="true" 
                            OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged">
                            <asp:ListItem Value="auto" Text="Auto"></asp:ListItem>
                            <asp:ListItem Value="en" Text="English"></asp:ListItem>
                            <asp:ListItem Value="es" Text="Español"></asp:ListItem>
                        </asp:DropDownList>
                    </div>--%>
                </header>

                <main>
                    <div class="card">
                        <div class="card-header">
                            <h2 id="analysisTitle" runat="server">Analysis Results</h2>
                            <div class="analysis-date">
                                <i class="far fa-calendar-alt"></i>
                                <span id="analysisDate" runat="server"></span>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="table-responsive">
                                <table id="userAgentTable" class="data-table">
                                    <thead>
                                        <tr>
                                            <th id="thProperty" runat="server">Property</th>
                                            <th id="thValue" runat="server">Value</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td><strong id="tdUserAgent" runat="server">User-Agent</strong></td>
                                            <td><asp:Label ID="lblUserAgent" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdType" runat="server">Type</strong></td>
                                            <td><asp:Label ID="lblType" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdName" runat="server">Name</strong></td>
                                            <td><asp:Label ID="lblName" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdVersion" runat="server">Version</strong></td>
                                            <td><asp:Label ID="lblVersion" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdVersionMajor" runat="server">Major Version</strong></td>
                                            <td><asp:Label ID="lblVersionMajor" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdDeviceType" runat="server">Device Type</strong></td>
                                            <td><asp:Label ID="lblDeviceType" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdDeviceBrand" runat="server">Device Brand</strong></td>
                                            <td><asp:Label ID="lblDeviceBrand" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdDeviceModel" runat="server">Device Model</strong></td>
                                            <td><asp:Label ID="lblDeviceModel" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdEngine" runat="server">Rendering Engine</strong></td>
                                            <td><asp:Label ID="lblEngine" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdEngineVersion" runat="server">Engine Version</strong></td>
                                            <td><asp:Label ID="lblEngineVersion" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdOs" runat="server">Operating System</strong></td>
                                            <td><asp:Label ID="lblOs" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdOsVersion" runat="server">OS Version</strong></td>
                                            <td><asp:Label ID="lblOsVersion" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><strong id="tdOsFamily" runat="server">OS Family</strong></td>
                                            <td><asp:Label ID="lblOsFamily" runat="server"></asp:Label></td>
                                        </tr>
                         
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>

                    <div class="card summary-card">
                        <div class="card-header">
                            <h3 id="summaryTitle" runat="server">Summary</h3>
                        </div>
                        <div class="card-body">
                            <div class="summary-icons">
                                <div class="summary-item" id="deviceSummary">
                                    <i class="fas fa-desktop"></i>
                                    <span id="deviceText" runat="server"></span>
                                </div>
                                <div class="summary-item" id="browserSummary">
                                    <i class="fas fa-globe"></i>
                                    <span id="browserText" runat="server"></span>
                                </div>
                                <div class="summary-item" id="osSummary">
                                    <i class="fab fa-windows"></i>
                                    <span id="osText" runat="server"></span>
                                </div>
                            </div>
                        </div>
                    </div>
                </main>

                <footer>
                    <p>User-Agent Analyzer &copy; <span id="currentYear"></span> | Powered by NeutrinoAPI</p>
                </footer>
            </div>
        </div>

        <asp:HiddenField ID="hfUserAgent" runat="server" />
        <asp:HiddenField ID="hfLanguage" runat="server" />
    </form>

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="Scripts/custom.js"></script>
</body>
</html>