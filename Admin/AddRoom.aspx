<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddRoom.aspx.vb" Inherits="Admin_AddRoom" %>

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
                <div class="close-icons-pos">
                    <div class="close-icons-pos">
                        <a href="DefineRooms.aspx">
                            <img src="../Images/Icons/close.png" alt='<%=Resources.Strings.imgBack %>' />
                        </a>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3">
                         <div class="pull-left">
                        <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                             </div>
                         <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                    </div>

                </div>
                <div class="row">
                    <div class="col-xs-6">
                         <div class="pull-left">
                        <asp:Label ID="lblBuilding" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Building %>"></asp:Label>
                           </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlbuildings" runat="server" AutoPostBack="True" AppendDataBoundItems="true"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfBuilding" runat="server" ControlToValidate="ddlbuildings" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$Resources:Strings, rfBuilding %>" InitialValue="-1" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-xs-6">
                        <div class="pull-left">
                        <asp:Label ID="lblFloor" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Floor %>"></asp:Label>
                            </div>
                         <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlfloor" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfFloor" runat="server" ControlToValidate="ddlfloor" CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$Resources:Strings, rfFloor %>" InitialValue="-1" Display="None"></asp:RequiredFieldValidator>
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
                        <asp:RequiredFieldValidator ID="rfNameAr" runat="server" ControlToValidate="txtNameAr" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$Resources:Strings, ArabicName %>" Display="None"></asp:RequiredFieldValidator>

                    </div>
                    <div class="col-md-6">
                         <div class="pull-left">
                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                             </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtNameEn" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfNameEn" runat="server" ControlToValidate="txtNameEn" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$Resources:Strings, EnglishName %>" Display="None"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">

                    <div class="col-md-2 mar-t20">

                        <asp:CheckBox ID="chkActive" runat="server" Checked="True" TabIndex="1" Text="<%$Resources:Strings, Active %>" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">

                        <asp:Button ID="btnSave" runat="server" SkinID="Save" ValidationGroup="Save" TabIndex="1" Text="<%$ Resources:Strings,btnSave %>" />

                        <asp:Button ID="btnClear" runat="server" SkinID="Clear" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>" />

                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

