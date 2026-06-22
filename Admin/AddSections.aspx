<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddSections.aspx.vb" Inherits="Admin_AddSections" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <asp:ValidationSummary ID="valSunRole" runat="server" ValidationGroup="Save" ShowMessageBox="True" ShowSummary="False" />
            <div class="Svpanel">
                <div class="row">
                    <div class="col-xs-12">
                        <div class="pull-left">
                        <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                        </div>
                        <div class="pull-left">
                                <span class="mandatorynew" style="top: 5px;">*</span>
                            </div>
                    </div>
                    <div class="close-icons-pos">
                        <a href="DefineSection.aspx">
                            <img src="../Images/Icons/close.png" alt='<%=Resources.Strings.imgBack %>' />
                        </a>
                    </div>
                </div>
                <div class="row">
                        <div class="col-sm-4">
                            <div class="pull-left">
                                <asp:Label ID="lblCompanyGroup" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                            </div>
                            <div class="pull-left">
                                <span class="mandatorynew">*</span>
                            </div>
                            <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="true">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfCompanyGroup" runat="server" ControlToValidate="ddlCompanyGroup" InitialValue="-1" ValidationGroup="Save" ErrorMessage='<%$Resources:Strings, rfCompanyGroup %>' Display="None"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-4">
                                <div class="pull-left">
                                    <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                                </div>
                                <div class="pull-left">
                                    <span class="mandatorynew">*</span>
                                </div>
                                <asp:TextBox ID="txtNameAr" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfNameAr" runat="server" ControlToValidate="txtNameAr" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage='<%$Resources:Strings, rfArabicName %>' Display="None"></asp:RequiredFieldValidator>

                            </div>
                        <div class="col-sm-4">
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
                    <div class="col-md-4 mar-t20">
                        <asp:CheckBox ID="chkSaveActive" runat="server" Checked="True" CssClass="Profiletitletxt" Text='<%$Resources:Strings, Active %>' />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="imgSave" runat="server" ValidationGroup="Save" Text="<%$ Resources:Strings,btnSave %>" SkinID="Save" />
                        <asp:Button ID="imgClear" runat="server" SkinID="Clear" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>" />

                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

