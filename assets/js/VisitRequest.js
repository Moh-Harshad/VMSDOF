$(document).ready(function () {
    SetVisitTime();
    HostSearch();
    VisitorSearchByEmail();

    $('#txtVisitTime').on('changeTime', function () {
        TimeDiff(this);
    });

    ValidatorEnable(document.getElementById('rfMeetingLocation'), false);
});

Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (evt, args) {
    SetVisitTime();
    HostSearch();
    VisitorSearchByEmail();

    $('#txtVisitTime').on('changeTime', function () {
        TimeDiff(this);
    });

    ValidatorEnable(document.getElementById('rfMeetingLocation'), false);
});

function pageLoad() {
    //  MuiltiVisit_OnChange();
}

function ShowDate_Popup(pickerID) {
    
    var datePicker = $find(pickerID);
    var textBox = datePicker.get_textBox();
    var popupElement = datePicker.get_popupContainer();
    var dimensions = datePicker.getElementDimensions(popupElement);
    var position = datePicker.getElementPosition(textBox);
    datePicker.showPopup(position.x, (position.y - 300));
}

function formatAMPM(date) {
    var hours = date.getHours();
    var minutes = date.getMinutes();
    var ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12;
    hours = hours ? hours : 12; // the hour '0' should be '12'
    minutes = minutes < 10 ? '0' + minutes : minutes;
    var strTime = hours + ':' + minutes + ' ' + ampm;
    return strTime;
}

function FullDay(ctrl) {
    if (ctrl.checked === true) {
        $("#txtVisitTime").val(formatAMPM(new Date("01/01/" + new Date().getFullYear() + " " + $("#hfStartVisitHour").val())));
        $("#txtLeaveTime").val(formatAMPM(new Date("01/01/" + new Date().getFullYear() + " " + $("#hfEndVisitHour").val())));
    }

    else {

        var now = new Date();
        now.setMinutes(now.getMinutes() + 60); // timestamp
        now = new Date(now); // Date object

        $("#txtVisitTime").val(formatAMPM(new Date()));
        $("#txtLeaveTime").val(formatAMPM(now));
    }
}

function Rooms_OnChange(ctrl) {
    var value = ctrl.value;
    if (value == 0) {
        $('#pnlRooms').show();
        ValidatorEnable(document.getElementById('rfMeetingLocation'), true);
    }
    else {
        $('#pnlRooms').hide();
        ValidatorEnable(document.getElementById('rfMeetingLocation'), false);
    }
    $('#txtMeetingLocation').val("");
}

function MuiltiVisit_OnChange(ctrl) {

    var value = ctrl.value;
    var startDate = $find("dtpVisitDate");
    var endDate = $find("rdpEndVisitDate");
    var selectedStartDate = new Date(startDate.get_selectedDate().format("yyyy/MM/dd"));
    selectedStartDate.setDate(selectedStartDate.getDate());
    endDate.set_selectedDate(selectedStartDate);

    if (value == '1') {
        endDate.set_enabled(false);
    }

    else {
        endDate.set_enabled(true);
    }

}

function StartDate_Popup() {
    $find("dtpVisitDate").showPopup();
}

function EndDate_Popup() {
    $find("rdpEndVisitDate").showPopup();
}

function ShowExpiryDatePopup() {
    $find("txtDocExpiryDate").showPopup();
}

function SelectedDate(sender, e) {
    
    var startDate = $find("dtpVisitDate");
    var endDate = $find("rdpEndVisitDate");
    if (startDate) {
        var selectedStartDate = new Date(startDate.get_selectedDate()).format("yyyy/MM/dd");
        var selectedEndDate = new Date(endDate.get_selectedDate()).format("yyyy/MM/dd");
        var currentDate = new Date();
        var VisitTime;

        $('#txtVisitTime').timepicker("remove");
        $('#txtLeaveTime').timepicker("remove");

        if (currentDate.format("yyyy/MM/dd") == selectedStartDate) {

            if ((new Date("01/01/" + new Date().getFullYear() + " " + $("#hfStartVisitHour").val()) < new Date("01/01/" + new Date().getFullYear() + " " + currentDate.getTime())) && (new Date("01/01/" + new Date().getFullYear() + " " + $("#hfEndVisitHour").val()) > new Date("01/01/" + new Date().getFullYear() + " " + currentDate.getTime()))) {
                VisitTime = currentDate.getTime();
            }

            else
                VisitTime = $("#hfStartVisitHour").val();
        }

        else {
            VisitTime = $("#hfStartVisitHour").val();
        }

        //if (selectedStartDate > selectedEndDate) {
        //    endDate.set_selectedDate(startDate.get_selectedDate());
        //    VisitTime = $("#hfStartVisitHour").val();
        //}

        endDate.set_selectedDate(startDate.get_selectedDate());

        var endTimeObject = new Date();
        if ($("#hfEndVisitHour").val().split(":")[1] == "PM") {
            endTimeObject.setHours(parseInt($("#hfEndVisitHour").val().split(":")[0]) + 12, parseInt($("#hfEndVisitHour").val().split(":")[2]), 0);
        }
        else {
            endTimeObject.setHours(parseInt($("#hfEndVisitHour").val().split(":")[0]), parseInt($("#hfEndVisitHour").val().split(":")[2]), 0);
        }

        endTimeObject.setMinutes(endTimeObject.getMinutes() - parseInt($("#hfVisitInterval").val()));

        //var options = { hour12: true };
        $("#txtVisitTime").timepicker({

            "step": $("#hfVisitInterval").val(),
            "minTime": VisitTime,
            "maxTime": endTimeObject.getHours() + ":" + endTimeObject.getMinutes(),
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
    var endTimeObject = new Date();
    if ($("#hfEndVisitHour").val().split(":")[1] == "PM") {
        endTimeObject.setHours(parseInt($("#hfEndVisitHour").val().split(":")[0]) + 12, parseInt($("#hfEndVisitHour").val().split(":")[2]), 0);
    }
    else {
        endTimeObject.setHours(parseInt($("#hfEndVisitHour").val().split(":")[0]), parseInt($("#hfEndVisitHour").val().split(":")[2]), 0);
    }

    endTimeObject.setMinutes(endTimeObject.getMinutes() - parseInt($("#hfVisitInterval").val()));

    $("#txtVisitTime").timepicker({

        "step": $("#hfVisitInterval").val(),
        "minTime": VisitTime,
        "maxTime": endTimeObject.getHours() + ":" + endTimeObject.getMinutes(),
        'timeFormat': 'h:i A'
    });

    $("#txtLeaveTime").timepicker({
        "step": $("#hfVisitInterval").val(),
        "minTime": VisitTime,
        "maxTime": $("#hfEndVisitHour").val(),
        'timeFormat': 'h:i A'
    });
}

function TimeDiff(StartDate) {

    var visitTime = parseInt($("#hfVisitTime").val());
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
    var min = time.split(":")[1];

    var NewHours = parseInt(hour) + parseInt(VistHours);
    var NewMinutes = parseInt(min) + parseInt(VisitMinutes);

    var startTimeObject = new Date();
    if (mode == "PM") {
        startTimeObject.setHours(parseInt(NewHours) + 12, NewMinutes, 0);
    }
    else {
        startTimeObject.setHours(parseInt(NewHours), NewMinutes, 0);
    }

    var endTimeObject = new Date();
    endTimeObject.setHours($("#hfEndVisitHour").val().split(":")[0], $("#hfEndVisitHour").val().split(":")[1], "00");

    if (startTimeObject.getTime() > endTimeObject.getTime()) {
        NewHours = parseInt(hour) + parseInt(VistHours);
        NewMinutes = min;
    }

    if (NewMinutes >= 60) {
        NewHours = NewHours + (Math.floor(NewMinutes / 60));
        NewMinutes = NewMinutes % 60;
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

}

function compareTime(sender, args) {

    var mode1 = $("#txtVisitTime").val().split(" ")[1];
    var mode2 = $("#txtLeaveTime").val().split(" ")[1];
    var visitTime = $("#txtVisitTime").val().split(" ")[0];
    var leaveTime = $("#txtLeaveTime").val().split(" ")[0];

    if (mode1 === "PM") {
        var hour = visitTime.split(":")[0];
        if (hour === "12") {
            visitTime = (parseInt(visitTime.split(":")[0])) + ":" + visitTime.split(":")[1];
        }
        else {
            visitTime = (parseInt(visitTime.split(":")[0]) + 12) + ":" + visitTime.split(":")[1];
        }

    }
    if (mode2 === "PM") {
        var hour = leaveTime.split(":")[0];
        if (hour === "12") {
            leaveTime = (parseInt(leaveTime.split(":")[0])) + ":" + leaveTime.split(":")[1];
        }
        else {
            leaveTime = (parseInt(leaveTime.split(":")[0]) + 12) + ":" + leaveTime.split(":")[1];
        }

    }

    var starttime = new Date(0, 0, 0, visitTime.split(":")[0], visitTime.split(":")[1]);
    var endtime = new Date(0, 0, 0, leaveTime.split(":")[0], leaveTime.split(":")[1]);
    if (endtime >= starttime) {
        args.IsValid = true;

    }
    else {
        args.IsValid = false;

    }
}

function compareDate(sender, args) {

    var startDate = new Date($find("dtpVisitDate").get_selectedDate());
    var endDate = new Date($find("rdpEndVisitDate").get_selectedDate());
    var MultiVisit = $("#ddlVisitMulti").val();

    if (MultiVisit === "1") {
        args.IsValid = true;
    }
    else {
        if (endDate >= startDate) {
            args.IsValid = true;
        }
        else {
            args.IsValid = false;
        }
    }
}

function HostSearch() {
   
    var Lang = $("#hfMasterLang").val();
    var UserID = $("#hfLoginUserID").val();
    var SectionID = $("#ddlSection").val();
    var DivisionID = $("#ddlDivisions").val();
    var ddlGroup = $("#ddlGroup").val();

    $("#txtHost").autocomplete({
        minLength: 3,
        source: function (request, response) {
            $.ajax({
                url: '../Services/AutoComplete.asmx/HostSearch',
                data: "{ 'HostName': '" + request.term + "','AdnocGroupID':" + ddlGroup + ",'SectionID':" + SectionID + ",'DivisionID':" + DivisionID + ",'UserID':" + UserID + ",'Lang':" + Lang + "}",
                dataType: "json",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    var jsonData = JSON.parse(data.d);

                    if (jsonData.length > 0) {
                        response($.map(jsonData, function (item) {
                            return {
                                value: item.Keys,
                                label: item.Values
                            }
                        }));
                    }
                    else {

                        //If no records found, set the default "No match found" item with value -1.
                        response([{ label: ($("#hfMasterLang").val() == 0) ? 'No results found.' : 'لا يوجد نتائج', val: -1 }]);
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
            if (!ui.item.val) {
                var name = ui.item.label.split(" - ");
                $("#txtHost").val(name[0]);
                $("#hfHostID").val(ui.item.value);
                $("#btnHost").click();
            }
            //document.getElementsByClassName("ui-autocomplete").style.display = "none"; 
            return false;
        },
        focus: function (event, ui) {
            event.preventDefault();
            //var name = ui.item.label.split(" - ");
            //$("#txtHost").val(name[0]);
        },
        change: function (event, ui) {
            if (!ui.item) {
                $('#btnClearHost').click();
            }
        },
        close: function (event, ui) {

        }

    });

}

function ClearAutoCompleteData() {

    $("#hfHostID").val("");
    $("#txtExtension").val("");
    $("#txtMeetingLocation").val("");


    $("#ddlSection").val("-1");
    $("#select2-ContentPlaceHolder1_Visits_ddlSection-container").text($("#ddlSection option:selected").text());

    $("#ddlDivisions").val("-1");
    $("#select2-ContentPlaceHolder1_Visits_ddlDivisions-container").text($("#ddlDivisions option:selected").text());

    $("#ddlBuildings").val("-1");
    $("#select2-ContentPlaceHolder1_Visits_ddlBuildings-container").text($("#ddlBuildings option:selected").text());

    $("#ddlFloor").val("-1");
    $("#select2-ContentPlaceHolder1_Visits_ddlFloor-container").text($("#ddlFloor option:selected").text());

}

function BulkComplete(sender, args) {
    var AllowSize = $('#hfDocSize').val();

    var UploadedFileName = args.get_fileName();
    var UploadedFileSize = args.get_length();

    var Status = 0;
    var FileExt = UploadedFileName.substring(UploadedFileName.lastIndexOf(".") + 1);

    if ((FileExt.toLowerCase() == "xlsx") || (FileExt.toLowerCase() == "xls") || (FileExt.toLowerCase() == "csv")) {
        Status = 1;
    }


    if (Status == 0) {
        $("#txtBulk").val("");
        ShowMessage("Invalid File Type", "error");
        return false;
    }

    if (UploadedFileSize > AllowSize) {
        $("#txtBulk").val("");
        ShowMessage("Invalid File Size", "error");
        return false;
    }
    var x = $("#FileVisitorBulk input[type=hidden]").val();
    $("#txtBulk").val(x);
    return true;
}

function txtFocus() {
    setTimeout(function () {
        $("#txtNameAr").focus();
    },
        1000);
}

function ReadEIDA() {
    GetEIDAData();

    if ($("#hfMasterLang").val() == 0) {
        var Name = GetNameEn().replace(/,/g, " ");
        Name = Name.replace(/ {2,}/g, ' ');
        $("#txtFullName").val(Name);

    }
    else {
        var Name = GetNameAr().replace(/,/g, " ");
        Name = Name.replace(/ {2,}/g, ' ');
        $("#txtFullName").val(Name);
    }
    $("#txtMobileNumber").val(GetPhone());
    $("#txtEmail").val(GetEmail());
    $("#txtSupplier").val(GetSponsorName());
    $("#imgVisitor").attr("src", "data:image/jpeg;base64," + GetPhoto());

    $("#txtIDNo").val(GetIDN());
    $("#txtIDNo").prop('readonly', true);

    $("#ddlNatinality").val(GetNationalityID());
    $("#select2-ddlNatinality-container").text($("#ddlNatinality option:selected").text());

    $("#ddlEvidenceType").val(1);
    $("#select2-ddlEvidenceType-container").text($("#ddlEvidenceType option:selected").text());

    var datepicker = $find("txtDocExpiryDate");
    datepicker.set_selectedDate(GetExpiryDate());

    $("#hfPhoto").val(GetPhoto());
    $("#hfSignature").val(GetSignature());
}

function ReadPassportData() {
    GetPassportData();

    if ($("#hfMasterLang").val() == 0) {
        var Name = GetNameEn().replace(/,/g, " ");
        Name = Name.replace(/ {2,}/g, ' ');
        $("#txtFullName").val(Name);

    }
    else {
        var Name = GetNameAr().replace(/,/g, " ");
        Name = Name.replace(/ {2,}/g, ' ');
        $("#txtFullName").val(Name);
    }
    $("#txtMobileNumber").val(GetPhone());
    $("#txtEmail").val(GetEmail());
    $("#txtSupplier").val(GetSponsorName());
    $("#imgVisitor").attr("src", "data:image/jpeg;base64," + GetPhoto());

    $("#txtIDNo").val(GetIDN());
    $("#txtIDNo").prop('readonly', true);

    $("#ddlNatinality").val(GetNationalityID());
    $("#select2-ddlNatinality-container").text($("#ddlNatinality option:selected").text());

    $("#ddlEvidenceType").val(1);
    $("#select2-ddlEvidenceType-container").text($("#ddlEvidenceType option:selected").text());

    var datepicker = $find("txtDocExpiryDate");
    datepicker.set_selectedDate(GetExpiryDate());

    $("#hfPhoto").val(GetPhoto());
    $("#hfSignature").val(GetSignature());
}

function OpenVisitSearch() {
    HideModalBackground();
    $('#divVisitorSearch').modal('show');
    $("#divVisitorSearch").appendTo("body");

}

function VisitorSearchByEmail() {
    var Lang = $("#hfMasterLang").val();

    $("#txtEmail").autocomplete({
        minLength: 3,
        source: function (request, response) {
            $.ajax({
                url: '../Services/AutoComplete.asmx/VisitorSearchByEmail',
                data: "{ 'VisitorEmail': '" + request.term + "','Lang':" + Lang + "}",
                dataType: "json",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    var jsonData = JSON.parse(data.d);
                    if (jsonData.length > 0) {


                        response($.map(jsonData, function (item) {
                            return {
                                value: ((item.BookID === 0) ? '' : item.BookID),
                                label: item.ArName1,
                                BookID: item.BookID,
                                IDNO: item.IDNO,
                                SponsorName: item.SponsorName,
                                MobileNo: item.MobileNo,
                                Email: item.Email,
                                Nationality: item.Nationality,
                                DocumentType: item.DocumentType,
                                IDExpiryDate: item.IDExpiryDate,
                                ImageBase64: item.ImageBase64

                            }
                        }))
                    }
                    else {

                        //If no records found, set the default "No match found" item with value -1.
                        response([{ label: ($("#hfMasterLang").val() == 0) ? 'No results found.' : 'لا يوجد نتائج', val: -1 }]);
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

            if (!(ui.item.val)) {
                var name = ui.item.label;//.split(" ");
                $("#txtFullName").val(name);
                $("#hfBookID").val(ui.item.BookID);
                $("#txtSupplier").val(ui.item.SponsorName);
                $("#ddlNatinality").val(ui.item.Nationality);
                $("#select2-ddlNatinality-container").text($("#ddlNatinality option:selected").text());
                $("#txtMobileNumber").val(ui.item.MobileNo);
                $("#txtEmail").val(ui.item.Email);
                $("#ddlEvidenceType").val(ui.item.DocumentType);
                $("#select2-ddlEvidenceType-container").text($("#ddlEvidenceType option:selected").text());
                $("#txtIDNo").val(ui.item.IDNO);


                if (ui.item.IDExpiryDate != null) {

                    var datepicker = $find("txtDocExpiryDate");
                    try {
                        datepicker.set_selectedDate(new Date(moment(ui.item.IDExpiryDate).format('MM/DD/YYYY')));
                    }
                    catch (e) {
                        cons.lo(e);
                    }

                }

                if ((ui.item.ImageBase64 != null) && (ui.item.ImageBase64 != '')) {
                    $("#hfPhoto").val(ui.item.ImageBase64);
                    $("#imgVisitor").attr("src", "data:image/jpeg;base64," + $("#hfPhoto").val());
                }
            }
            //document.getElementsByClassName("ui-autocomplete").style.display = "none"; 
            return false;
        },
        focus: function (event, ui) {

            event.preventDefault();

        },
        change: function (event, ui) {
            if (!ui.item) {

                //$("#txtFullName").val("");
                //$("#hfBookID").val("");
                //$("#txtSupplier").val("");
                //$("#ddlNatinality").val("-1");
                //$("#select2-ddlNatinality-container").text($("#ddlNatinality option:selected").text());
                //$("#txtMobileNumber").val("");
                //$("#txtEmail").val("");
                //$("#ddlEvidenceType").val("-1");
                //$("#select2-ddlEvidenceType-container").text($("#ddlEvidenceType option:selected").text());
                //$("#txtIDNo").val("");
            }
        },
        close: function (event, ui) {


        }

    });

}

function HostNotAvailableConfirmMessage() {

    if (Page_ClientValidate('SaveVisit')) {
        if ($("#hfHostAvailableStatus").val() == 0) {
            return confirm('Host not available, continue?');
        }
        else {
            return true;
        }
    }
    return false;
}

function hfEnableOtherDocumentsConfirmMessage() {

    if (Page_ClientValidate('SaveVisitor')) {
        if (($("#hfEnableOtherDocuments").val() == 0) && ($("#ddlEvidenceType").val() >= 3)) {
            return confirm('This visitor need to be approved by security, continue?');
        }
        else {
            return true;
        }
    }
    return false;
}