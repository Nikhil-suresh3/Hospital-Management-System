$(document).ready(function () {
    $("#registrationForm").on("submit", function (e) {
        e.preventDefault();

        // Clear previous validation feedback
        $(".is-invalid").removeClass("is-invalid");
        $(".invalid-feedback").remove();

        let valid = true;

        // Collect input values
        const name = $("#name").val().trim();
        const contact = $("#contact").val().trim();
        const email = $("#email").val().trim();
        const dobInput = $("#dob").val();
        const dob = dobInput ? new Date(dobInput) : null;
        const today = new Date();
        const gender = $("#gender").val();
        const address = $("#address").val().trim();
        const password = $("#password").val();

        // Validation patterns
        const namePattern = /^[A-Za-z\s]+$/;
        const contactPattern = /^\d{10}$/;
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const passwordPattern = /^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{6,}$/;

        // Show error helper
        function showError(selector, message) {
            const input = $(selector);
            input.addClass("is-invalid");
            input.after(`<div class="invalid-feedback">${message}</div>`);
        }

        // Field validations
        if (!name || !namePattern.test(name)) {
            showError("#name", "Full name must contain only letters and spaces.");
            valid = false;
        }

        if (!contactPattern.test(contact)) {
            showError("#contact", "Contact must be exactly 10 digits.");
            valid = false;
        }

        if (!emailPattern.test(email)) {
            showError("#email", "Enter a valid email address.");
            valid = false;
        }

        if (!dobInput || dob >= today) {
            showError("#dob", "Enter a valid date of birth.");
            valid = false;
        }

        if (!gender) {
            showError("#gender", "Please select a gender.");
            valid = false;
        }

        if (!address) {
            showError("#address", "Address is required.");
            valid = false;
        }

        if (!passwordPattern.test(password)) {
            showError("#password", "Password must include uppercase, number, and special character.");
            valid = false;
        }

        // Submit if valid
        if (valid) {
            document.getElementById("registrationForm").submit();
        }
    });
});
