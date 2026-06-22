<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="VisitRequestNew.aspx.vb" Inherits="VIP_VisitRequestNew" Theme="SvTheme" Culture="auto" UICulture="auto" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/VisitHeader.ascx" TagName="VisitHeader" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/VisitTrans.ascx" TagName="VisitTrans" TagPrefix="uc1" %>
<%@ Import Namespace="SmartV.UTILITIES" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../assets/css/easyWizard.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">

        function IsNumber(evt) {

            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }

            var txtGuestTotal = $("#<%=txtGuestTotal.ClientID %>").val().length;
            if (txtGuestTotal >= 2) {
                return false;
            }
            return true;
        }

        function VisitStepDone() {
            $("#divVisit").removeClass();
            $("#divVisit").addClass("step-number step-1 done");
        }

        function VisitorStepDone() {
            $("#divVisitor").removeClass();
            $("#divVisitor").addClass("step-number step-2 done");

        }

        function VehicleStepDone() {
            $("#divVehicle").removeClass();
            $("#divVehicle").addClass("step-number step-3 done");
        }

        function VisitStepDoing() {
            $("#divVisit").removeClass();
            $("#divVisit").addClass("step-number step-1 doing");
        }

        function VisitorStepDoing() {
            $("#divVisitor").removeClass();
            $("#divVisitor").addClass("step-number step-2 doing");
        }


        function VehicleStepDoing() {
            $("#divVehicle").removeClass();
            $("#divVehicle").addClass("step-number step-3 doing");
        }

        function VisitStepNormal() {
            $("#divVisit").removeClass();
            $("#divVisit").addClass("step-number step-1");
        }

        function VisitorStepNormal() {
            $("#divVisitor").removeClass();
            $("#divVisitor").addClass("step-number step-2");
        }

        function VehicleStepNormal() {
            $("#divVehicle").removeClass();
            $("#divVehicle").addClass("step-number step-3");
        }

        function VisitClick() {
            $("#hfVipTab").val("1");
            var VisitCount = $("#hfVisit").val();
            if (VisitCount.indexOf(',') === 1) {
                VisitCount = VisitCount.split(',')[0];
            }
            if (VisitCount > 0) {

                var VisitorCount = $("#hfVisitorCount").val();
                if (VisitorCount == 0) {
                    VisitorStepNormal();
                }
                else {
                    VisitorStepDone();
                }

                var VehicleCount = $("#hfVehicleCount").val();
                if (VehicleCount == 0) {
                    VehicleStepNormal();
                }
                else {
                    VehicleStepDone();
                }
            }
        }

        function VisitorClick() {
            var VisitCount = $("#hfVisit").val();
            if (VisitCount.indexOf(',') === 1) {
                VisitCount = VisitCount.split(',')[0];
            }
            if (VisitCount > 0) {
                $("#hfVipTab").val("2");
                var VisitorCount = $("#hfVisitorCount").val();
                if (VisitorCount.indexOf(',') === 1) {
                    VisitorCount = VisitorCount.split(',')[0];
                }
                if (VisitorCount == 0) {
                    VisitorStepDoing();
                }
                else {
                    VisitorStepDone();
                }

                var VehicleCount = $("#hfVehicleCount").val();
                if (VehicleCount.indexOf(',') === 1) {
                    VehicleCount = VehicleCount.split(',')[0];
                }
                if (VehicleCount == 0) {
                    VehicleStepNormal();
                }
                else {
                    VehicleStepDone();
                }
            }
        }
        function VehicleClick() {

            var VisitCount = $("#hfVisit").val();
            if (VisitCount.indexOf(',') === 1) {
                VisitCount = VisitCount.split(',')[0];
            }
            if (VisitCount > 0) {
                $("#hfVipTab").val("3");
                var VehicleCount = $("#hfVehicleCount").val();
                if (VehicleCount.indexOf(',') === 1) {
                    VehicleCount = VehicleCount.split(',')[0];
                }
                if (VehicleCount == 0) {
                    VehicleStepDoing();
                }
                else {
                    VehicleStepDone();
                }

                var VisitorCount = $("#hfVisitorCount").val();
                if (VisitorCount.indexOf(',') === 1) {
                    VisitorCount = VisitorCount.split(',')[0];
                }
                if (VisitorCount == 0) {
                    VisitorStepNormal();
                }
                else {
                    VisitorStepDone();
                }
            }
        }


        function TimeDiff(StartDate) {

            var visitTime = parseInt(<%=SessionVariables.setupApp.DefaultVisitTime%>);
            var VistHours = 0;
            var VisitMinutes = 0;
            if (visitTime > 60) {
                VistHours = Math.floor(visitTime / 60);
                VisitMinutes = visitTime % 60;
            }
            else {
                VisitMinutes = visitTime;
            }
            var time = $(StartDate).val().split(" ")[0];
            var mode = $(StartDate).val().split(" ")[1];
            var hour = time.split(":")[0];
            var min = time.split(":")[1]

            var NewHours = parseInt(hour) + parseInt(VistHours);
            var NewMinutes = parseInt(min) + parseInt(VisitMinutes);
            if (NewMinutes >= 60) {
                NewHours = NewHours + (Math.floor(NewMinutes / 60));
                NewMinutes = NewMinutes % 60
            }
            if (NewMinutes == 0) {
                NewMinutes = "00";
            }
            if (NewHours > 12) {
                $('#<%=txtTimeTo.ClientID %>').val("0" + (NewHours - 12).toString() + ":" + NewMinutes.toString() + " PM");
            }
            else if (NewHours == 12) {
                $('#<%=txtTimeTo.ClientID %>').val(NewHours.toString() + ":" + NewMinutes.toString() + " PM");
            }
            else {

                if (NewHours < 10) {
                    $('#<%=txtTimeTo.ClientID %>').val("0" + NewHours.toString() + ":" + NewMinutes.toString() + " " + mode);
                }
                else {
                    $('#<%=txtTimeTo.ClientID %>').val(NewHours.toString() + ":" + NewMinutes.toString() + " " + mode);
                }

            }


        }

        function compareTime(sender, args) {

            var mode1 = $("#<%=txtTimeFrom.ClientID%>").val().split(" ")[1];
            var mode2 = $("#<%=txtTimeTo.ClientID %>").val().split(" ")[1];
            var visitTime = $("#<%=txtTimeFrom.ClientID%>").val().split(" ")[0];
            var leaveTime = $("#<%=txtTimeTo.ClientID %>").val().split(" ")[0];

            if (mode1 == "PM") {
                var hour = visitTime.split(":")[0];
                if (hour == "12") {
                    visitTime = (parseInt(visitTime.split(":")[0])) + ":" + visitTime.split(":")[1]
                }
                else {
                    visitTime = (parseInt(visitTime.split(":")[0]) + 12) + ":" + visitTime.split(":")[1]
                }

            }
            if (mode2 == "PM") {
                var hour = leaveTime.split(":")[0];
                if (hour == "12") {
                    leaveTime = (parseInt(leaveTime.split(":")[0])) + ":" + leaveTime.split(":")[1]
                }
                else {
                    leaveTime = (parseInt(leaveTime.split(":")[0]) + 12) + ":" + leaveTime.split(":")[1]
                }

            }
            //new Date(year, month, day, hours, minutes, seconds, milliseconds)
            var starttime = new Date(0, 0, 0, visitTime.split(":")[0], visitTime.split(":")[1]);
            var endtime = new Date(0, 0, 0, leaveTime.split(":")[0], leaveTime.split(":")[1]);
            if (endtime >= starttime) {
                args.IsValid = true;


            }
            else {
                args.IsValid = false;

            }


        }



        function SetVisitTime() {
            VisitTime = '<%=SessionVariables.setupApp.StartVisitTime%>';

            $("#<%=txtTimeFrom.ClientID %>").timepicker({

                "step": $("#<%=SessionVariables.setupApp.DefaultVisitInterval%>").val(),
                "minTime": VisitTime,
                "maxTime": '<%=SessionVariables.setupApp.EndVisitTime%>',
                'timeFormat': 'h:i A'
            });

            $("#<%=txtTimeTo.ClientID %>").timepicker({
                "step": '<%=SessionVariables.setupApp.DefaultVisitInterval%>',
                "minTime": VisitTime,
                "maxTime": '<%=SessionVariables.setupApp.EndVisitTime%>',
                'timeFormat': 'h:i A'
            });
        }

        function VipActiveTab() {

            $("#liVisit").removeClass();
            $("#divTabVisit").removeClass();

            $("#liVisitors").removeClass();
            $("#divTabVisitors").removeClass();

            $("#liVehicle").removeClass();
            $("#divTabVehicle").removeClass();

            var ActiveTab = $("#hfVipTab").val();
            if (ActiveTab.indexOf(',') === 1) {
                ActiveTab = ActiveTab.split(',')[0];
            }
            if (ActiveTab == 1) {
                $("#liVisit").addClass("active");
                $("#divTabVisit").addClass("tab-pane fade active in");

                $("#divTabVisitors").addClass("tab-pane fade");
                $("#divTabVehicle").addClass("tab-pane fade");
            }
            else if (ActiveTab == 2) {
                $("#liVisitors").addClass("active");
                $("#divTabVisitors").addClass("tab-pane fade active in");

                $("#divTabVisit").addClass("tab-pane fade");
                $("#divTabVehicle").addClass("tab-pane fade");
            }
            else if (ActiveTab == 3) {
                $("#liVehicle").addClass("active");
                $("#divTabVehicle").addClass("tab-pane fade active in");

                $("#divTabVisit").addClass("tab-pane fade");
                $("#divTabVisitors").addClass("tab-pane fade");
            }
            else {
                $("#liVisit").addClass("active");
                $("#divTabVisit").addClass("tab-pane fade active in");

                $("#divTabVisitors").addClass("tab-pane fade");
                $("#divTabVehicle").addClass("tab-pane fade");
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <script type="text/javascript">
                $(document).ready(function () {

                    VipActiveTab();

                    var VisitCount = $("#hfVisit").val();
                    if (VisitCount.indexOf(',') === 1) {
                        VisitCount = VisitCount.split(',')[0];
                    }
                    if (VisitCount == 0) {
                        VisitStepDoing();
                    }
                    else {
                        VisitStepDone();
                        $("#aNewVisitors").attr("data-toggle", "tab");
                        $("#aVehicle").attr("data-toggle", "tab");
                    }

                    var VisitorCount = $("#hfVisitorCount").val();
                    if (VisitorCount.indexOf(',') === 1) {
                        VisitorCount = VisitorCount.split(',')[0];
                    }
                    if (VisitorCount == 0) {
                        var ActiveTab = $("#hfVipTab").val();
                        if (ActiveTab == 2) {
                            VisitorStepDoing();
                        }
                        else {
                            VisitorStepNormal();
                        }
                    }
                    else {
                        VisitorStepDone();
                    }

                    var VehicleCount = $("#hfVehicleCount").val();
                    if (VehicleCount.indexOf(',') === 1) {
                        VehicleCount = VehicleCount.split(',')[0];
                    }
                    if (VehicleCount == 0) {
                        var ActiveTab = $("#hfVipTab").val();
                        if (ActiveTab == 3) {
                            VehicleStepDoing();
                        }
                        else {
                            VehicleStepNormal();
                        }
                    }
                    else {
                        VehicleStepDone();
                    }
                });


                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (evt, args) {
                    VipActiveTab();

                    var VisitCount = $("#hfVisit").val();
                    if (VisitCount.indexOf(',') === 1) {
                        VisitCount = VisitCount.split(',')[0];
                    }
                    if (VisitCount == 0) {
                        VisitStepDoing();
                    }
                    else {
                        VisitStepDone();
                        $("#aNewVisitors").attr("data-toggle", "tab");
                        $("#aVehicle").attr("data-toggle", "tab");
                    }

                    var VisitorCount = $("#hfVisitorCount").val();
                    if (VisitorCount.indexOf(',') === 1) {
                        VisitorCount = VisitorCount.split(',')[0];
                    }
                    if (VisitorCount == 0) {
                        var ActiveTab = $("#hfVipTab").val();
                        if (ActiveTab == 2) {
                            VisitorStepDoing();
                        }
                        else {
                            VisitorStepNormal();
                        }
                    }
                    else {
                        VisitorStepDone();
                    }

                    var VehicleCount = $("#hfVehicleCount").val();
                    if (VehicleCount.indexOf(',') === 1) {
                        VehicleCount = VehicleCount.split(',')[0];
                    }
                    if (VehicleCount == 0) {
                        var ActiveTab = $("#hfVipTab").val();
                        if (ActiveTab == 3) {
                            VehicleStepDoing();
                        }
                        else {
                            VehicleStepNormal();
                        }
                    }
                    else {
                        VehicleStepDone();
                    }


                });

            </script>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true"
                ShowSummary="false" ValidationGroup="SaveVisit" />
            <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="true"
                ShowSummary="false" ValidationGroup="SaveVechile" />
            <asp:ValidationSummary ID="ValidationSummary3" runat="server" ShowMessageBox="true"
                ShowSummary="false" ValidationGroup="SaveVisitor" />
            <div class="row bg-white">
                <div class="col-md-12">
                    <uc1:PageHeader ID="VisitsTitle" runat="server" />
                </div>
            </div>
            <div class="row bg-white">
                <div class="col-md-12">
                    <uc1:VisitHeader ID="VisitHeader1" runat="server" Visible="false"></uc1:VisitHeader>
                </div>
            </div>
            <!--steps-->
            <div class="wizard-steps-panel steps-quantity-3">
                <div id="divVisit" class="step-number step-1">
                    <div class="number path">
                        <i class="fa fa-check"></i><a class="steps">Step1</a>
                    </div>
                </div>
                <div id="divVisitor" class="step-number step-2">
                    <div class="number">
                        <i class="fa fa-check"></i><a class="steps">Step2</a>
                    </div>
                </div>
                <div id="divVehicle" class="step-number step-3">
                    <div class="number">
                        <i class="fa fa-check"></i><a class="steps">Step3</a>
                    </div>
                </div>
            </div>
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel with-nav-tabs panel-default">
                            <div id="Tabs" class="panel-heading">
                                <ul class="nav nav-tabs">
                                    <li id="liVisit" class="active" onclick="VisitClick();"><a href="#divTabVisit" data-toggle="tab" class="fa fa-file-text-o">
                                        <asp:Label ID="lblVisitsTitle" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVisitsTitle"></asp:Label>
                                    </a></li>
                                    <li id="liVisitors" onclick="VisitorClick();"><a id="aNewVisitors" href="#divTabVisitors" class="fa fa-user-o">
                                        <asp:Label ID="lblVisitorsTitle" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVisitorsTitle"></asp:Label>
                                    </a></li>
                                    <li id="liVehicle" onclick="VehicleClick();"><a id="aVehicle" href="#divTabVehicle" class="fa fa-user-o">
                                        <asp:Label ID="lblVehicle" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVehicle"></asp:Label>
                                    </a></li>
                                </ul>
                            </div>
                            <div class="panel-body">
                                <div class="tab-content">
                                    <div class="tab-pane fade in active" id="divTabVisit">
                                        <asp:Panel ID="pnlVisit" runat="server">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblReasonVisit" runat="server" meta:resourcekey="lblReasonVisit"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtVisitReason" runat="server" PlaceHolder="Maximum 100 characters" MaxLength="100"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfVisitReason" runat="server" ControlToValidate="txtVisitReason"
                                                        Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfVisitReason"
                                                        CssClass="mandatory"> </asp:RequiredFieldValidator>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitDate" runat="server" meta:resourcekey="lblVisitDate"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <div class="clear">
                                                    </div>
                                                    <asp:Label ID="lblDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                                    <Telerik:RadDatePicker ID="txtDateFrom" runat="server" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday"
                                                        Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                        meta:resourcekey="dtpDealingDateResource1" WrapperTableSummary="Table holding date picker control for selection of dates."
                                                        PopupDirection="BottomLeft">
                                                        <%--<ClientEvents OnDateSelected="SelectedDate" />--%>
                                                        <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                            <SpecialDays>
                                                                <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource1">
                                                                    <ItemStyle CssClass="rcToday" />
                                                                </Telerik:RadCalendarDay>
                                                            </SpecialDays>
                                                        </Calendar>
                                                        <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                                            <ClientEvents OnFocus="ShowDatePopup" />
                                                        </DateInput>
                                                        <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass=""></DatePopupButton>
                                                    </Telerik:RadDatePicker>
                                                    <asp:RequiredFieldValidator ID="rfDateFrom" runat="server" ControlToValidate="txtDateFrom" Calendar-FirstDayOfWeek="Monday"
                                                        Display="None" SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="rfDateFrom"
                                                        CssClass="mandatory"> </asp:RequiredFieldValidator>
                                                    <asp:CompareValidator ID="cvDateFrom" runat="server" ControlToValidate="txtDateFrom"
                                                        Display="None" SetFocusOnError="True" Operator="DataTypeCheck" Type="Date" ValidationGroup="SaveVisit"
                                                        CssClass="mandatory" meta:resourcekey="cvDateFrom"> </asp:CompareValidator>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblTimeFrom" runat="server" meta:resourcekey="lblTimeFrom"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <div class="clear">
                                                    </div>
                                                    <div class="arrowico">
                                                        <asp:TextBox ID="txtTimeFrom" runat="server" onkeydown="return false;"></asp:TextBox>
                                                    </div>
                                                    <asp:RequiredFieldValidator ID="rfTimeFrom" runat="server" meta:resourcekey="rfTimeFrom"
                                                        ControlToValidate="txtTimeFrom" Display="None" ValidationGroup="SaveVisit"> </asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="reTimeFrom" runat="server" ControlToValidate="txtTimeFrom"
                                                        ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                                        SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="reTimeFrom"> </asp:RegularExpressionValidator>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblTimeTo" runat="server" meta:resourcekey="lblTimeTo"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <div class="clear">
                                                    </div>
                                                    <div class="arrowico">
                                                        <asp:TextBox ID="txtTimeTo" runat="server"></asp:TextBox>
                                                    </div>
                                                    <asp:CustomValidator ID="cvTimeTo" runat="server" ClientValidationFunction="compareTime"
                                                        ControlToValidate="txtTimeTo" Display="None" ValidationGroup="SaveVisit" ValidateEmptyText="True"
                                                        ForeColor="Red" meta:resourcekey="cvTimeTo" CssClass="mandatory"> </asp:CustomValidator>
                                                    <asp:RegularExpressionValidator ID="reTimeTo" runat="server" ControlToValidate="txtTimeTo"
                                                        ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                                        SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="reTimeTo"> </asp:RegularExpressionValidator>
                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblHost" runat="server" meta:resourcekey="lblHost"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtHost" runat="server"></asp:TextBox>
                                                    <asp:HiddenField ID="hfHostID" runat="server" />
                                                    <asp:Button ID="btnHost" runat="server" Style="display: none;" />
                                                    <asp:RequiredFieldValidator ID="rfHost" runat="server" ControlToValidate="txtHost" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfHost" CssClass="mandatory"> </asp:RequiredFieldValidator>

                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblExtension" runat="server" meta:resourcekey="lblExtension"></asp:Label>
                                                    </div>

                                                    <asp:TextBox ID="txtExtension" runat="server"></asp:TextBox>
                                                </div>
                                                <asp:Panel ID="pnlRequestBy" runat="server">
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblRequestBy" runat="server" meta:resourcekey="lblRequestBy"></asp:Label>
                                                        </div>

                                                        <asp:TextBox ID="txtRequestBy" runat="server"></asp:TextBox>
                                                    </div>
                                                </asp:Panel>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblGuestTotal" runat="server" meta:resourcekey="lblGuestTotal"></asp:Label>
                                                    </div>

                                                    <asp:TextBox ID="txtGuestTotal" runat="server" onkeypress="return IsNumber(event)"></asp:TextBox>
                                                </div>
                                            </div>
                                            <fieldset class="fieldset">
                                                <legend>

                                                    <asp:Label ID="name" runat="server" CssClass="newHeaderPagetxt" Text="Meeting Location"></asp:Label>
                                                </legend>

                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblBuilding" runat="server" meta:resourcekey="lblBuilding"></asp:Label>
                                                        </div>
                                                        <div class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:DropDownList ID="ddlBuildings" runat="server" AppendDataBoundItems="True" AutoPostBack="True">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfBuildings" runat="server" ControlToValidate="ddlBuildings"
                                                            Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfBuildings"> </asp:RequiredFieldValidator>

                                                    </div>
                                                    <asp:Panel ID="pnlBuilding" runat="server" Enabled="false" Visible="false">
                                                        <div class="col-md-3">

                                                            <div class="pull-left">
                                                                <asp:Label ID="lblBuildingName" runat="server" meta:resourcekey="lblBuildingName"></asp:Label>
                                                            </div>
                                                            <div class="pull-left">
                                                                <span class="mandatorynew">*</span>
                                                            </div>
                                                            <asp:TextBox ID="txtBuildingName" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfBuildingName" runat="server" ControlToValidate="txtBuildingName"
                                                                Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfBuildingName"> </asp:RequiredFieldValidator>

                                                        </div>
                                                    </asp:Panel>
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblFloor" runat="server" meta:resourcekey="lblFloor"></asp:Label>
                                                        </div>
                                                        <div class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:Panel ID="pnlDDLFloor" runat="server">
                                                            <asp:DropDownList ID="ddlFloor" runat="server" AppendDataBoundItems="True">
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="rfFloor" runat="server" ControlToValidate="ddlFloor"
                                                                Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfFloor"> </asp:RequiredFieldValidator>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnltxtFloor" runat="server" Enabled="false" Visible="false">
                                                            <asp:TextBox ID="txtFloor" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rftxtFloor" runat="server" ControlToValidate="txtFloor"
                                                                Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rftxtFloor"> </asp:RequiredFieldValidator>
                                                        </asp:Panel>
                                                    </div>
                                                    <asp:Panel ID="pnlDDLMeetingLocation" runat="server">
                                                        <div class="col-md-3">

                                                            <div class="pull-left">
                                                                <asp:Label ID="lblRoom" runat="server" meta:resourcekey="lblRoom"></asp:Label>
                                                            </div>
                                                            <div class="pull-left">
                                                                <span class="mandatorynew">*</span>
                                                            </div>
                                                            <asp:DropDownList ID="ddlMeetingLocation" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="rfMetingLocation" runat="server" ControlToValidate="ddlMeetingLocation"
                                                                Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfMetingLocation"> </asp:RequiredFieldValidator>

                                                        </div>
                                                    </asp:Panel>
                                                    <asp:Panel ID="pnltxtMeetingLocation" runat="server" Enabled="false" Visible="false">
                                                        <div class="col-md-3">

                                                            <div class="pull-left">
                                                                <asp:Label ID="lblMeetingLocation" runat="server" meta:resourcekey="lblMeetingLocation"></asp:Label>
                                                            </div>
                                                            <div class="pull-left">
                                                                <span class="mandatorynew">*</span>
                                                            </div>
                                                            <asp:TextBox ID="txtMeetingLocation" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rftxtMeetingLocation" runat="server" ControlToValidate="txtMeetingLocation"
                                                                Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rftxtMeetingLocation"> </asp:RequiredFieldValidator>

                                                        </div>
                                                    </asp:Panel>
                                                </div>

                                            </fieldset>
                                            <fieldset class="fieldset">
                                                <legend>
                                                    <asp:Label ID="lblGateInfo" runat="server" CssClass="newHeaderPagetxt" Text="Gate Information"></asp:Label>
                                                </legend>
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblVipVisitType" runat="server" meta:resourcekey="lblVipVisitType"></asp:Label>
                                                        </div>
                                                        <div class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:DropDownList ID="ddlVisitType" runat="server" AppendDataBoundItems="True">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfVisitType" runat="server" ControlToValidate="ddlVisitType"
                                                            Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfVisitType"> </asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblParkingType" runat="server" meta:resourcekey="lblParkingType"></asp:Label>
                                                        </div>
                                                        <asp:DropDownList ID="ddlParkingType" runat="server" AppendDataBoundItems="True">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblEntryPoint" runat="server" meta:resourcekey="lblEntryPoint"></asp:Label>
                                                        </div>
                                                        <div class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:DropDownList ID="ddlEntryPoint" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfDDLEntryPoint" runat="server" ControlToValidate="ddlEntryPoint"
                                                            Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfDDLEntryPoint"> </asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <asp:Panel ID="pnltxtEntryPoint" runat="server" Enabled="false" Visible="false">
                                                            <div class="pull-left">
                                                                <asp:Label ID="lblEntryPointName" runat="server" meta:resourcekey="lblEntryPointName"></asp:Label>
                                                            </div>
                                                            <div class="pull-left">
                                                                <span class="mandatorynew">*</span>
                                                            </div>
                                                            <asp:TextBox ID="txtEntryPoint" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rftxtEntryPoint" runat="server" ControlToValidate="txtEntryPoint"
                                                                Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rftxtEntryPoint"> </asp:RequiredFieldValidator>
                                                        </asp:Panel>
                                                    </div>
                                                </div>
                                            </fieldset>
                                            <asp:Panel ID="pnlFocalPoint" runat="server" Visible="false" Enabled="false">
                                                <fieldset class="fieldset">
                                                    <legend>
                                                        <asp:Label ID="lblFocalPointInfo" runat="server" CssClass="newHeaderPagetxt" Text="Focal Point"></asp:Label>
                                                    </legend>
                                                    <div class="row">
                                                        <div class="col-md-3">
                                                            <div class="pull-left">
                                                                <asp:Label ID="lblFocalPointName" runat="server" meta:resourcekey="lblFocalPointName"></asp:Label>
                                                            </div>
                                                            <div class="pull-left">
                                                                <span class="mandatorynew">*</span>
                                                            </div>
                                                            <asp:DropDownList ID="ddlFocalPoint" runat="server" AppendDataBoundItems="True"></asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="rfFocalPoint" runat="server" InitialValue="-1" ControlToValidate="ddlFocalPoint"
                                                                Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfFocalPoint"> </asp:RequiredFieldValidator>
                                                        </div>

                                                    </div>
                                                </fieldset>
                                            </asp:Panel>
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitNotes" runat="server" meta:resourcekey="lblNotes"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtVisitNotes" TextMode="MultiLine" meta:resourcekey="lnkInfo" runat="server" PlaceHolder="Maximum 100 characters"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:Button ID="btnSaveVisit" SkinID="Create" runat="server" CssClass="button" meta:resourcekey="btnSaveVisit"
                                                        ValidationGroup="SaveVisit" />
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <div class="tab-pane fade" id="divTabVisitors">
                                        <asp:Panel ID="pnlVisitors" runat="server">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitorType" runat="server" meta:resourcekey="lblVisitorType"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:DropDownList ID="ddlVisitorType" runat="server">
                                                        <asp:ListItem Selected="True" Text="Visitor" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="Focal Point" Value="1"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitorTitle" runat="server" meta:resourcekey="lblVisitorTitle"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtVisitorTitle" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfVisitorTitle" runat="server" meta:resourcekey="rfVisitorTitle"
                                                        ControlToValidate="txtVisitorTitle" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitorName" runat="server" meta:resourcekey="lblVisitorName"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtVisitorName" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfVisitorName" runat="server" meta:resourcekey="rfVisitorName"
                                                        ControlToValidate="txtVisitorName" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator Display="None" ControlToValidate="txtVisitorName" ID="reFullName" ValidationExpression="[a-zA-Z ]*$" runat="server" ErrorMessage="Only alphabets required and no special characters for Visitor Name." ValidationGroup="SaveVisitor"></asp:RegularExpressionValidator>

                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitorCompany" runat="server" meta:resourcekey="lblVisitorCompany"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtVisitorCompany" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitorNo" runat="server" meta:resourcekey="lblVisitorNo"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtVisitorContactNo" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:Button ID="btnSaveVisitor" SkinID="add" runat="server" CssClass="button" meta:resourcekey="AddVisitor" ValidationGroup="SaveVisitor" />
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <div class="space">
                                        </div>
                                        <div class="clear">
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="table-responsive">
                                                    <asp:GridView ID="gvVisitors" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid" Width="100%">
                                                        <AlternatingRowStyle CssClass="alt" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="#">
                                                                <ItemTemplate>
                                                                    <%#Container.DataItemIndex + 1%>
                                                                </ItemTemplate>
                                                                <HeaderStyle Width="20px" />
                                                                <ItemStyle HorizontalAlign="Center" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Title" SortExpression="Title" meta:resourcekey="gvVisitorsTitle" />
                                                            <asp:BoundField DataField="Name" SortExpression="Name" meta:resourcekey="gvVisitorsName" />
                                                            <asp:BoundField DataField="Company" SortExpression="Company" meta:resourcekey="gvVisitorsCompany" />
                                                            <asp:BoundField DataField="Phone" SortExpression="Phone" meta:resourcekey="gvVisitorsPhone" />
                                                            <asp:TemplateField meta:resourcekey="gvVisitorsType">
                                                                <ItemTemplate>
                                                                    <%#IIf(Eval("IsFocalPoint") = 1, "Focal Point", "Visitor") %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <table cellpadding="1" cellspacing="1" border="0">
                                                                        <tr>
                                                                            <td style="border-width: 0px;">
                                                                                <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("VisitorID") %>' />
                                                                            </td>
                                                                            <td style="border-width: 0px;">
                                                                                <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')",  IIF(Lang = 0, Messages.DeleteConfirmEn, Messages.DeleteConfirmAr)) %> />
                                                                                <asp:Button ID="btnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("VisitorID") %>' ClientIDMode="Static" CssClass="btnDel" Style="display: none;" data-cancel="cancel" CausesValidation="false" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <PagerStyle CssClass="pgr" />
                                                        <RowStyle CssClass="raw" />
                                                        <SelectedRowStyle BackColor="GrayText" />
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade" id="divTabVehicle">
                                        <asp:Panel ID="pnlVehicle" runat="server">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblPlateNo" runat="server" meta:resourcekey="lblPlateNo"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtPlateNo" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfPlateNo" runat="server" meta:resourcekey="rfPlateNo"
                                                        ControlToValidate="txtPlateNo" Display="None" SetFocusOnError="True" ValidationGroup="SaveVechile"></asp:RequiredFieldValidator>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblPlateColor" runat="server" meta:resourcekey="lblPlateColor"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtPlateColor" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblCategoryNo" runat="server" meta:resourcekey="lblCategoryNo"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtCategoryNo" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVehicleType" runat="server" meta:resourcekey="lblVehicleType"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtVehicleType" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblDriverName" runat="server" meta:resourcekey="lblDriverName"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtDriverName" runat="server"></asp:TextBox>
                                                    <asp:RegularExpressionValidator Display="None" ControlToValidate="txtDriverName" ID="RegularExpressionValidator1" ValidationExpression="[a-zA-Z ]*$" runat="server" ErrorMessage="Only alphabets required and no special characters for Driver Name." ValidationGroup="SaveVechile"></asp:RegularExpressionValidator>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblMobile" runat="server" meta:resourcekey="lblMobile"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
                                                </div>
                                                <br />
                                                <div class="col-md-4">
                                                    <asp:Button ID="btnSaveVechile" SkinID="Save" runat="server" CssClass="button" meta:resourcekey="btnSaveVechile" ValidationGroup="SaveVechile" />
                                                </div>

                                            </div>
                                        </asp:Panel>
                                        <div class="space">
                                        </div>
                                        <div class="clear">
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="table-responsive">
                                                    <asp:GridView ID="gvVehicle" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid" Width="100%">
                                                        <AlternatingRowStyle CssClass="alt" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="#">
                                                                <ItemTemplate>
                                                                    <%#Container.DataItemIndex + 1%>
                                                                </ItemTemplate>
                                                                <HeaderStyle Width="20px" />
                                                                <ItemStyle HorizontalAlign="Center" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="PlateNo" SortExpression="PlateNo" meta:resourcekey="gvPlateNo" />
                                                            <asp:BoundField DataField="PlateColor" SortExpression="PlateColor" meta:resourcekey="gvPlateColor" />
                                                            <asp:BoundField DataField="CategoryNo" SortExpression="CategoryNo" meta:resourcekey="gvCategoryNo" />
                                                            <asp:BoundField DataField="VehicleType" SortExpression="VehicleType" meta:resourcekey="gvVehicleType" />
                                                            <asp:BoundField DataField="DriverName" SortExpression="DriverName" meta:resourcekey="gvDriverName" />
                                                            <asp:BoundField DataField="Mobile" SortExpression="Mobile" meta:resourcekey="gvDriverMobile" />
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <table cellpadding="1" cellspacing="1" border="0">
                                                                        <tr>
                                                                            <td style="border-width: 0px;">
                                                                                <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("VehicleID") %>' />
                                                                            </td>
                                                                            <td style="border-width: 0px;">
                                                                                <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')",  IIF(Lang = 0, Messages.DeleteConfirmEn, Messages.DeleteConfirmAr)) %> />
                                                                                <asp:Button ID="btnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("VehicleID") %>' ClientIDMode="Static" CssClass="btnDel" Style="display: none;" data-cancel="cancel" CausesValidation="false" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <EmptyDataTemplate>
                                                            <div class="no-notification">
                                                                <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                                                            </div>
                                                        </EmptyDataTemplate>
                                                        <PagerStyle CssClass="pgr" />
                                                        <RowStyle CssClass="raw" />
                                                        <SelectedRowStyle BackColor="GrayText" />
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel with-nav-tabs panel-default">
                        <asp:Panel ID="pnlActionHeader" runat="server">
                            <div class="panel-heading">
                                <ul class="nav nav-tabs">
                                    <li id="li1" runat="server" class="active">
                                        <a href="#home" data-toggle="tab">
                                            <asp:Label ID="lblVisitFinish" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVisitFinish"></asp:Label>
                                        </a>
                                    </li>
                                    <li>
                                        <a data-toggle="tab" href='<%="#" & divTrans.ClientID  %>' class="fa fa-exchange">
                                            <asp:Label ID="lblTransTitle" runat="server" CssClass="titletxtblack" meta:resourcekey="lblTransTitle"></asp:Label>
                                        </a>
                                    </li>
                                </ul>
                            </div>
                        </asp:Panel>
                        <div class="panel-body">
                            <div class="tab-content">

                                <div id="home" class="tab-pane fade in active">
                                    <asp:Panel ID="pnlActionButtons" runat="server">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:Panel ID="pnlComments" runat="server">
                                                    <div class="row">
                                                        <div class="col-md-6">
                                                            <asp:Label ID="lblNotes" runat="server" meta:resourcekey="lblNotes"></asp:Label>
                                                            <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <div class="row">
                                                    <div class="col-md-12 table-responsive res-width">
                                                        <div class="inline-block12">
                                                            <asp:Button ID="btnDraftSave" runat="server" SkinID="Savedraft" Text="Save as draft" ValidationGroup="SaveVisit" />
                                                        </div>
                                                        <div class="inline-block12">
                                                            <asp:DataList ID="dlStatus" runat="server" CellPadding="10" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="btn-area-dynamic">
                                                                <ItemTemplate>
                                                                    <div class='<%#Eval("Style") %>'>
                                                                        <asp:Button ID="btnVisitFnish" runat="server" Text='<%#IIf(Lang = 0, Eval("Desc_En"), Eval("Desc_Ar")) %>' CommandName="FinishStatus" CommandArgument='<%#Eval("VStatusID") %>' />
                                                                        <asp:HiddenField ID="hdMapStatusID" runat="server" Value='<%#Eval("MapStatusID") %>' />
                                                                    </div>
                                                                </ItemTemplate>
                                                            </asp:DataList>
                                                        </div>
                                                        <div class="clear">
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>


                                <div runat="server" id="divTrans" class="tab-pane fade">
                                    <asp:Panel ID="pnlActionTrans" runat="server">
                                        <uc1:VisitTrans ID="VisitTrans1" runat="server"></uc1:VisitTrans>
                                    </asp:Panel>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
            </div>
            
            <asp:HiddenField ID="hfVisit" runat="server" ClientIDMode="Static" Value="0" />
            <asp:HiddenField ID="hfVisitorCount" runat="server" ClientIDMode="Static" Value="0" />
            <asp:HiddenField ID="hfVehicleCount" runat="server" ClientIDMode="Static" Value="0" />
            <asp:HiddenField ID="hfVipTab" runat="server" ClientIDMode="Static" />
            <script type="text/javascript">

                $(document).ready(function () {

                    HostSearch();
                    SetVisitTime();
                    TimeOnChange();


                });

                function ShowDatePopup() {
                    $find("<%= txtDateFrom.ClientID %>").showPopup();
                }

                function TimeOnChange() {
                    $('#<%=txtTimeFrom.ClientID%>').on('changeTime', function () {
                        TimeDiff(this);
                    });
                }

                function pageLoad() {
                    SetVisitTime();
                    TimeOnChange();
                    HostSearch();
                }

                function HostSearch() {

                    var AdnocGroupID = '<%=SessionVariables.LoginUser.CompanyGrpID %>'
                    var SectionID = 0
                    var DivisionID = 0
                    var UserID ='<%=SessionVariables.LoginUser.ID%>'

                    $("#<%= txtHost.ClientID %>").autocomplete({
                        minLength: 3,
                        source: function (request, response) {
                            $.ajax({
                                url: '<%=ResolveUrl("~/Services/AutoComplete.asmx/HostSearch") %>',
                                data: "{ 'HostName': '" + request.term + "','AdnocGroupID':" + AdnocGroupID + ",'SectionID':" + SectionID + ",'DivisionID':" + DivisionID + ",'UserID':" + UserID + "}",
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
                            $("#<%=txtHost.ClientID %>").val(name[0]);
                            $("#<%=hfHostID.ClientID %>").val(ui.item.value);
                            $("#<%=btnHost.ClientID %>").click();

                            //document.getElementsByClassName("ui-autocomplete").style.display = "none"; 
                            return false;
                        },
                        focus: function (event, ui) {
                            event.preventDefault();
                            var name = ui.item.label.split(" - ");
                            $("#<%=txtHost.ClientID %>").val(name[0]);
                        },
                        change: function (event, ui) {

                            if (!ui.item) {
                                $("#<%=txtHost.ClientID %>").val('');
                                $("#<%=hfHostID.ClientID %>").val("");
                            }
                        },
                        close: function (event, ui) {

                        }

                    });

                }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>

