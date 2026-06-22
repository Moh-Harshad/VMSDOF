<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddGates.aspx.vb" Inherits="Admin_AddGates" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />


    <asp:UpdatePanel ID="upEntryPoint" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="valSunRole" runat="server" ValidationGroup="Save" ShowMessageBox="True" ShowSummary="False" />
            <div class="Svpanel">
                <div class="close-icons-pos">
                    <a href="DefineGates.aspx">
                        <img src="../Images/Icons/close.png" alt='<%=Resources.Strings.imgBack %>' />
                    </a>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <div class="pull-left">
                            <asp:Label ID="lblCompanyGroup" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,Groups %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="true" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfCompanyGroup" runat="server" ControlToValidate="ddlCompanyGroup" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$ Resources:Strings,rfCompanyGroup %>" InitialValue="-1" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-6">
                        <div class="pull-left">
                            <asp:Label ID="lblBuilding" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,Building %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlBuilding" runat="server" AppendDataBoundItems="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfBuilding" runat="server" ControlToValidate="ddlBuilding" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$ Resources:Strings,rfBuilding %>" InitialValue="-1" Display="None"></asp:RequiredFieldValidator>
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
                    <div class="col-md-4">
                        <asp:Button ID="btnSave" runat="server" SkinID="Save" ValidationGroup="Save" Text="<%$ Resources:Strings,btnSave %>" />
                        <asp:Button ID="btnClear" runat="server" SkinID="Clear" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


