<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="EmailConfig.aspx.vb" Inherits="Admin_AddColor" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblEmail" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblEmail"></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" Width="320px" CssClass="txtbox" TabIndex="1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmail"
                            CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="VgEvidence">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionEmail" runat="server" ControlToValidate="txtEmail"
                            CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="VgEvidence"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" meta:resourcekey="ErrEmailFormat"
                            Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblsmtpusername" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblsmtpusername"></asp:Label>
                        <asp:TextBox ID="txtsmtpusername" runat="server" Width="320px" CssClass="txtbox"
                            TabIndex="1" TextMode="SingleLine"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValsmtpusername" runat="server" ControlToValidate="txtsmtpusername"
                            CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="VgEvidence">*</asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblpassword" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblpassword"></asp:Label>
                        <asp:TextBox ID="txtpassword" runat="server" Width="320px" CssClass="txtbox" TabIndex="1"
                            TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValpassword" runat="server" ControlToValidate="txtpassword"
                            CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="VgEvidence">*</asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblsmtpserver" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblsmtpserver"></asp:Label>
                        <asp:TextBox ID="txtsmtpserver" runat="server" Width="320px" CssClass="txtboxar"
                            TabIndex="1" TextMode="SingleLine"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValsmtpserver" runat="server" ControlToValidate="txtsmtpserver"
                            CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="VgEvidence"
                            meta:resourcekey="errMsg8">*</asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblserverport" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblserverport"></asp:Label>
                        <asp:TextBox ID="txtserverport" runat="server" Width="320px" CssClass="txtbox" TabIndex="1"
                            TextMode="SingleLine"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                            TargetControlID="txtserverport" FilterMode="ValidChars" FilterType="Numbers">
                        </ajaxToolkit:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="ReqValserverport" runat="server" ControlToValidate="txtserverport"
                            CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="VgEvidence">*</asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="imgSave" runat="server" SkinID="Save" ValidationGroup="VgEvidence"
                            TabIndex="1" Text="<%$ Resources:Strings,btnSave %>" />
                        
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
