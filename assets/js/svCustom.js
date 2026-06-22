//$(function () {
//    var windowH = $(window).height();
//    var wrapperH = $('#wrapper').height();
//    if (windowH > wrapperH) {
//        $('#wrapper').css({ 'height': ($(window).height()) + 'px' });
//    }
//    $(window).resize(function () {
//        var windowH = $(window).height();
//        var wrapperH = $('#wrapper').height();
//        var differenceH = windowH - wrapperH;
//        var newH = wrapperH + differenceH;
//        var truecontentH = $('#truecontent').height();
//        if (windowH > truecontentH) {
//            $('#wrapper').css('height', (newH) + 'px');
//        }

//    })
//});


$(document).ready(function () {
    $("#ContentPlaceHolder1_Visits_txtHost").attr("placeholder", "Search by Name, Email, EmployeeID");
    var docHeight = $(window).height();
    var footerHeight = $('#footer').height();
    var footerTop = $('#footer').position().top + footerHeight;

    if (footerTop < docHeight) {
        $('#footer').css('margin-top', -11 + (docHeight - footerTop) + 'px');
    }
});




/** ******  collapse panel  *********************** **/
// Close ibox function
$('.close-link').click(function () {
    var content = $(this).closest('div.x_panel');
    content.remove();
});

// Collapse ibox function
$('.collapse-link').click(function () {
    var x_panel = $(this).closest('div.x_panel');
    var button = $(this).find('i');
    var content = x_panel.find('div.x_content');
    content.slideToggle(200);
    (x_panel.hasClass('fixed_height_390') ? x_panel.toggleClass('').toggleClass('fixed_height_390') : '');
    (x_panel.hasClass('fixed_height_320') ? x_panel.toggleClass('').toggleClass('fixed_height_320') : '');
    button.toggleClass('fa-chevron-up').toggleClass('fa-chevron-down');
    setTimeout(function () {
        x_panel.resize();
    }, 50);
});
/** ******  /collapse panel  *********************** **/







