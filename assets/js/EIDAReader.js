var NameEN;
var NameAr;

var NationalityEn;
var NationalityAr;
var NationalityID;

var MotherNameEn;
var MotherNameAr;

var TitleEn;
var TitleAr;

var IDN;
var CardNumber;
var IssueDate;
var ExpiryDate;

var IDType;
var Sex;
var DOB;
var MaritalStatus;

var Occupation;
var OccupationField;
var FamilyID;
var HusbandIDN;

var SponsorType;
var SponsorName;
var SponsorNumber;
var ResidencyType;
var ResidencyNumber;
var ResidencyExpiry;
var Photo;
var Signature;

var AreaCode;
var AreaDescEn;
var AreaDescAr;

var CityCode;
var CityDescEn;
var CityDescAr;

var Email;

var PassportNo;
var PassportIssueDate;
var PassportExpireDate;
var PassportCountry;
var PassportCountryDescEn;
var PassportCountryDescAr;

var Phone;

var FlatNo;
var LocationCode;
var POBox;
var StreetEn;
var StreetAr;

var Department;
var icount;
var Accompanied;
var OtherId;
var OtherIDType;

function GetNameEn() {
    return NameEN;
}
function GetNameAr() {
    return NameAr;
}

function GetNationalityEn() {
    return NationalityEn;
}
function GetNationalityAr() {
    return NationalityAr;
}
function GetNationalityID() {
    return NationalityID;
}

function GetMotherNameAr() {
    return MotherNameAr;
}

function GetMotherNameEn() {
    return MotherNameEn;
}

function GetTitleEn() {
    return TitleEn;
}

function GetTitleAr() {
    return TitleAr;
}

function GetIDN() {
    return IDN;
}
function GetCardNumber() {
    return CardNumber;
}

function GetIssueDate() {
    try {
        return new Date(DateFormat(IssueDate));
    }
    catch (e) {
        console.log(e);
        return "";
    }

}
function GetExpiryDate() {
    try {
        return new Date(DateFormat(ExpiryDate));
    }
    catch (e) {
        console.log(e);
        return "";
    }
}

function GetIDType() {
    return IDType;
}
function GetSex() {
    return Sex;
}

function GetDOB() {
    try {
        return new Date(DateFormat(DOB));
    }
    catch (e) {
        console.log(e);
        return "";
    }
}
function GetMaritalStatus() {
    return MaritalStatus;
}

function GetOccupation() {
    return Occupation;
}
function GetOccupationField() {
    return OccupationField;
}

function GetFamilyID() {
    return FamilyID;
}
function GetHusbandIDN() {
    return HusbandIDN;
}

function GetSponsorType() {
    return SponsorType;
}
function GetSponsorName() {
    return SponsorName;
}

function GetSponsorNumber() {
    return SponsorNumber;
}
function GetResidencyType() {
    return ResidencyType;
}

function GetResidencyNumber() {
    return ResidencyNumber;
}
function GetResidencyExpiry() {
    try {
        return new Date(ResidencyExpiry).ddMMyyyy();
    }
    catch (e) {
        console.log(e);
        return "";
    }
}

function GetPhoto() {
    return Photo;
}
function GetSignature() {
    return Signature;
}

function GetAreaCode() {
    return AreaCode;
}
function GetAreaDescEn() {
    return AreaDescEn;
}

function GetAreaDescAr() {
    return AreaDescAr;
}
function GetCityCode() {
    return CityCode;
}

function GetCityDescEn() {
    return CityDescEn;
}
function GetCityDescAr() {
    return CityDescAr;
}

function GetEmail() {
    return Email;
}
function GetPassportNo() {
    return PassportNo;
}

function GetPassportIsuueDate() {
    try {
        return new Date(PassportIssueDate).ddMMyyyy();
    }
    catch (e) {
        console.log(e);
        return "";
    }

}
function GetPassportExpireDate() {
    try {
        return new Date(PassportExpireDate).ddMMyyyy();
    }
    catch (e) {
        console.log(e);
        return "";
    }

}

function GetPassportCountry() {
    return PassportCountry;
}

function GetPassportCountryDescEn() {
    return PassportCountryDescEn;
}
function GetPassportCountryDescAr() {
    return PassportCountryDescAr;
}

function GetPhone() {
    //if (Phone.length > 0) {
    //    Phone = Phone.replace("971", "0");
    //    Phone = Phone.replace("+", "");
    //}
    return Phone;
}
function GetFlatNo() {
    return FlatNo;
}

function GetLocationCode() {
    return LocationCode;
}
function GetPOBox() {
    return POBox;
}

function GetStreetEn() {
    return StreetEn;
}
function GetStreetAr() {
    return StreetAr;
}

Date.prototype.ddMMyyyy = function () {
    var yyyy = this.getFullYear().toString();
    var mm = (this.getMonth() + 1).toString(); // getMonth() is zero-based         
    var dd = this.getDate().toString();

    return (dd[1] ? dd : "0" + dd[0]) + '/' + (mm[1] ? mm : "0" + mm[0]) + '/' + yyyy;
};

function DateFormat(date) {
    //if (moment(date, 'MM/DD/YYYY', true).isValid() == true) {

    //    return date;
    //}


    var arr = date.split("/");
    var d = arr[0];
    var m = arr[1];
    var y = arr[2];
    var newDate = m + "/" + d + "/" + y;
    return newDate;

}

function PassportDateFormat(date) {


    var arr = date.split("-");
    var y = arr[0];
    var m = arr[1];
    var d = arr[2];

    return m + "/" + d + "/" + y;
}

function GetEIDAData() {
    try {
        $.ajax({
            async: false,
            type: 'GET',
            url: 'http://localhost:8000/getCardData',
            success: function (d) {
                var mydata = JSON.parse(d);
                mydata.idType = 1;
                SaveEIDAData(mydata);

                NameEN = mydata.fullName;
                NameAr = mydata.arabicFullName;

                MotherNameEn = mydata.motherFullName;
                MotherNameAr = mydata.motherFullName_ar;

                TitleEn = mydata.title;
                TitleAr = mydata.title;

                IDN = mydata.idNumber;
                CardNumber = mydata.cardNumber;
                IssueDate = mydata.issueDate;
                ExpiryDate = mydata.expiryDate;

                IDType = mydata.idType;
                Sex = mydata.sex;
                DOB = mydata.dateOfBirth;
                MaritalStatus = mydata.maritalStatus;

                Occupation = mydata.occupation;
                OccupationField = mydata.occupationField;
                FamilyID = mydata.familyID;
                HusbandIDN = mydata.husbandIDN;

                SponsorType = mydata.sponsorType;
                SponsorName = mydata.sponsorName;
                //SponsorNumber = mydata.SponsorNumber;
                ResidencyType = mydata.residencyType;
                ResidencyNumber = mydata.residencyNumber;
                ResidencyExpiry = mydata.residencyExpiryDate;
                Photo = mydata.photography;
                Signature = mydata.holderSignatureImage;

                AreaCode = mydata.homeAddressAreaCode;
                AreaDescEn = mydata.homeAddressAreaDesc;
                AreaDescAr = mydata.homeAddressAreaDesc_ar;

                CityCode = mydata.homeAddressCityCode;
                CityDescEn = mydata.homeAddressCityDesc;
                CityDescAr = mydata.homeAddressCityDesc_ar;

                Email = mydata.homeAddressEmail;

                PassportNo = mydata.passportNumber;
                PassportIssueDate = mydata.passportIssueDate;
                PassportExpireDate = mydata.passportExpiryDate;
                PassportCountry = mydata.passportCountry;
                PassportCountryDescEn = mydata.passportCountryDesc;
                PassportCountryDescAr = mydata.passportCountryDesc_ar;

                Phone = mydata.homeAddressMobilePhoneNo;

                FlatNo = mydata.homeAddressFlatNo;
                LocationCode = mydata.homeAddressLocationCode;
                POBox = mydata.homeAddressPOBox;
                StreetEn = mydata.homeAddressStreet;
                StreetAr = mydata.homeAddressStreet_ar;
                GetNationalityByNatCode(mydata.nationalityCode);
            }
        });

    }
    catch (ex) {
        alert(ex);
    }

}

function GetPassportData() {
    const person = new Object();


    try {
        $.ajax({
            async: false,
            type: 'GET',
            url: 'http://localhost:8001/getDocumentData',
            success: function (d) {

                var mydata = JSON.parse(d);
                GetNationalityByNatCode(mydata.MrzNationality);
                GetPassportIssuePlace(mydata.MrzIssueCountry);

                person.idNumber = mydata.MrzDocumentNumber;
                person.passportNumber = mydata.MrzDocumentNumber;
                person.photography = mydata.photoColor;
                person.fullName = mydata.MrzGivenname + " " + mydata.MrzSurname;
                person.arabicFullName = mydata.MrzGivenname + " " + mydata.MrzSurname;
                person.sex = mydata.MrzSex;
                person.expiryDate = PassportDateFormat(mydata.MrzExpiryDate);
                person.dateOfBirth = PassportDateFormat(mydata.MrzBirthDate);
                person.nationality = NationalityEn;
                person.arabicNationality = NationalityAr;
                person.idType = 2;
                person.photographySignature = mydata.DocumentColor;
                SaveEIDAData(person);

                DocumentPhoto = mydata.DocumentColor;
                IDN = mydata.MrzDocumentNumber;
                Photo = mydata.photoColor;
                NameEN = mydata.MrzGivenname + " " + mydata.MrzSurname;
                NameAr = mydata.MrzGivenname + " " + mydata.MrzSurname;
                Sex = mydata.MrzSex;
                ExpiryDate = PassportDateFormat(mydata.MrzExpiryDate);
                DOB = PassportDateFormat(mydata.MrzBirthDate);

            }
        });


    }
    catch (ex) {
        alert(ex);
    }

}

function GetNationalityByNatCode(NatCode) {

    try {
        $.ajax({
            async: false,
            type: 'POST',
            url: '../Services/EIDAService.asmx/GatNationalityByNatCode',
            data: "{NatCode:'" + NatCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                var mydata = jQuery.parseJSON(response.d);
                if (mydata !== undefined && mydata.length > 0) {
                    NationalityEn = mydata[0].Desc_En;
                    NationalityAr = mydata[0].Desc_Ar;
                    NationalityID = mydata[0].NatID;
                }

            }
        });

    }
    catch (ex) {
        alert(ex);
    }

}

function GetPassportIssuePlace(NatCode) {

    try {
        $.ajax({
            async: false,
            type: 'POST',
            url: '../Services/EIDAService.asmx/GatNationalityByNatCode',
            data: "{NatCode:'" + NatCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                var mydata = jQuery.parseJSON(response.d);
                if (mydata !== undefined && mydata.length > 0) {
                    PassportCountryDescEn = mydata[0].Desc_En;
                    PassportCountryDescAr = mydata[0].Desc_Ar;
                }

            }
        });

    }
    catch (ex) {
        alert(ex);
    }

}
function SaveEIDAData(obj) {

    try {

        var data = JSON.stringify(obj);
        var data2 = "{obj:'" + data + "'}";
        $.ajax({
            async: false,
            type: 'POST',
            url: '../Services/EIDAService.asmx/SaveEIDAData',
            data: data2,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                console.log("EIDA data saved");
            }


        });

    }

    catch (ex) {
        alert(ex);
    }

}
