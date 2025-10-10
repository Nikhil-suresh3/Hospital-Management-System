document.addEventListener("DOMContentLoaded", function () {
    console.log("PatientHistory page loaded.");

    // Use .on("mouseenter") and .on("mouseleave") instead of .hover()
    $(".list-group-item")
        .on("mouseenter", function () {
            $(this).addClass("bg-light");
        })
        .on("mouseleave", function () {
            $(this).removeClass("bg-light");
        });

    // Table row click toggle
    $("table").on("click", "tr", function () {
        $(this).toggleClass("table-active");
    });
});
