<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="AddEmailDetails.aspx.vb" Inherits="Admin_EmailDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .ui-TelericRadEditor .reToolbar {
            width: 100% !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true"
    ShowSummary="false" ValidationGroup="VgEvidence" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label CssClass="ReqFields" ID="lblIsRequired" runat="server" meta:resourcekey="lblIsRequired"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                    </div>
                </div>
                <div class="close-icons-pos">
                    <asp:LinkButton ID="lnkBack" runat="server" CausesValidation="False"
                        PostBackUrl="~/Admin/DefineEmail.aspx">
                        <asp:Image ID="imgBack" runat="server" ToolTip="<%$ Resources:Strings,imgBack %>" ImageAlign="AbsMiddle"
                            ImageUrl="../Images/Icons/close.png" CssClass="Hyperlink" onmouseover="this.src='../Images/Icons/close1.png'" onmouseout="this.src='../Images/Icons/close.png'" />
                    </asp:LinkButton>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <div class="pull-left">
                            <asp:Label ID="lblTemplate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblTemplate"></asp:Label>
                        </div>
                          <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                        <asp:DropDownList ID="ddlEmailTemplate" runat="server" AppendDataBoundItems="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="ReqValArName" runat="server" ControlToValidate="ddlEmailTemplate" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgEvidence" meta:resourcekey="errMsg8" InitialValue="-1" Display="None"></asp:RequiredFieldValidator>

                    </div>
                    <div class="col-md-6">
                          <div class="pull-left">
                           <asp:Label ID="lblUsedFor" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblused"></asp:Label>
                        </div>
                        
                          <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                        <asp:DropDownList ID="ddlUsedFor" runat="server">
                            <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Visitor" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Employee" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfUsedFor" runat="server" ControlToValidate="ddlUsedFor" CssClass="ValidationNew" SetFocusOnError="true"
                            ValidationGroup="VgEvidence" meta:resourcekey="rfUsedFor" InitialValue="-1" Display="None" ></asp:RequiredFieldValidator>

                    </div>

                </div>
                <div class="row" style="display:none;">
                    <div class="col-md-6">
                        <div class="pull-left">
                        <asp:Label ID="lblsender_en" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblsender_en"></asp:Label>
                        </div>
                         <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                        <asp:TextBox ID="txtEmailSenderNameAr" runat="server" CssClass="txtboxar" TabIndex="1"></asp:TextBox>
                    </div>
                    <div class="col-md-6">
                         <div class="pull-left">
                            <asp:Label ID="lblemailfrom" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblemailfrom"></asp:Label>
                        </div>
                         <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                        <asp:TextBox ID="txtEmailFrom" runat="server" CssClass="txtbox" TabIndex="1"></asp:TextBox>

                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmailFrom" Display="None"
                            meta:resourcekey="errMsg9" ValidationGroup="VgEvidence" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>

                    </div>
                </div>
                <div class="row" >
                    <div class="col-md-6">
                         <div class="pull-left">
                            <asp:Label ID="lblcc" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblcc"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                        <asp:TextBox ID="txtEmailCC" runat="server" CssClass="txtboxar" TabIndex="1"></asp:TextBox>

                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtEmailCC" Display="None"
                            ValidationGroup="VgEvidence" meta:resourcekey="errMsg10" ValidationExpression="^(\s*,?\s*[0-9a-zA-Z]([-.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})+\s*$"></asp:RegularExpressionValidator>
                    </div>                
                    <div class="col-md-6">
                        <div class="pull-left">
                             <asp:Label ID="lblsub_en" runat="server" CssClass="Profiletitletxt"  meta:resourcekey="lblsub_en"></asp:Label>
                         </div>  
                         <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                        <asp:TextBox ID="txtEmailSubjectEn" runat="server" CssClass="txtbox" TabIndex="1"></asp:TextBox>
                    </div>
                    <div class="col-md-6 mar-20">
                        <!--<asp:Label ID="lblstatus" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblstatus"></asp:Label>-->
                        <asp:CheckBox ID="ChkbxStatus" Text=" " runat="server" Checked="True" CssClass="Profiletitletxt" TabIndex="1" meta:resourcekey="lblstatus" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-xs-12">
                        <div class="clearfix">
                        <div class="pull-left">
                        <asp:Label ID="lblbody_en" runat="server" CssClass="Profiletitletxt"
                            meta:resourcekey="lblbody_en"></asp:Label>
                         </div>   
                         <div class="pull-left">
                            <span class="mandatorynew" style="top: 5px;">*</span>
                        </div>
                         </div>
                        <Telerik:RadEditor ID="rdEdrEmailBody" runat="server" ToolsFile="~/App_Data/RadEditorTollBar.xml" RenderMode="Lightweight">
                            <Content>
                            </Content>

                        </Telerik:RadEditor>
                    </div>
                </div>

                <div class="row">

                    <div class="col-md-4">
                        <asp:Button ID="imgSave" SkinID="Save" runat="server" ValidationGroup="VgEvidence" TabIndex="1" Text="<%$ Resources:Strings,btnSave %>" />


                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

