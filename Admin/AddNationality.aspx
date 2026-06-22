<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddNationality.aspx.vb" Inherits="Admin_AddNationality" %>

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
                          <div class="pull-left">
                        <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                              </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                    </div>
                    
                </div>
                <div class="close-icons-pos">
                    <asp:LinkButton ID="lnkBack" runat="server" CausesValidation="False"
                        PostBackUrl="~/Admin/DefineNationality.aspx">
                        <asp:Image ID="imgBack" runat="server" ToolTip="<%$ Resources:Strings,imgBack %>" ImageAlign="AbsMiddle"
                            ImageUrl="../Images/Icons/close.png" CssClass="Hyperlink" onmouseover="this.src='../Images/Icons/close1.png'" onmouseout="this.src='../Images/Icons/close.png'" />
                    </asp:LinkButton>
                 </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                        <asp:Label ID="lblNatPrifix" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblNatPrifix"></asp:Label>
                            </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtNatPrifix" runat="server" Width="320px" CssClass="txtbox" TabIndex="1" TextMode="MultiLine"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredtxtNatPrifix" runat="server" ControlToValidate="txtEngName" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgEvidence" meta:resourcekey="RequiredtxtNatPrifix" >*</asp:RequiredFieldValidator>

                    </div>
                    <div class="col-md-4">
                           <div class="pull-left">
                        <asp:Label ID="Label1" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblArabicNameResource1"></asp:Label>
                               </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtArName" runat="server" Width="320px" CssClass="txtboxar" TabIndex="1" TextMode="MultiLine"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValArName" runat="server" ControlToValidate="txtArName" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgEvidence" meta:resourcekey="errMsg8"></asp:RequiredFieldValidator>

                    </div>
                     <div class="col-md-4">
                          <div class="pull-left">
                        <asp:Label ID="Label2" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblEnglishNameResource1"></asp:Label>
                              </div>
                          <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtEngName" runat="server" Width="320px" CssClass="txtbox" TabIndex="1" TextMode="MultiLine"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ReqValEngName" runat="server" ControlToValidate="txtEngName" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgEvidence" meta:resourcekey="errMsg7"></asp:RequiredFieldValidator>

                    </div>
                     
                </div>
                <div class="row">
                    <div class="col-md-2 mar-t22">
                   
                        <asp:CheckBox ID="chksave" Text=" " runat="server" Checked="True" CssClass="Profiletitletxt"
                            TabIndex="1" meta:resourcekey="lblIsActiveResource1" />
                    </div>
               
                     <div class="col-md-2 mar-t22">
                      
                        <asp:CheckBox ID="chk_Security" Text=" " runat="server" Checked="True" CssClass="Profiletitletxt"
                            TabIndex="1" meta:resourcekey="lblsecurity" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="imgSave" runat="server"  SkinID="Save" ValidationGroup="VgEvidence" TabIndex="1" Text="<%$ Resources:Strings,btnSave %>"  />
                        <asp:Button ID="imgClear" runat="server"  SkinID="Clear"  TabIndex="1"  Text="<%$ Resources:Strings,btnClear %>" />
                        
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

