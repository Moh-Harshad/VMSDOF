

function ShowBlackListConfirm(message) {
    Lobibox.confirm({
        msg: message,
        title: 'Notification',
        callback: function ($this, type, ev) {
            if (type == 'yes') {
                $("#btnCheckIn").click();

            }
            else {
                return false;
            }
            //Your code goes here
        }
    });
    return false;

}

function PrintCard(url, IsVisitorCardPrint) {

    if (IsVisitorCardPrint == '1') {
        window.open(url, 'popUpWindow', 'height=500,width=400,left=100,top=100,resizable=yes,scrollbars=yes,toolbar=yes,menubar=no,location=no,directories=no, status=yes');
    }
    window.location = "Dashboard.aspx";
}

function Dob_Popup() {
    $find("txtDob").showPopup();
}

function IssuDate_Popup() {
    $find("txtIssueDate").showPopup();
}

function ExpiryDate_Popup() {
    $find("txtExpiryDate").showPopup();
}

function SetFields() {
    ClearData();
    var docType = $("#ddlDocType").val();
    try {
        if (docType == 1) {
            $("#divCardNo").show();
            $("#btnRead").show();
            $("#divResidencyNumber").show();
            //ControlEnable(true);
            var datepicker = $find("txtExpiryDate");
            datepicker.set_minDate(new Date('01/01/1900'));

        }
        else if (docType == 2) {
            $("#divCardNo").hide();
            $("#btnRead").show();
            $("#divResidencyNumber").show();
            //ControlEnable(true);
            var datepicker = $find("txtExpiryDate");
            datepicker.set_minDate(new Date('01/01/1900'));

        }

        else if (docType == 3) {
            $("#divCardNo").hide();
            $("#btnRead").hide();
            $("#divResidencyNumber").hide();
            //ControlEnable(false);
            document.getElementById('txtDocNo').className = "form-control";
            document.getElementById('txtCardNo').className = "form-control";
            document.getElementById('txtCompany').className = "form-control";
            document.getElementById('txtNameAr').className = "form-control";
            document.getElementById('txtNameEn').className = "form-control";
            document.getElementById('txtResidencyNumber').className = "form-control";
            var datepicker = $find("txtExpiryDate");
            datepicker.set_minDate(new Date());
        }

    } catch (e) {
        console.log(e);
    }

}
function ReadData() {
    try {

        document.getElementById('divloading').style.height = document.body.scrollHeight;
        document.getElementById('divloading').style.display = "block";

        var docType = $("#ddlDocType").val();

        if (docType == 1) {
            GetEIDAData();
        }
        else if (docType == 2) {
            $("#divCardNo").hide();
            GetPassportData();
        }

        else if (docType == 3) {
            $("#divCardNo").hide();
        }

        $("#divCardNo").show();
        $("#txtDocNo").val(GetIDN());
        $("#txtCardNo").val(GetCardNumber());
        $("#txtResidencyNumber").val(GetResidencyNumber());
        $("#txtMobileNo").val(GetPhone());
        //$("#txtCompany").val(GetSponsorName());
        $("#txtNameEn").val(GetNameEn().replace(/,/g, " ").replace(/ +(?= )/g, ''));
        $("#txtNameAr").val(GetNameAr().replace(/,/g, " ").replace(/ +(?= )/g, ''));

        if (!GetNationalityID() || GetNationalityID() == undefined || GetNationalityID() == "" || GetNationalityID().length == 0 || GetNationalityID() == 0) {
            $("#ddlNationality").val(397);
            $("#select2-ddlNationality-container").text($("#ddlNationality option:selected").text());
        }

        else {
            $("#ddlNationality").val(GetNationalityID());
            $("#select2-ddlNationality-container").text($("#ddlNationality option:selected").text());
        }

        $("#ddlGender").val(GetSex());
        $("#select2-ddlGender-container").text($("#ddlGender option:selected").text());

        $("#hfPhoto").val(GetPhoto());
        $("#imgPhoto").attr("src", "data:image/jpeg;base64," + $("#hfPhoto").val());


        var ExpiryDate = $find("txtExpiryDate");
        ExpiryDate.set_selectedDate(GetExpiryDate());

        var IssueDate = $find("txtIssueDate");
        IssueDate.set_selectedDate(GetIssueDate());

        var DoB = $find("txtDob");
        DoB.set_selectedDate(GetDOB());


    } catch (e) {
        console.log(e);
    }
    finally {
        document.getElementById('divloading').style.display = "none";
    }

}

function ClearData() {

    $("#txtDocNo").val("");
    $("#txtCardNo").val("");
    $("#txtResidencyNumber").val("");
    //$("#txtCompany").val("");
    $("#txtNameEn").val("");
    $("#txtNameAr").val("");
    $("#txtMobileNo").val("");

    $("#ddlNationality").val("-1");
    $("#select2-ddlNationality-container").text($("#ddlNationality option:selected").text());

    $("#hfPhoto").val("");
    $("#imgPhoto").attr("src", "../assets/img/profileImg.jpg");

    $("#ddlGender").val("-1");
    $("#select2-ddlGender-container").text($("#ddlGender option:selected").text());

    var IssueDate = $find("txtIssueDate");
    IssueDate.set_selectedDate('');

    var DoB = $find("txtDob");
    DoB.set_selectedDate('');

    var datepicker = $find("txtExpiryDate");
    datepicker.set_selectedDate('');
}

function ControlEnable(Status) {

    $("#txtDocNo").prop('disabled', Status);
    $("#txtCardNo").prop('disabled', Status);
    $("#txtNameAr").prop('disabled', Status);
    $("#txtNameEn").prop('disabled', Status);
    $("#txtResidencyNumber").prop('disabled', Status);
    $("#ddlGender").prop('disabled', Status);

    var IssueDate = $find("txtIssueDate");
    IssueDate.set_enabled(!Status);

    var DoB = $find("txtDob");
    DoB.set_enabled(!Status);

    var datepicker = $find("txtExpiryDate");
    // datepicker.set_enabled(!Status);
}

function hfEnableOtherDocumentsConfirmMessage() {

    if (Page_ClientValidate('CheckIn')) {
        if (($("#hfEnableOtherDocuments").val() == 0) && ($("#ddlDocType").val() >= 3)) {
            return confirm('This visitor need to be approved by security, continue?');
        }
        else {
            return true;
        }
    }
    return false;
}
