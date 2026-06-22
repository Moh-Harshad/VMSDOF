$(document).ready(function () {
    setTimeout(function () {
        Refresh();
    }, 30000);

});


function pageLoad() {
    setTimeout(function () {
        Refresh();
    }, 30000);
}

function Refresh() {

    try {
        var UpdatePanel1 = $("#upLiveDashBoard").attr("id");
        if (UpdatePanel1 != null) {
            __doPostBack(UpdatePanel1, '');
        }
    }
    catch (e) {
        console.log(e);
    }
}