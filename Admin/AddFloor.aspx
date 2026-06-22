<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddFloor.aspx.vb" Inherits="Admin_AddFloor" %>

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
                    <div class="">
                        <a href="DefineFloor.aspx">
                            <img src="../Images/Icons/close.png" alt='<%=Resources.Strings.imgBack %>' />
                        </a>
                    </div>
                </div>
                <div class="row">

                    <div class="col-md-12">
                          <div class="pull-left">
                            <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                           </div>
                         <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                    </div>


                    <div class="col-xs-6">
                        <div class="pull-left">
                            <asp:Label ID="lblBuilding" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Building %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlBuildings" runat="server" AppendDataBoundItems="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfBuilding" runat="server" ControlToValidate="ddlBuildings" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="<%$ Resources:Strings,rfBuilding %>" InitialValue="-1" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-xs-6">
                        <asp:Label ID="lblSeqNo" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, SequenceNumber %>"></asp:Label>
                        <asp:TextBox ID="txtSeqNo" runat="server" C></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfSeqNo" runat="server" ControlToValidate="txtSeqNo" CssClass="ValidationNew" SetFocusOnError="true" ValidationGroup="Save" meta:resourcekey="RequiredtxtSeqNo" Display="None"></asp:RequiredFieldValidator>
                    </div>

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
                    <div class="col-md-4 mar-t20">
                        <asp:CheckBox ID="chkActive" runat="server" Checked="True" CssClass="Profiletitletxt" text='<%$Resources:Strings, Active %>'/>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">

                        <asp:Button ID="imgSave" ValidationGroup="Save" TabIndex="1" runat="server" Text="<%$ Resources:Strings,btnSave %>" SkinID="Save" />
                        <asp:Button ID="imgClear" SkinID="Clear" runat="server" ValidationGroup="VGGroups" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>" />

                    </div>
                </div>
            </div>



            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

