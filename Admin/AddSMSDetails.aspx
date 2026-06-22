<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddSMSDetails.aspx.vb" Inherits="Admin_AddSMSDetails" %>

<%@ Import Namespace="SmartV.UTILITIES" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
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
                    <div class="col-md-4">
                        <asp:LinkButton ID="lnkBack" runat="server" CausesValidation="False"
                            PostBackUrl="~/Admin/SMSDetails.aspx">
                            <asp:Image ID="imgBack" runat="server" ToolTip="<%$ Resources:Strings,imgBack %>" ImageAlign="AbsMiddle"
                                ImageUrl="~/Images/Icons/Cancelo.png" CssClass="Hyperlink" onmouseover="this.src='../Images/Icons/Cancel.png'" onmouseout="this.src='../Images/Icons/Cancelo.png'" />
                        </asp:LinkButton>
                    </div>

                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblBody_Ar" runat="server" CssClass="Profiletitletxt"
                            meta:resourcekey="lblBody_Ar"></asp:Label>
                        <asp:TextBox ID="txtBody_Ar" runat="server" Width="320px" 
                            CssClass="txtboxar" TabIndex="1" TextMode="MultiLine" Height="150px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValNation" runat="server" ControlToValidate="txtBody_Ar" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgCategory" meta:resourcekey="errMsg1"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblBody_EN" runat="server" CssClass="Profiletitletxt"
                            meta:resourcekey="lblBody_EN"></asp:Label>
                        <asp:TextBox ID="txtBody_EN" runat="server" Width="320px" CssClass="txtbox"
                            TabIndex="1" TextMode="MultiLine" Height="150px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtBody_EN" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgCategory" meta:resourcekey="errMsg2"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblTemplateName" runat="server" CssClass="Profiletitletxt"
                            meta:resourcekey="lblTemplateName"></asp:Label>
                        <asp:TextBox ID="txtTemplateName" runat="server" Width="320px" CssClass="txtbox"
                            TabIndex="1" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtTemplateName" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgCategory" meta:resourcekey="errMsg2"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="empty-label"></div>
                        <%-- <asp:CheckBox ID="chkActive" runat="server" Checked="True" TabIndex="1" meta:resourcekey="lblIsActiveResource" CssClass="Profiletitletxt"/>--%>
                        <asp:CheckBox ID="chkActive" runat="server" Checked="True" Text=" " CssClass="Profiletitletxt"
                            TabIndex="1" meta:resourcekey="chkActive" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="imgSave" runat="server"  SkinID="Save" ValidationGroup="VgCategory" TabIndex="1" Text="<%$ Resources:Strings,btnSave %>"/>
                        <asp:Button ID="imgClear" runat="server"  SkinID="Clear"  ValidationGroup="VGGroups" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>"/>
                       
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

