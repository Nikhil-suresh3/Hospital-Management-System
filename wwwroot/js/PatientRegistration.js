$(document).ready(function () {
    $("#registrationForm").on("submit", function (e) {
        e.preventDefault();

        $(".is-invalid").removeClass("is-invalid");
        $(".invalid-feedback").remove();

        let valid = true;

        const name = $("#FullName").val()?.trim();
        const contact = $("#Contact").val()?.trim();
        const email = $("#Email").val()?.trim();
        const dobInput = $("#DateOfBirth").val();
        const dob = dobInput ? new Date(dobInput) : null;
        const today = new Date();
        const gender = $("#Gender").val();
        const address = $("#Address").val()?.trim();
        const password = $("#Password").val();

        const namePattern = /^[A-Za-z\s]+$/;
        const contactPattern = /^\d{10}$/;
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const passwordPattern = /^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{6,}$/;

        function showError(selector, message) {
            const input = $(selector);
            input.addClass("is-invalid");
            input.after(`<div class="invalid-feedback">${message}</div>`);
        }

        if (!name || !namePattern.test(name)) {
            showError("#FullName", "Full name must contain only letters and spaces.");
            valid = false;
        }

        if (!contact || !contactPattern.test(contact)) {
            showError("#Contact", "Contact must be exactly 10 digits.");
            valid = false;
        }

        if (!email || !emailPattern.test(email)) {
            showError("#Email", "Enter a valid email address.");
            valid = false;
        }

        if (!dobInput || dob >= today) {
            showError("#DateOfBirth", "Enter a valid date of birth.");
            valid = false;
        }

        if (!gender) {
            showError("#Gender", "Please select a gender.");
            valid = false;
        }

        if (!address) {
            showError("#Address", "Address is required.");
            valid = false;
        }

        if (!password || !passwordPattern.test(password)) {
            showError("#Password", "Password must include uppercase, number, and special character.");
            valid = false;
        }

        if (valid) {
            this.submit();
        }
    });
});
