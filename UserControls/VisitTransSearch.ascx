<%@ Control Language="VB" AutoEventWireup="false" CodeFile="VisitTransSearch.ascx.vb" Inherits="VisitTransSearch" %>
<%@ Register Src="PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<script type="text/javascript">
    function ShowFromDatePopup() {
        $find("<%= txtFromDate.ClientID %>").showPopup();
    }

    function ShowToDatePopup() {
        $find("<%= txtTodate.ClientID %>").showPopup();
    }
</script>

<script type="text/javascript">
    function ShowDatePopup() {
        $find("<%= txtFromDate.ClientID %>").showPopup();
    }

    function compareTime(sender, args) {

        var mode1 = $("#txtVisitTime").val().split(" ")[1];
        var mode2 = $("#txtLeaveTime").val().split(" ")[1];
        var visitTime = $("#txtVisitTime").val().split(" ")[0];
        var leaveTime = $("#txtLeaveTime").val().split(" ")[0];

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
            var z = moment.utc(moment(endtime, "DD/MM/YYYY HH:mm:ss").diff(moment(starttime, "DD/MM/YYYY HH:mm:ss"))).format("HH:mm:ss");
            $("#txtVisitDuration").val(moment.utc(moment(endtime, "DD/MM/YYYY HH:mm:ss").diff(moment(starttime, "DD/MM/YYYY HH:mm:ss"))).format("HH:mm:ss"));
        }
        else {
            args.IsValid = false;
            $("#txtVisitDuration").val("");
        }


    }
    Date.prototype.timeNow = function () {
        //        return ((this.getHours() < 10) ? "0" : "") + this.getHours() + ":" + ((this.getMinutes() < 10) ? "0" : "") + this.getMinutes() + ":" + ((this.getSeconds() < 10) ? "0" : "") + this.getSeconds();
        return ((this.getHours() < 10) ? "0" : "") + this.getHours() + ":00:00";
    }
    function SelectedDate(sender, e) {
        var startDate = $find("<%=txtFromDate.ClientID %>");
        if (startDate) {
            var selectedStartDate = new Date(startDate.get_selectedDate()).format("yyyy/MM/dd");
            var currentDate = new Date();
            var VisitTime;

            $('#txtVisitTime').timepicker("remove");
            $('#txtLeaveTime').timepicker("remove");

            if (currentDate.format("yyyy/MM/dd") == selectedStartDate) {

                if ((new Date("01/01/" + new Date().getFullYear() + " " + $("#hfStartVisitHour").val()) < new Date("01/01/" + new Date().getFullYear() + " " + currentDate.timeNow())) && (new Date("01/01/" + new Date().getFullYear() + " " + $("#hfEndVisitHour").val()) > new Date("01/01/" + new Date().getFullYear() + " " + currentDate.timeNow()))) {
                    VisitTime = currentDate.timeNow();
                }

                else
                    VisitTime = $("#hfStartVisitHour").val();
            }
            else {
                VisitTime = $("#hfStartVisitHour").val();
            }

            $("#txtVisitTime").timepicker({

                "step": $("#hfVisitInterval").val(),
                "minTime": VisitTime,
                "maxTime": $("#hfEndVisitHour").val(),
                'timeFormat': 'h:i A'
            });
            $("#txtLeaveTime").timepicker({
                "step": $("#hfVisitInterval").val(),
                "minTime": VisitTime,
                "maxTime": $("#hfEndVisitHour").val(),
                'timeFormat': 'h:i A'
            });
        }

    }

    function SetVisitTime() {
        VisitTime = $("#hfStartVisitHour").val();

        $("#txtVisitTime").timepicker({

            "step": $("#hfVisitInterval").val(),
            "minTime": VisitTime,
            "maxTime": $("#hfEndVisitHour").val(),
            'timeFormat': 'h:i A'
        });

        $("#txtLeaveTime").timepicker({
            "step": $("#hfVisitInterval").val(),
            "minTime": VisitTime,
            "maxTime": $("#hfEndVisitHour").val(),
            'timeFormat': 'h:i A'
        });
    }
    $(document).ready(function () {

        SetVisitTime();

        $('#txtVisitTime').on('changeTime', function () {
            //TimeDiff(this);
        });

        $("#txtDaysNo").on("keyup", function () {

            var startDate = $find("<%=txtFromDate.ClientID %>");
            var endDate = $find("<%=txtTodate.ClientID %>");
            var selectedStartDate = new Date(startDate.get_selectedDate().format("yyyy/MM/dd"));
            selectedStartDate.setDate(selectedStartDate.getDate() + parseInt($(this).val()));
            endDate.set_selectedDate(selectedStartDate);
        });
    });


    function TimeDiff(StartDate) {

        var visitTime = parseInt($("#hfVisitTime").val())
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
            $('#txtLeaveTime').val("0" + (NewHours - 12).toString() + ":" + NewMinutes.toString() + " PM");
        }
        else if (NewHours == 12) {
            $('#txtLeaveTime').val(NewHours.toString() + ":" + NewMinutes.toString() + " PM");
        }
        else {

            if (NewHours < 10) {
                $('#txtLeaveTime').val("0" + NewHours.toString() + ":" + NewMinutes.toString() + " " + mode);
            }
            else {
                $('#txtLeaveTime').val(NewHours.toString() + ":" + NewMinutes.toString() + " " + mode);
            }

        }
        var starttime = new Date(0, 0, 0, hour, min);
        var endtime = new Date(0, 0, 0, NewHours, NewMinutes);

        $("#txtVisitDuration").val(moment.utc(moment(endtime, "DD/MM/YYYY HH:mm:ss").diff(moment(starttime, "DD/MM/YYYY HH:mm:ss"))).format("HH:mm:ss"));


    }


</script>
<script type="text/javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (evt, args) {
        TimeSettings();
    });
    function TimeSettings() {
        SetVisitTime();

        $('#txtVisitTime').on('changeTime', function () {
            // TimeDiff(this);
        });

        $("#txtDaysNo").on("keyup", function () {

            var startDate = $find("<%=txtFromDate.ClientID %>");
            var endDate = $find("<%=txtTodate.ClientID %>");
            var selectedStartDate = new Date(startDate.get_selectedDate().format("yyyy/MM/dd"));
            selectedStartDate.setDate(selectedStartDate.getDate() + parseInt($(this).val()));
            endDate.set_selectedDate(selectedStartDate);
        });


    }
</script>

<script type="text/javascript">
    $(document).ready(function () {
        HostSearch();
    });
    function pageLoad() {
        HostSearch();
    }

    function HostSearch() {
        var AdnocGroupID = $("#<%=ddlCompanyGroup.ClientID%>").val();
        var SectionID = $("#<%=ddlSection.ClientID%>").val();
        var DivisionID = $("#<%=ddlDepartment.ClientID%>").val();


        $("#<%= txtHost.ClientID %>").autocomplete({
            minLength: 3,
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/Services/AutoComplete.asmx/EmployeeSearch") %>',
                    data: "{ 'HostName': '" + request.term + "','AdnocGroupID':" + AdnocGroupID + ",'SectionID':" + SectionID + ",'DivisionID':" + DivisionID + "}",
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
<uc1:PageHeader ID="PageHeader1" runat="server" />
<div class="">
    <asp:UpdatePanel ID="upSearch" runat="server">
        <ContentTemplate>
            <div class="SearchWitTree">
                <div class="Svpanel">

                    <h3>
                        <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                            <span class="pull-left">
                                <asp:Label ID="lblSearchTitle" runat="server" meta:resourcekey="lblSearchTitle" Style="display: inline-block !important; margin: 0px !important;"></asp:Label>
                            </span>
                            <span class="pull-right">
                                <i class="fa fa-angle-down"></i>
                            </span>

                        </a>
                    </h3>

                    <div id="collapse1" class="collapse in">
                        <div class="">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblCompanyGroup" runat="server" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblBuilding" runat="server" Text="<%$Resources:Strings, Building %>"></asp:Label>
                                        <asp:DropDownList ID="ddlBuildings" runat="server" AppendDataBoundItems="True">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblStatus" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Status %>"></asp:Label>
                                        <asp:DropDownList ID="ddlStatus" runat="server" AppendDataBoundItems="True">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblSection" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                                        <asp:DropDownList ID="ddlSection" runat="server" AppendDataBoundItems="True" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <div class="pull-left">
                                            <asp:Label ID="lblDepartment" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                                        </div>
                                        <asp:DropDownList ID="ddlDepartment" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblHost" runat="server" Text="<%$Resources:Strings, Host %>"></asp:Label>
                                        <asp:TextBox ID="txtHost" runat="server"></asp:TextBox>
                                        <asp:HiddenField ID="hfHostID" runat="server" />
                                        <asp:Button ID="btnHost" runat="server" Style="display: none;" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblAppNo" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, RequestNo %>"></asp:Label>
                                        <asp:TextBox ID="txtAppNo" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblVisitNo" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, VisitNo %>"></asp:Label>
                                        <asp:TextBox ID="txtVisitNo" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblQrID" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, QR %>"></asp:Label>
                                        <asp:TextBox ID="txtQR" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblFromDate" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, FromDate %>"></asp:Label>
                                        <asp:Label ID="lblFromDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                        <Telerik:RadDatePicker ID="txtFromDate" runat="server" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday"
                                            Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                            WrapperTableSummary="Table holding date picker control for selection of dates.">
                                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                <SpecialDays>
                                                    <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource1">
                                                        <ItemStyle CssClass="rcToday" />
                                                    </Telerik:RadCalendarDay>
                                                </SpecialDays>
                                            </Calendar>
                                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass=""></DatePopupButton>
                                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                                <ClientEvents OnFocus="ShowFromDatePopup" />
                                            </DateInput>
                                        </Telerik:RadDatePicker>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblToDate" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ToDate %>"></asp:Label>
                                        <asp:Label ID="lblToDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                        <Telerik:RadDatePicker ID="txtTodate" runat="server" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday"
                                            Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                            meta:resourcekey="txtTodateResource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                <SpecialDays>
                                                    <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource2">
                                                        <ItemStyle CssClass="rcToday" />
                                                    </Telerik:RadCalendarDay>
                                                </SpecialDays>
                                            </Calendar>
                                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass=""></DatePopupButton>
                                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                                <ClientEvents OnFocus="ShowToDatePopup" />
                                            </DateInput>
                                        </Telerik:RadDatePicker>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblVisitTime" runat="server" Text="<%$Resources:Strings, FromTime %>"></asp:Label>
                                        <div class="clear">
                                        </div>
                                        <div class="arrowico">
                                            <asp:TextBox ID="txtVisitTime" runat="server" ClientIDMode="Static" onkeydown="return false;"></asp:TextBox>
                                        </div>
                                        <asp:RegularExpressionValidator ID="revVisitTime" runat="server" ControlToValidate="txtVisitTime"
                                            ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                            SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="revVisitTimeResource1"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="mar-y10 clearfix">
                                        <asp:Label ID="lblLeaveTime" runat="server" Text="<%$Resources:Strings, ToTime %>"></asp:Label>
                                        <div class="clear">
                                        </div>
                                        <div class="arrowico">
                                            <asp:TextBox ID="txtLeaveTime" runat="server" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtLeaveTime"
                                            ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                            SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="revVisitTimeResource1"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <asp:Button ID="imgSearch" runat="server" SkinID="search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </div>
                        </div>
                    </div>

                </div>
                <div class="">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvVisit" runat="server" AllowPaging="True" AllowSorting="true" AutoGenerateColumns="False" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="#" meta:resourcekey="TemplateFieldResource1">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="AppNo" SortExpression="AppNo" HeaderText="<%$Resources:Strings, RequestNo %>" />
                                <asp:BoundField DataField="SysDateTime" SortExpression="SysDateTime" meta:resourcekey="gvSysDateTime" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField DataField="StatusDesc" SortExpression="StatusDesc" HeaderText="<%$Resources:Strings, Status %>" />
                                <asp:BoundField DataField="Schedule_From_Date" SortExpression="Schedule_From_Date" HeaderText="<%$Resources:Strings, FromDate %>" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField DataField="SectionDesc" SortExpression="SectionDesc" HeaderText="<%$Resources:Strings, Function %>" />
                                <asp:BoundField DataField="DivisionDesc" SortExpression="DivisionDesc" HeaderText="<%$Resources:Strings, Division %>" />
                                <asp:BoundField DataField="Host_UserName" SortExpression="Host_UserName" HeaderText="<%$Resources:Strings, Host %>" />
                                <asp:TemplateField meta:resourcekey="TemplateFieldResource2">
                                    <ItemTemplate>
                                        <table border="0" cellpadding="1" cellspacing="1" class="icons-tables-tr">
                                            <tr>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnView" runat="server" CssClass="Imagebtn" ImageUrl="~/UserControls/img/View.png" ToolTip="View" CommandName="View" CommandArgument='<%#Eval("AppNo") %>' />
                                                        <asp:HiddenField ID="hfVisitType" runat="server" Value='<%#Eval("VTypeID") %>' />
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                            <PagerSettings Position="TopAndBottom" />
                            <RowStyle CssClass="raw"></RowStyle>
                        </asp:GridView>
                    </div>
                </div>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
