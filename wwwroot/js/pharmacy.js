// Sidebar Navigation (if using client-side toggling)
$(document).ready(function () {
    $(".sidebar a").click(function () {
        $(".sidebar a").removeClass("active");
        $(this).addClass("active");
    });
});

// Expiry Alert (Dashboard)
$(function () {
    const expiringCount = parseInt($("#expiringCount").text());
    if (expiringCount > 0) {
        $("#expiringCount").addClass("text-warning fw-bold");
    }
});

// Profile Save Feedback
$("#profileForm").on("submit", function (e) {
    e.preventDefault();

    // Simulate save
    $("#profileMessage").removeClass("d-none").slideDown();

    setTimeout(() => {
        $("#profileMessage").slideUp();
    }, 3000);
});

// Add/Edit Medicine Validation Feedback
$("form").on("submit", function () {
    $("input, select").each(function () {
        if (!this.checkValidity()) {
            $(this).addClass("is-invalid");
        } else {
            $(this).removeClass("is-invalid").addClass("is-valid");
        }
    });

});
$(".payment-option").on("click", function () {
    const method = $(this).data("method");
    $("#paymentMethod").val(method);
    $(".payment-option").removeClass("active");
    $(this).addClass("active");
});

