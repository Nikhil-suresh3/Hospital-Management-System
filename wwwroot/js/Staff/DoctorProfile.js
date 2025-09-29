$(document).ready(function () {
    console.log("DoctorProfile page loaded.");

    $("form").on("submit", function () {
        const specialization = $("#Specialization").val().trim();
        const contact = $("#User_Contact").val().trim();

        if (!specialization || !contact) {
            alert("Please fill out all fields before submitting.");
            return false;
        }
    });
});
