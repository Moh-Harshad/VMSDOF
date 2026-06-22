<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="AddApprovalGroups.aspx.vb" Inherits="Security_AddDefineGroups" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--
    <div class="PageHeader">
        <asp:Label ID="lblPageHeader" runat="server" meta:resourcekey="lblPageHeader" CssClass="PageHeaderTxt"></asp:Label>
    </div>
    -->
    <div class="label-heading-data">
        <h3>
            <asp:Label ID="lblLegendtxt" runat="server" CssClass="newHeaderPagetxt" meta:resourcekey="lblLegendtxt"></asp:Label>
        </h3>
    </div>
    <div class="Svpanel AddApprovalGroups">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlAdd" runat="server" DefaultButton="imgSave">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="pull-left">
                                <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                                </div>
                              <div class="pull-left">
                                    <span class="mandatorynew" style="top: 5px;">*</span>
                                </div>
                        </div>

                    </div>
                    <div class="close-icons-pos">
                        <a href="ApprovalGroups.aspx">
                            <img src="../Images/Icons/close.png" alt='<%= Resources.Strings.imgBack %>' />
                        </a>
                    </div>
                    <div class="row">
                        <div class="col-md-6">
                              <div class="pull-left">
                            <asp:Label ID="Label1" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblGroupArNameResource1"></asp:Label>
                                  </div>
                            <div class="pull-left">
                                    <span class="mandatorynew" style="top: 5px;">*</span>
                                </div>
                            <asp:TextBox ID="txtGroupArName" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="valReqArName" runat="server" ControlToValidate="txtGroupArName"
                                SetFocusOnError="True" meta:resourcekey="valReqArNameResource1" ValidationGroup="VGGroups"
                                CssClass="ValidationNew" Text="*"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6">
                             <div class="pull-left">
                            <asp:Label ID="lblGroupEnName" Text="Group Name - English" runat="server" CssClass="Profiletitletxt"
                                meta:resourcekey="lblGroupEnNameResource"></asp:Label>
                                  </div>
                            <div class="pull-left">
                                    <span class="mandatorynew" style="top: 5px;">*</span>
                                </div>
                            <asp:TextBox ID="txtGroupEnName" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="valReqEnName" runat="server" ControlToValidate="txtGroupEnName"
                                ValidationGroup="VGGroups" SetFocusOnError="True" meta:resourcekey="valReqEnNameResource1"
                                CssClass="ValidationNew" Text="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <br />
                </asp:Panel>
                <asp:ValidationSummary ID="valSunRole" runat="server" ValidationGroup="VGGroups"
                    ShowMessageBox="True" ShowSummary="False" />
                <!--
                <div class="row">
                    <div class="col-md-12">
                        <asp:Label ID="lblserror" runat="server" ForeColor="Red" CssClass="Profiletitletxt"
                            meta:resourcekey="lblserrorResource1"></asp:Label>
                    </div>
                </div>
                -->
                <asp:Panel ID="pnlPermissions" runat="server" meta:resourcekey="pnlPermissionsResource1"
                    CssClass="Alignment">
                    <%--                    <div class="row">
                        <div class="col-md-12">
                            <asp:Label ID="Label2" runat="server" meta:resourcekey="lblUType1" CssClass="Profiletitletxt"></asp:Label>
                        </div>
                    </div>--%>
                    <div class="row">
                        <div class="col-md-12">
                            <asp:Button ID="imgSave" runat="server" Text="<%$ Resources:Strings,btnSave %>" ValidationGroup="VGGroups"
                                SkinID="Save" ToolTip="<%$ Resources:Strings,btnSave %>" TabIndex="1" />

                            <asp:Button ID="imgClear" runat="server" Text="<%$ Resources:Strings,btnClear %>"
                                ValidationGroup="VGGroups" ToolTip="<%$ Resources:Strings,btnClear %>" TabIndex="1"
                                SkinID="Refresh" />


                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
