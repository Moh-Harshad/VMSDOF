<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme"
    AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="_Default" Culture="auto"
    meta:resourcekey="PageResource1" UICulture="auto" %>

<%@ Register Src="../UserControls/UserSummary.ascx" TagName="UserSummary" TagPrefix="uc2" %>
<%@ Register Src="../UserControls/AlertIndicator.ascx" TagName="AlertIndicator" TagPrefix="uc4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pad-130">
         <div class="label-heading-data">
            <h3>
                <span>
                    <%= GetGlobalResourceObject("Strings", "SpUserDocuments")%>   <img src="../assets/img/userdocumenetswhite.png"/>
                </span>
            </h3>
        </div>
        <div class="row">
            
            <div class="col-md-12">
                <div class="row">
                    <div class="col-xs-12">
                        <asp:UpdatePanel ID="upSummary" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <uc2:UserSummary ID="UserSummary1" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <asp:Panel ID="pnlAlerts" runat="server" meta:resourcekey="pnlAlertsResource1">
                            <uc4:AlertIndicator ID="AlertIndicator1" runat="server" />
                        </asp:Panel>
                    </div>
                  
                   
                </div>

            </div>
        </div>
    </div>
</asp:Content>
