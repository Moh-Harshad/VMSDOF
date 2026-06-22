<%@ Page Title="" Theme="SvTheme" Culture="auto" UICulture="auto" EnableViewState="true" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="WatchListDetails.aspx.vb" Inherits="Admin_WatchListDetails" %>

<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function Building_OnSelect() {
            var selectedVals = '';
            $.each($('#<%=ddlBuildings.ClientID%> input[type=checkbox]:checked'), function () {
                selectedVals += $("label[for='" + this.id + "']").html() + ",";
            });
            if (selectedVals == "") {

                $("#caption").html("--Please Select--");

            }
            else {
                $("#caption").html(selectedVals);
            }
        }

        function IsPermanent_OnChange() {
            var selectedVal = $('#<%=ddlIsPermanent.ClientID%> option:selected').attr('value');
            if (selectedVal == 0) {

                var datepicker = $find("<%= txtExpiryDate.ClientID %>");
                datepicker.set_enabled(true);
                datepicker.clear();

                var valEmail = $("[id*=rfExpiryDate]");
                ValidatorEnable(valEmail[0], true);

            }
            else {
                var datepicker = $find("<%= txtExpiryDate.ClientID %>");
                datepicker.set_enabled(false);
                datepicker.clear();

                var valEmail = $("[id*=rfExpiryDate]");
                ValidatorEnable(valEmail[0], false);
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    
    <asp:UpdatePanel ID="upBlackList" runat="server">
        <ContentTemplate>
            <div class="Svpanel watch-list-vistor" style="padding-top:20px;">
                <div class="close-icons-pos">
                    <a href="WatchListVisitors.aspx" title="<%=Resources.Strings.imgBack %>">
                        <img src="../Images/Icons/close.png" />
                    </a>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <fieldset class="fieldset">
                            <legend>
                                <asp:Label ID="lblDetails" runat="server" CssClass="SVlabel"  meta:resourcekey="lblBasicDetails" ></asp:Label>
                            </legend>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblNameEn"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtNameEn" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblNameAr"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtNameAr" runat="server"></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator ID="rfNameAr" ValidationGroup="WatchList" runat="server" meta:resourcekey="rfNameAr" Display="None" ControlToValidate="txtnamear"></asp:RequiredFieldValidator>--%>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblDocType" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblDocType"></asp:Label>
                                    </div>

                                    <%--<div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>--%>
                                    <asp:DropDownList ID="ddlDocType" runat="server" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                    <%--<asp:RequiredFieldValidator ID="rfDocType" ValidationGroup="WatchList" runat="server" meta:resourcekey="rfDocType" Display="None" ControlToValidate="ddlDocType" InitialValue="-1"></asp:RequiredFieldValidator>--%>
                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblDocNo" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblDocNo"></asp:Label>
                                    </div>

                                    <asp:TextBox ID="txtDocNo" runat="server"></asp:TextBox>
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblMobileNo" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblMobileNo"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtMobileNo" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblEmail" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblEmail"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="reEmail" runat="server" meta:resourcekey="reEmail" Display="None" ValidationGroup="WatchList" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNationality" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblNationality"></asp:Label>
                                    </div>
                                    <asp:DropDownList ID="ddlNationality" runat="server" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblCompany" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblCompany"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtCompany" runat="server"></asp:TextBox>
                                </div>

                            </div>

                            <div class="row">
                                <div class="col-md-6">
                                    <div>
                                        <asp:Label ID="lblAttachment" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblAttachment"></asp:Label>
                                    </div>
                                    <div class="input-group">

                                        <span class="input-group-btn"><span class="btn btn-primary btn-file">Browse&hellip;
                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileUpload" CompleteBackColor="blue" UploaderStyle="Traditional" ThrobberID="imgLoad"
                                        BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="AutoID"
                                        CssClass="" OnClientUploadStarted="uploadComplete" />
                                        </span></span>

                                        <input type="text" id="txtFileUpload" class="form-control" readonly />
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblComment" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblComment"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtComment" runat="server"></asp:TextBox>

                                </div>
                            </div>


                        </fieldset>
                        <div class="row">
                            <div class="col-md-12">
                                <asp:ValidationSummary ShowSummary="false" ValidationGroup="WatchList" runat="server" ID="val" ShowMessageBox="true" />
                                <asp:Button ID="btnSave" runat="server" meta:resourcekey="btnSave" ValidationGroup="WatchList" SkinID="Save" />
                                <asp:Button ID="btnClear" runat="server" meta:resourcekey="btnClear" SkinID="Clear" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <fieldset class="fieldset">
                            <legend>
                                <asp:Label ID="lblBuildingsAdd" runat="server" CssClass="SVlabel" meta:resourcekey="lblBuildings"></asp:Label>
                            </legend>

                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblGroup" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlCompanyGroup" runat="server" AutoPostBack="True" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfGroup" ValidationGroup="AddBuilding" runat="server" ErrorMessage="<%$ Resources:Strings,rfCompanyGroup %>" Display="None" ControlToValidate="ddlCompanyGroup" InitialValue="-1"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblBuildings" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblBuildings"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownCheckBoxes ID="ddlBuildings" runat="server" AddJQueryReference="false" UseButtons="False" UseSelectAllNode="true" AppendDataBoundItems="true" onchange="Building_OnSelect();">
                                    </asp:DropDownCheckBoxes>
                                </div>

                            </div>

                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblIsPermanent" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblIsPermanent"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlIsPermanent" runat="server" AppendDataBoundItems="True" onchange="IsPermanent_OnChange();">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfIsPermanent" ValidationGroup="AddBuilding" runat="server" meta:resourcekey="rfIsPermanent" Display="None" ControlToValidate="ddlIsPermanent" InitialValue="-1"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblExpiryDate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblExpiryDate"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <Telerik:RadDatePicker ID="txtExpiryDate" runat="server" TabIndex="1" MinDate="1900-01-01" Enabled="false"
                                        Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                        meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                        <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                            <SpecialDays>
                                                <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                                    <ItemStyle CssClass="rcToday" />
                                                </Telerik:RadCalendarDay>
                                            </SpecialDays>
                                        </Calendar>
                                        <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                        </DateInput><DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass=""></DatePopupButton>
                                    </Telerik:RadDatePicker>
                                    <asp:RequiredFieldValidator ID="rfExpiryDate" runat="server" meta:resourcekey="rfExpiryDate"
                                        CssClass="mandatory" ControlToValidate="txtExpiryDate" Display="None" ValidationGroup="AddBuilding"
                                        Enabled="false"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="pull-left">
                                        <asp:Label ID="lblIsActive" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblIsActive"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlIsActive" runat="server" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfIsActive" ValidationGroup="AddBuilding" runat="server" meta:resourcekey="rfIsActive" Display="None" ControlToValidate="ddlIsActive" InitialValue="-1"></asp:RequiredFieldValidator>
                                </div>
                                <br />

                                <div class="col-md-6 btn-test-15">
                                    <asp:ValidationSummary ShowSummary="false" ValidationGroup="AddBuilding" runat="server" ID="ValidationSummary1" ShowMessageBox="true" />
                                    <asp:Button ID="btnAddBuilding" runat="server" meta:resourcekey="btnSave" ValidationGroup="AddBuilding" SkinID="Save" />
                                </div>
                                <%--<div class="col-md-1" style="padding-top: 32px; padding-left: 0px;">
                                    <asp:Image ID="imgLoad" runat="server" ImageUrl="~/Images/loading.gif" Width="30" />
                                </div>--%>
                            </div>

                            <div class="row">
                                <div class="col-md-12">
                                    <div class="table-responsive coloricon visit-table-block">
                                        <asp:GridView ID="gvBuildings" runat="server" Width="100%" AutoGenerateColumns="false" AllowPaging="true" PageSize="5" AllowSorting="false">
                                            <Columns>
                                                <asp:BoundField HeaderText="<%$Resources:Strings, Groups %>" DataField="GroupName" />
                                                <asp:BoundField HeaderText="<%$Resources:Strings, Building %>"   DataField="BuildingName" />
                                                <asp:TemplateField HeaderText="<%$Resources:Strings, Active %>" >
                                                    <ItemTemplate>
                                                        <%#IIf(Eval("IsActive") = 1, "Yes", "No") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField  HeaderText="<%$Resources:Strings, IsPermanent %>" >
                                                    <ItemTemplate>
                                                        <%#IIf(Eval("IsPermanent") = 1, "Yes", "No") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField   DataField="ExpiryDate" HeaderText="<%$Resources:Strings, ExpiryDate %>" DataFormatString="{0:dd/MM/yyyy}" />
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnUpd" runat="server" CausesValidation="False" TabIndex="1"
                                                            ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/Edit.png" CssClass="Imagebtn"
                                                            ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("RecID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="False" TabIndex="1"
                                                            ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/deleten.png" CssClass="Imagebtn"
                                                            ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("BuildingID") %>' />
                                                        <asp:HiddenField ID="hfGroupID" runat="server" Value='<%#Eval("GroupID") %>' />
                                                        <asp:HiddenField ID="hfBuildingID" runat="server" Value='<%#Eval("BuildingID") %>' />
                                                        <asp:HiddenField ID="hfRecID" runat="server" Value='<%#Eval("RecID") %>' />
                                                        <asp:HiddenField ID="hfRowIndex" runat="server" Value='<%#Eval("RowIndex") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>
                        </fieldset>

                    </div>
                </div>

            </div>

            <script type="text/javascript">

                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (evt, args) {
                    ShowExpiryDate();
                });

                function ShowExpiryDate() {
                    var selectedVal = $('#<%=ddlIsPermanent.ClientID%> option:selected').attr('value');
                    if (selectedVal == 0) {
                        var datepicker = $find("<%= txtExpiryDate.ClientID %>");
                        datepicker.set_enabled(true);

                        var valEmail = $("[id*=rfExpiryDate]");
                        ValidatorEnable(valEmail[0], true);
                    }

                }

               
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

