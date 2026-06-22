<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" AutoEventWireup="false" CodeFile="AddKioskMessage.aspx.vb" Inherits="Admin_AddKioskMessage" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <asp:ValidationSummary ID="valSunRole" runat="server" ValidationGroup="Save" ShowMessageBox="True" ShowSummary="False" />
            <div class="Svpanel">
                <div class="close-icons-pos">
                    <div class="">
                        <a href="DefineKioskMessage.aspx">
                            <img src="../Images/Icons/close.png" alt='<%=Resources.Strings.imgBack %>' />
                        </a>
                    </div>
                </div>
                <div class="row">

                    <div class="col-xs-6">
                        <asp:Label ID="lblTitleEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtTitleEn" runat="server"></asp:TextBox>
                    </div>

                    <div class="col-md-6">
                        <asp:Label ID="lblTitleAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtTitleAr" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <asp:Label ID="lblContentEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        <Telerik:RadEditor ID="txtContentEn" runat="server" ToolsFile="~/App_Data/RadEditorTollBar.xml" RenderMode="Lightweight">
                            <Content>
                            </Content>
                        </Telerik:RadEditor>
                    </div>
                    <div class="col-md-6">
                         <asp:Label ID="lblContentAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        <Telerik:RadEditor ID="txtContentAr" runat="server" ToolsFile="~/App_Data/RadEditorTollBar.xml" RenderMode="Lightweight">
                            <Content>
                            </Content>
                        </Telerik:RadEditor>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="imgSave" ValidationGroup="Save" TabIndex="1" runat="server" Text="<%$ Resources:Strings,btnSave %>" SkinID="Save" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>



