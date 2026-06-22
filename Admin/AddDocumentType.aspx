<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddDocumentType.aspx.vb" Inherits="Admin_AddDocumentType" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upDocuments" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ShowSummary="false" ValidationGroup="Save" runat="server" ID="val" ShowMessageBox="true" />
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel">
                <div class="row">
                    <div class="col-xs-12">
                        <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                    </div>
                    <div class="close-icons-pos">
                        <a href="DefineDocumentType.aspx">
                            <img src="../Images/Icons/close.png" alt='<%=Resources.Strings.imgBack %>' />
                        </a>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <div class="pull-left">
                            <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtNameAr" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfNameAr" runat="server" ControlToValidate="txtNameAr" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage='<%$Resources:Strings, rfArabicName %>' Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-6">
                        <div class="pull-left">
                            <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtNameEn" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfNameEn" runat="server" ControlToValidate="txtNameEn" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage='<%$Resources:Strings, rfEnglishName %>' Display="None"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="row">
                    <div class="col-md-2 mar-t20">
                        <asp:CheckBox ID="chkActive" runat="server" Checked="True" TabIndex="1" Text="<%$Resources:Strings, Active %>" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="btnSave" runat="server" SkinID="Save" ValidationGroup="Save" Text="<%$ Resources:Strings,btnSave %>" />
                        <asp:Button ID="btnClear" runat="server" SkinID="Clear" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

