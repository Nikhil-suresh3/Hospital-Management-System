$(document).ready(function () {
    console.log("PatientHistory page loaded.");

    $(".list-group-item").hover(function () {
        $(this).addClass("bg-light");
    }, function () {
        $(this).removeClass("bg-light");
    });

    $("table").on("click", "tr", function () {
        $(this).toggleClass("table-active");
    });
});
