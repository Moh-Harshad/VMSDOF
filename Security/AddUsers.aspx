<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="AddUsers.aspx.vb" Inherits="Security_AddUsers" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">

        function HostSearch() {
            var Lang = $("#hfMasterLang").val();
            var AdnocGroupID = $("#<%=ddlCompanyGroups.ClientID%>").val();
            var SectionID = -1;
            var DivisionID = -1;
            var UserID ='<%=SmartV.UTILITIES.SessionVariables.LoginUser.ID%>'

            $("#<%= txtDirectManager.ClientID %>").autocomplete({
                minLength: 3,
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/Services/AutoComplete.asmx/HostSearch") %>',
                        data: "{ 'HostName': '" + request.term + "','AdnocGroupID':" + AdnocGroupID + ",'SectionID':" + SectionID + ",'DivisionID':" + DivisionID + ",'UserID':" + UserID + ",'Lang':" + Lang + "}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            if (data.d.length > 0) {
                                var jsonData = JSON.parse(data.d);
                                response($.map(jsonData, function (item) {
                                    return {
                                        value: item.Keys,
                                        label: item.Values

                                    }
                                }))
                            }
                        },
                        error: function (response) {
                            console.log(response.responseText);
                        },
                        failure: function (response) {
                            console.log(response.responseText);
                        }
                    });
                },

                select: function (event, ui) {
                    var name = ui.item.label.split(" - ");
                    $("#<%=txtDirectManager.ClientID %>").val(name[0]);
                    $("#<%=hfHostID.ClientID %>").val(ui.item.value);


                    //document.getElementsByClassName("ui-autocomplete").style.display = "none"; 
                    return false;
                },
                focus: function (event, ui) {
                    event.preventDefault();
                    var name = ui.item.label.split(" - ");
                    $("#<%=txtDirectManager.ClientID %>").val(name[0]);
                },
                change: function (event, ui) {

                    if (!ui.item) {
                        $("#<%=txtDirectManager.ClientID %>").val('');
                        $("#<%=hfHostID.ClientID %>").val("");
                    }
                },
                close: function (event, ui) {

                }

            });

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ValidationSummary ID="valSunRole" runat="server" ValidationGroup="VGUsers" ShowMessageBox="True" ShowSummary="False" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel add-definegroups">
                <!--
                <div class="row">
                    
                    <div class="col-md-4">
                        <asp:Label CssClass="ReqFields" ID="Label9" runat="server" meta:resourcekey="lbrequiredtxt"></asp:Label>
                    </div>
                    <div class="col-md-4">
                    </div>
                </div>
                    -->
                 <div class="close-icons-pos">
                    <a href="DefineUsers.aspx" >
                        <img src="../Images/Icons/close.png" alt="<%=Resources.Strings.imgBack %>" />
                    </a>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblUserType" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, UserType %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlUserType" runat="server" CssClass="dropDwonListblack" AppendDataBoundItems="true" TabIndex="1">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfUserType" runat="server" ControlToValidate="ddlUserType" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" meta:resourcekey="rfUserType" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblUserGroup" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, PrivilagesGroups %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlGroupType" runat="server" AppendDataBoundItems="true" CssClass="dropDwonListblack" TabIndex="1">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfPrivilagesGroups" runat="server" ControlToValidate="ddlGroupType" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" meta:resourcekey="rfPrivilagesGroups" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblApprovalGroup" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ApprovalGroup %>"></asp:Label>
                        <asp:DropDownList ID="ddlApprovalGroup" runat="server" AppendDataBoundItems="true" CssClass="dropDwonListblack">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblCompanyGroup" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlCompanyGroups" runat="server" TabIndex="1" CssClass="dropDwonListblack" AppendDataBoundItems="true" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfGroup" runat="server" ControlToValidate="ddlCompanyGroups" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" ErrorMessage="<%$Resources:Strings, rfCompanyGroup %>" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblSection" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Function %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlSection" runat="server" TabIndex="1" CssClass="dropDwonListblack" AppendDataBoundItems="true" AutoPostBack="True">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfSection" runat="server" ControlToValidate="ddlSection" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" meta:resourcekey="rfSection" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblDivision" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Division %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlDivisions" runat="server" TabIndex="1" CssClass="dropDwonListblack" AppendDataBoundItems="true" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfDivision" runat="server" ControlToValidate="ddlDivisions" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" meta:resourcekey="rfDivision" Display="None"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblUserID" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, UserID %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtUserID" runat="server" CssClass="txtbox" TabIndex="1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfUserID" runat="server" ControlToValidate="txtUserID" CssClass="ValidationNew" ValidationGroup="VGUsers" SetFocusOnError="true" meta:resourcekey="rfUserID" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblFullNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtFullNameEn" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfFullNameEN" runat="server" ControlToValidate="txtFullNameEn" Display="none" CssClass="ValidationNew" ValidationGroup="VGUsers" SetFocusOnError="true" meta:resourcekey="rfFullNameEN"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblFullNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtFullNameAr" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfFullNameAr" runat="server" ControlToValidate="txtFullNameAr" Display="none" CssClass="ValidationNew" ValidationGroup="VGUsers" SetFocusOnError="true" meta:resourcekey="rfFullNameAr"></asp:RequiredFieldValidator>
                    </div>

                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblemail" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblemail"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtemail" runat="server" Width="120px"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="reEmail" runat="server" ControlToValidate="txtemail" Display="none" ValidationGroup="VGUsers" meta:resourcekey="reEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfEmail" runat="server" ControlToValidate="txtemail" ValidationGroup="VGUsers" meta:resourcekey="rfEmail" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-2">
                        <div class="pull-left">
                            <asp:Label ID="lblmob" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblmob"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtmobile" runat="server" Width="120px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfMobile" runat="server" ControlToValidate="txtmobile" ValidationGroup="VGUsers" meta:resourcekey="rfMobile" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblExtension" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblExtension"></asp:Label>
                        <asp:TextBox ID="txtExtension" runat="server"></asp:TextBox>
                        <asp:CompareValidator ID="cvExtension" runat="server" ControlToValidate="txtExtension" Display="none" Operator="DataTypeCheck" Type="Integer" ValidationGroup="VGUsers" SetFocusOnError="True" meta:resourcekey="cvExtension"></asp:CompareValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblUserPin" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, UserPin %>"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:TextBox ID="txtUserPin" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfUserPin" runat="server" ControlToValidate="txtUserPin" ValidationGroup="VGUsers" meta:resourcekey="rfUserPin" Display="None"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblbuilding" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblbuilding"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlbuilding" runat="server" CssClass="dropDwonListblack" AutoPostBack="true" AppendDataBoundItems="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfBuilding" runat="server" ControlToValidate="ddlBuilding" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" meta:resourcekey="rfBuilding" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblFloor" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblFloor"></asp:Label>
                        </div>
                        <div class="pull-left">
                            <span class="mandatorynew">*</span>
                        </div>
                        <asp:DropDownList ID="ddlFloor" runat="server" AppendDataBoundItems="true" CssClass="dropDwonListblack" TabIndex="1">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfFloor" runat="server" ControlToValidate="ddlFloor" ValidationGroup="VGUsers" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew" meta:resourcekey="rfFloor" Display="None"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblDirectManager" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblDirectManager"></asp:Label>
                        <asp:TextBox ID="txtDirectManager" runat="server"></asp:TextBox>
                        <asp:HiddenField ID="hfHostID" runat="server" />
                    </div>
                </div>
                <div class="space-sm"></div>

                <div class="row">
                    <div class="col-md-2">
                        <asp:Label ID="emptylabel1" runat="server" SkinID="empty-label"></asp:Label>
                        <asp:CheckBox ID="chkActive" runat="server" Checked="true" TabIndex="1" Text="<%$ Resources:Strings,Active %>" CssClass="Profiletitletxt" />
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="emptylabel" runat="server" SkinID="empty-label"></asp:Label>
                        <asp:CheckBox ID="chkAvailability" runat="server" Checked="True" TabIndex="1" meta:resourcekey="chkAvailability" CssClass="Profiletitletxt" />
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="Label3" runat="server" SkinID="empty-label"></asp:Label>
                        <asp:CheckBox ID="chkIsFocalPoint" runat="server" TabIndex="1" meta:resourcekey="chkIsFocalPoint" CssClass="Profiletitletxt" />
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblIsEvs" runat="server" SkinID="empty-label"></asp:Label>
                        <asp:CheckBox ID="chkIsEvs" runat="server" TabIndex="1" Text="<%$ Resources:Strings,IsEvs %>" CssClass="Profiletitletxt" />
                    </div>
                    <%--<div class="col-md-2">
                        <asp:Label ID="Label5" runat="server" SkinID="empty-label"></asp:Label>
                        <asp:CheckBox ID="chkExceedVisitLimitation" runat="server" TabIndex="1" meta:resourcekey="chkExceedVisitLimitation" CssClass="Profiletitletxt" />
                    </div>--%>
                </div>
                <asp:Panel ID="pnlAction" runat="server">
                    <div class="row">
                        <div class="col-md-4">
                            <asp:Button ID="btnSave" runat="server" SkinID="Save" ValidationGroup="VGUsers" Text="<%$ Resources:Strings,btnSave %>" />
                            <asp:Button ID="btnClear" SkinID="Refresh" runat="server" TabIndex="1" Text="<%$ Resources:Strings,btnClear %>" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <script type="text/javascript">
                function pageLoad() {
                    HostSearch();
                }

                $(document).ready(function () {
                    HostSearch();
                });
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
