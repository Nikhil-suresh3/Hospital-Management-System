$(document).ready(function () {
    function isStrongPassword(password) {
        const hasMinLength = password.length >= 8;
        const hasUpper = /[A-Z]/.test(password);
        const hasLower = /[a-z]/.test(password);
        const hasNumber = /[0-9]/.test(password);
        const hasSpecial = /[!@#$%^&*(),.?":{}|<>]/.test(password);
        return hasUpper && hasLower && hasNumber && hasSpecial;
    }
    
    $("#loginForm").on("submit", function (e) {
        e.preventDefault();

        $(".form-control").removeClass("is-invalid");
        $("#emailError").text("");
        $("#passwordError").text("");

        const email = $("#email").val().trim();
        const password = $("#password").val().trim();
        let valid = true;

        if (email === "") {
            $("#email").addClass("is-invalid");
            $("#emailError").text("Email is required.");
            valid = false;
        }

        if (password === "") {
            $("#password").addClass("is-invalid");
            $("#passwordError").text("Password is required.");
            valid = false;
        } else if (!isStrongPassword(password)) {
            $("#password").addClass("is-invalid");
            $("#passwordError").text("Password must be strong.");
            valid = false;
        }

        if (valid) {
            this.submit(); // Let server handle login
        }
    });
});
