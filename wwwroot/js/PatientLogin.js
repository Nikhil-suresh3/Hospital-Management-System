$(document).ready(function () {
    $("#patientLoginForm").on("submit", function (e) {
        let email = $("#email").val().trim();
        let password = $("#password").val().trim();

        // Clear previous messages
        $("#emailError").text("");
        $("#passwordError").text("");

        let valid = true;

        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (email === "") {
            $("#emailError").text("Email is required.");
            valid = false;
        } else if (!emailPattern.test(email)) {
            $("#emailError").text("Enter a valid email address.");
            valid = false;
        }

        if (password === "") {
            $("#passwordError").text("Password is required.");
            valid = false;
        }

        if (!valid) {
            e.preventDefault(); // prevent form submission if invalid
        }
    });
});
