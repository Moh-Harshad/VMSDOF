<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false"
    CodeFile="AddBuildings.aspx.vb" Inherits="Admin_AddBuildings" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .reToolCell {
            display: none;
        }

        .reToolZone {
            display: none;
        }

        .Default.RadEditor {
            background-color: white !important;
            border: 0px !important;
        }

        .ui-TelericRadEditor {
            border: 0px solid #ffffff !important;
        }
    </style>

    <script type="text/javascript">
        function Wifi_OnChange(obj) {

            $("#<%= txtWifi.ClientID %>").val(" ");

            if (obj.checked) {
                $("#divWifi").show();

                var valWifi = $("[id*=rfWifi]");
                ValidatorEnable(valWifi[0], true);
            }

            else {
                $("#divWifi").hide();
                var valWifi = $("[id*=rfWifi]");
                ValidatorEnable(valWifi[0], false);
            }


        }

        function Vip_OnChange(obj) {
            var txtVipParkingEmail = $("#<%= txtVipParkingEmail.ClientID %>");
            txtVipParkingEmail.val("");

            if (obj.checked) {
                txtVipParkingEmail.prop("disabled", false);

                var valEmail = $("[id*=rfVipParkingEmail]");
                ValidatorEnable(valEmail[0], true);
            }

            else {
                txtVipParkingEmail.prop("disabled", true);
                var valEmail = $("[id*=rfVipParkingEmail]");
                ValidatorEnable(valEmail[0], false);
            }


        }

        function Ceo_OnChange(obj) {
            var txtCeoParkingEmail = $("#<%= txtCeoParkingEmail.ClientID %>");
            txtCeoParkingEmail.val("");

            if (obj.checked) {
                txtCeoParkingEmail.prop("disabled", false);

                var valEmail = $("[id*=rfCeoParkingEmail]");
                ValidatorEnable(valEmail[0], true);
            }

            else {
                txtCeoParkingEmail.prop("disabled", true);
                var valEmail = $("[id*=rfCeoParkingEmail]");
                ValidatorEnable(valEmail[0], false);
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    
    <asp:UpdatePanel ID="upBuilding" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="valSunRole" runat="server" ValidationGroup="SaveBuilding" ShowMessageBox="True" ShowSummary="False" />

            <div class="Svpanel addbuildingspages"     style="padding-top: 20px;">
                <div class="close-icons-pos">
                    <asp:HyperLink ID="lnkBack" runat="server" CausesValidation="False" NavigateUrl="~/Admin/DefineBuildings.aspx">
                        <asp:Image ID="imgBack" runat="server" ToolTip="<%$ Resources:Strings,imgBack %>"
                            ImageAlign="AbsMiddle" ImageUrl="../Images/Icons/close.png" CssClass="Hyperlink"
                            onmouseover="this.src='../Images/Icons/close1.png'" onmouseout="this.src='../Images/Icons/close.png'" />
                    </asp:HyperLink>
                 </div>
                <div class="row">
                    <div class="col-md-12">
                        <fieldset class="fieldset">
                            <legend>
                                <asp:Label ID="lblBuilding" runat="server" CssClass="SVlabel" Text="<%$ Resources:Strings,BuildingDetails %>"></asp:Label>
                            </legend>

                            <div class="row">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblGroupName" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,Groups %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="true">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfCompanyGroup" runat="server" ControlToValidate="ddlCompanyGroup"
                                        ValidationGroup="SaveBuilding" InitialValue="-1" SetFocusOnError="true" CssClass="ValidationNew"
                                        ErrorMessage="<%$ Resources:Strings,rfCompanyGroup %>" Display="None"></asp:RequiredFieldValidator>

                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,EnglishName %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtNameEn" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfNameEn" runat="server" ControlToValidate="txtNameEn" SetFocusOnError="true"
                                        ValidationGroup="SaveBuilding" ErrorMessage="<%$ Resources:Strings,rfEnglishName %>" Display="None"></asp:RequiredFieldValidator>

                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,ArabicName %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtNameAr" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfNameAr" runat="server" ControlToValidate="txtNameAr" SetFocusOnError="true"
                                        ValidationGroup="SaveBuilding" ErrorMessage="<%$ Resources:Strings,rfArabicName %>" Display="None"></asp:RequiredFieldValidator>

                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNotificationTemplate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblNotificationTemplate"></asp:Label>
                                    </div>
                                    <asp:DropDownCheckBoxes ID="ddlNotificationTemplate" runat="server" AddJQueryReference="false" UseButtons="False" UseSelectAllNode="false" AppendDataBoundItems="true" onchange="onTemplateChange();">
                                    </asp:DropDownCheckBoxes>

                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblMapUrl" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblMapUrl"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtMapUrl" runat="server"></asp:TextBox>
                                    <%--<asp:RegularExpressionValidator ID="reMapUrl" runat="server" ControlToValidate="txtMapUrl" Display="None" SetFocusOnError="True" ValidationExpression="http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&amp;=]*)?" ValidationGroup="SaveBuilding" ErrorMessage="Invalid Expression for Map Url"></asp:RegularExpressionValidator>--%>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblLat" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblLat"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtLat" runat="server"></asp:TextBox>
                                    <asp:CompareValidator ID="cvLat" runat="server" ControlToValidate="txtLat" Display="None" SetFocusOnError="True" Type="Double" ValidationGroup="SaveBuilding" ErrorMessage="Check the value"></asp:CompareValidator>

                                </div>

                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblLong" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblLong"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtLong" runat="server"></asp:TextBox>
                                    <asp:CompareValidator ID="cvLong" runat="server" ControlToValidate="txtLong" Display="None" SetFocusOnError="True" Type="Double" ValidationGroup="SaveBuilding" ErrorMessage="Check the value"></asp:CompareValidator>
                                </div>

                            </div>
                            <asp:Panel ID="pnlMap" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblMaxVisitors" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblMaxVisitors"></asp:Label>
                                        </div>
                                        <asp:TextBox ID="txtMaxVisitors" runat="server"></asp:TextBox>
                                        <asp:CompareValidator ID="cvMaxVisitors" runat="server" ControlToValidate="txtMaxVisitors" Display="None" SetFocusOnError="True" ValidationGroup="SaveBuilding" ErrorMessage="Wrong value, Max Visitors" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblMaxVisitRequest" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblMaxVisitRequest"></asp:Label>
                                        </div>
                                        <asp:TextBox ID="txtMaxVisitRequest" runat="server"></asp:TextBox>
                                        <asp:CompareValidator ID="cvMaxVisitRequest" runat="server" ControlToValidate="txtMaxVisitRequest" Display="None" SetFocusOnError="True" ValidationGroup="SaveBuilding" ErrorMessage="Wrong value, Max Visit Request" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblMaxVisitorByRequest" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblMaxVisitorByRequest"></asp:Label>
                                        </div>
                                        <asp:TextBox ID="txtMaxVisitorByRequest" runat="server"></asp:TextBox>
                                        <asp:CompareValidator ID="cvMaxVisitorByRequest" runat="server" ControlToValidate="txtMaxVisitorByRequest" Display="None" SetFocusOnError="True" ValidationGroup="SaveBuilding" ErrorMessage="Wrong calue, Max Visitors By Request" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblAddress" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblAddress"></asp:Label>
                                        </div>
                                        <Telerik:RadEditor ID="txtAddress" runat="server" RenderMode="Lightweight" Height="50px">
                                            <Content>
                                            </Content>

                                        </Telerik:RadEditor>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblAccessControlServiceURL" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblAccessControlServiceURL"></asp:Label>
                                        </div>
                                        <asp:TextBox ID="txtAccessControlServiceURL" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblCompanyURL" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblCompanyURL"></asp:Label>
                                        </div>
                                        <asp:TextBox ID="txtCompanyURL" runat="server"></asp:TextBox>

                                    </div>

                                </div>
                            </asp:Panel>
                            <br />
                            <div class="row">

                                <div class="col-md-2">
                                    <asp:CheckBox ID="chkActive" Text="<%$ Resources:Strings,Active %>" runat="server" Checked="True" CssClass="Profiletitletxt" />
                                </div>
                                <div class="col-md-2">
                                    <asp:CheckBox ID="chkPrint" Text="<%$ Resources:Strings,PrintVisitorCard %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                                <div class="col-md-2">
                                    <asp:CheckBox ID="chkCheckOut" Text="<%$ Resources:Strings,DashboardCheckOut %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                                <div class="col-md-2">
                                    <asp:CheckBox ID="chkAccessCards" Text="<%$ Resources:Strings,UseBuildingAccessCards %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2">
                                    <asp:CheckBox ID="chkAccessControl" Text="<%$ Resources:Strings,AccessControlIntegration %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                                <div class="col-md-2" style="display:none;">
                                    <asp:CheckBox ID="chkWifi" Text="<%$ Resources:Strings,WifiIntegration %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                                <div class="col-md-2" style="display:none;">
                                    <asp:CheckBox ID="chkRBS" Text="<%$ Resources:Strings,RbsIntegration %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                                <div class="col-md-2" style="display:none;">
                                    <asp:CheckBox ID="chkMoi" Text="<%$ Resources:Strings,MoiIntegration %>" runat="server" CssClass="Profiletitletxt" />
                                </div>
                            </div>
                            <asp:Panel ID="pnlPolicy" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col-md-2">
                                        <asp:CheckBox ID="chkNormalVisit" Text="Normal Visit Policy" runat="server" Checked="True" CssClass="Profiletitletxt" />
                                    </div>
                                    <div class="col-md-2">
                                        <asp:CheckBox ID="chkVipVisit"  Text="<%$ Resources:Strings,VIPVisitPolicy %>" runat="server" CssClass="Profiletitletxt" />
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="row" id="divWifi" style="display: none;">

                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblWifi" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblWifi"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtWifi" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfWifi" runat="server" ErrorMessage="Insert WiFi API Service"
                                        CssClass="mandatory" ControlToValidate="txtWifi" Display="None" ValidationGroup="SaveBuilding"
                                        Enabled="false"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </fieldset>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <fieldset class="fieldset">
                            <legend>
                                <asp:Label ID="lblVip" runat="server" CssClass="SVlabel" Text="<%$ Resources:Strings,VIPSettings %>" ></asp:Label>
                            </legend>

                            <div class="row">
                                <asp:Panel ID="pnlEvs" runat="server" Visible="false">
                                    <div class="col-md-2" style="padding-top: 30px;">

                                        <asp:CheckBox ID="chkIsEvs" Text="<%$ Resources:Strings,EVSVisitType %>"  runat="server" CssClass="Profiletitletxt" />
                                    </div>
                                </asp:Panel>
                                <div class="col-md-2" style="padding-top: 30px;">

                                    <asp:CheckBox ID="chkVipParking" Text="<%$ Resources:Strings,VIPParking %>" runat="server" CssClass="Profiletitletxt" onclick="Vip_OnChange(this)" />
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVipParkingEmail" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,VIPParkingEmail %>" ></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtVipParkingEmail" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfVipParkingEmail" runat="server" ErrorMessage="Insert Vip parking email"
                                        CssClass="mandatory" ControlToValidate="txtVipParkingEmail" Display="None" ValidationGroup="SaveBuilding"
                                        Enabled="false"></asp:RequiredFieldValidator>
                                    <%--<asp:RegularExpressionValidator ID="reVipParkingEmail" runat="server" ErrorMessage="Wrong format in Vip parking email" Display="None" ValidationGroup="SaveBuilding" ControlToValidate="txtVipParkingEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>--%>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblControlCenter" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,ControlCenterEmail %>" ></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtControlCenter" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row">
                                <asp:Panel ID="pnlvs" runat="server" Visible="false">
                                    <div class="col-md-2" style="padding-top: 30px;">
                                        <asp:CheckBox ID="chkIsVs"  Text="<%$ Resources:Strings,VSVisitType %>" runat="server" CssClass="Profiletitletxt" />
                                    </div>
                                </asp:Panel>
                                <div class="col-md-2" style="padding-top: 30px;">

                                    <asp:CheckBox ID="chkCeoParking" Text="<%$ Resources:Strings,CEO-VIPParking %>"  runat="server" CssClass="Profiletitletxt" onclick="Ceo_OnChange(this)" />
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblCeoParkingEmail" runat="server" CssClass="Profiletitletxt"  Text="<%$ Resources:Strings,CEO-ParkingEmail %>"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtCeoParkingEmail" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfCeoParkingEmail" runat="server" ErrorMessage="Insert CEO parking email"
                                        CssClass="mandatory" ControlToValidate="txtCeoParkingEmail" Display="None" ValidationGroup="SaveBuilding"
                                        Enabled="false"></asp:RequiredFieldValidator>
                                    <%--<asp:RegularExpressionValidator ID="reCeoParkingEmail" runat="server" ErrorMessage="Wrong format in CEO parking email" Display="None" ValidationGroup="SaveBuilding" ControlToValidate="txtCeoParkingEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>--%>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblSecurityEmail" runat="server" CssClass="Profiletitletxt"  Text="<%$ Resources:Strings,SecurityEmail %>"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtSecurityEmail" runat="server"></asp:TextBox>
                                 </div>
                            </div>


                        </fieldset>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <fieldset class="fieldset">
                            <legend>
                                <asp:Label ID="lblFile" runat="server" CssClass="SVlabel"  Text="<%$ Resources:Strings,Attachments %>"></asp:Label>
                            </legend>

                            <div class="row">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblDressCode" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,DressCode %>" ></asp:Label>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="input-group">
                                        <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileUpload" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadStarted="uploadComplete" />
                                        </span></span>
                                        <input type="text" id="txtFileUpload" class="form-control" readonly />
                                    </div>

                                </div>



                                <div class="col-md-1">

                                    <br />
                                    <br />
                                    <asp:HyperLink ID="hlDressCode" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /> </asp:HyperLink>
                                </div>

                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblHeaderImage" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,HeaderImage %>" ></asp:Label>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="input-group">
                                        <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileHeaderImage" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="HeaderImageuploadComplete" />
                                        </span></span>
                                        <input type="text" id="txtFileHeaderImage" class="form-control" readonly />
                                    </div>

                                </div>
                                <div class="col-md-1">
                                    <br />
                                    <br />
                                    <asp:HyperLink ID="HLHeaderImage" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /></asp:HyperLink>
                                </div>

                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblFooterImage" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,FooterImage %>"></asp:Label>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="input-group">
                                        <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileFooterImage" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="FooterImageuploadComplete" />
                                        </span></span>
                                        <input type="text" id="txtFooterImage" class="form-control" readonly />
                                    </div>

                                </div>
                                <div class="col-md-1">
                                    <br />
                                    <br />
                                    <asp:HyperLink ID="HLFooterImage" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /></asp:HyperLink>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblGoogleImage" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,GoogleImage %>"></asp:Label>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="input-group">
                                        <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileGoogleImage" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="FileGoogleImageuploadComplete" />
                                        </span></span>
                                        <input type="text" id="txtGoogleImage" class="form-control" readonly />
                                    </div>

                                </div>
                                <div class="col-md-1">
                                    <br />
                                    <br />
                                    <asp:HyperLink ID="HLGoogleImage" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /></asp:HyperLink>
                                </div>

                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblBulidingLogo" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,BuildingLogo %>" ></asp:Label>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="input-group">
                                        <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileBulidingLogo" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="BulidingLogouploadComplete" />
                                        </span></span>
                                        <input type="text" id="txtBulidingLogo" class="form-control" readonly />
                                    </div>

                                </div>
                                <div class="col-md-1">
                                    <br />
                                    <br />
                                    <asp:HyperLink ID="HLBulidingLogo" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /></asp:HyperLink>
                                </div>
                                <asp:Panel ID="pnlWalletLogo" runat="server" Visible="false">
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblWalletLogo" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,WalletLogo %>"   ></asp:Label>
                                        </div>
                                        <br />
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileWalletLogo" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="WalletLogouploadComplete" />
                                            </span></span>
                                            <input type="text" id="txtWalletLogo" class="form-control" readonly />
                                        </div>

                                    </div>

                                    <div class="col-md-1">
                                        <br />
                                        <br />
                                        <asp:HyperLink ID="HLWalletLogo" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /></asp:HyperLink>
                                    </div>
                                </asp:Panel>
                            </div>
                            <asp:Panel ID="pnlWalletLock" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="pull-left">
                                            <asp:Label ID="lblWalletLockScreen" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,WalletLockScreen %>"></asp:Label>
                                        </div>
                                        <br />
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileWalletLockScreen" CompleteBackColor="blue" UploaderStyle="Traditional"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="WalletLockScreenComplete" />
                                            </span></span>
                                            <input type="text" id="txtWalletLockScreen" class="form-control" readonly />
                                        </div>

                                    </div>
                                    <div class="col-md-1">
                                        <br />
                                        <br />
                                        <asp:HyperLink ID="hlWalletLockScreen" runat="server" Target="_blank"><asp:Literal runat="server" Text="<%$Resources:Strings, Download%>" /></asp:HyperLink>
                                    </div>
                                </div>
                            </asp:Panel>
                        </fieldset>
                    </div>
                </div>

                <div class="space clear"></div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Button ID="btnSave" runat="server" ValidationGroup="SaveBuilding" SkinID="Save" Text="<%$ Resources:Strings,btnSave %>" />
                        <asp:Button ID="btnClear" TabIndex="1" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />

                    </div>
                </div>
            </div>
            <script>
                function WifiChange() {
                    var obj = $("#<%=chkWifi.ClientID%>").is(':checked');
                    if (obj) {
                        $("#divWifi").show();

                        var valWifi = $("[id*=rfWifi]");
                        ValidatorEnable(valWifi[0], true);
                    }

                    else {
                        $("#divWifi").hide();
                        var valWifi = $("[id*=rfWifi]");
                        ValidatorEnable(valWifi[0], false);
                    }


                }
                function uploadComplete(sender, args) {

                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("DocUploadFileTypes") %>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtFileUpload").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtFileUpload").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileUpload.ClientID %> input[type=hidden]").val();
                    $("#txtFileUpload").val(x);
                    return true;
                }

                function onTemplateChange() {

                    var selectedVals = '';
                    $.each($('#<%=ddlNotificationTemplate.ClientID%> input[type=checkbox]:checked'), function () {
                        selectedVals += $("label[for='" + this.id + "']").html() + ",";
                    });
                    if (selectedVals == "") {

                        $("#caption").html("--Please Select--");

                    }
                    else {
                        $("#caption").html(selectedVals);
                    }
                }

                function pageLoad() {
                    onTemplateChange();
                    //WifiChange();
                }


                function HeaderImageuploadComplete(sender, args) {

                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("PhotoFileTypes")%>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt.toLowerCase() == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtFileHeaderImage").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtFileHeaderImage").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileHeaderImage.ClientID%> input[type=hidden]").val();
                    $("#txtFileHeaderImage").val(x);
                    return true;
                }

                function FooterImageuploadComplete(sender, args) {
                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("PhotoFileTypes")%>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt.toLowerCase() == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtFooterImage").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtFooterImage").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileFooterImage.ClientID%> input[type=hidden]").val();
                    $("#txtFooterImage").val(x);
                    return true;
                }

                function FileGoogleImageuploadComplete(sender, args) {
                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("PhotoFileTypes")%>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt.toLowerCase() == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtGoogleImage").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtGoogleImage").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileGoogleImage.ClientID%> input[type=hidden]").val();
                    $("#txtGoogleImage").val(x);
                    return true;
                }


                function BulidingLogouploadComplete(sender, args) {
                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("PhotoFileTypes")%>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt.toLowerCase() == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtBulidingLogo").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtBulidingLogo").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileBulidingLogo.ClientID%> input[type=hidden]").val();
                    $("#txtBulidingLogo").val(x);
                    return true;
                }

                function WalletLogouploadComplete(sender, args) {
                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("PhotoFileTypes")%>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt.toLowerCase() == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtWalletLogo").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtWalletLogo").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileWalletLogo.ClientID%> input[type=hidden]").val();
                    $("#txtWalletLogo").val(x);
                    return true;
                }

                function WalletLockScreenComplete(sender, args) {
                    var AllowExtensions = '<%=ConfigurationManager.AppSettings("PhotoFileTypes")%>';
                    var AllowSize = '<%=ConfigurationManager.AppSettings("DocUploadSize") %>';

                    var UploadedFileName = args.get_fileName();
                    var UploadedFileSize = args.get_length();

                    var arrExtension = AllowExtensions.split(",");
                    var Status = 0;
                    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

                    for (var i = 0; i < arrExtension.length; i++) {
                        // Trim the excess whitespace.
                        arrExtension[i] = arrExtension[i].replace(/^\s*/, "").replace(/\s*$/, "");
                        if (FileExt.toLowerCase() == arrExtension[i]) {
                            Status = 1;
                        }
                    }

                    if (Status == 0) {
                        $("#txtWalletLockScreen").val("");
                        ShowMessage("Invalid File Type", "error");
                        return false;
                    }

                    if (UploadedFileSize > AllowSize) {
                        $("#txtWalletLockScreen").val("");
                        ShowMessage("Invalid File Size", "error");
                        return false;
                    }
                    var x = $("#<%=FileWalletLockScreen.ClientID%> input[type=hidden]").val();
                    $("#txtWalletLockScreen").val(x);
                    return true;
                }


            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

