$(document).ready(function () {
    const isEdit = window.location.href.includes("email=");

    // Show/hide department field based on role
    if ($("#role").val() !== "Doctor") {
        $("#deptField").hide();
    }

    $("#role").change(function () {
        if ($(this).val() === "Doctor") {
            $("#deptField").show();
        } else {
            $("#deptField").hide();
        }
    });

    // Form submission
    $("#staffForm").submit(function (e) {
        e.preventDefault();

        const contact = $("#contact").val();
        if (!/^\d{10}$/.test(contact)) {
            alert("Contact number must be exactly 10 digits.");
            return;
        }

        const passwordField = $("#password");
        if (passwordField.length > 0) {
            const password = passwordField.val();
            const passwordRegex = /^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$/;
            if (!passwordRegex.test(password)) {
                alert("Password must be at least 8 characters, include 1 uppercase letter, 1 number, and 1 special character.");
                return;
            }
        }

        const payload = {
            name: $("#name").val(),
            email: $("#email").val(),
            contact: $("#contact").val(),
            gender: $("#gender").val(),
            role: $("#role").val(),
            dept: $("#dept").val()
        };

        if (passwordField.length > 0) {
            payload.password = passwordField.val();
        }

        const url = isEdit ? "/AdminDashboard/UpdateStaff" : "/AdminDashboard/AddUser";

        $.post(url, payload, function (response) {
            alert(response.message);
            window.location.href = "/AdminDashboard/StaffList";
        });
    });

    // Delete user
    $(".delete-user").click(function () {
        const email = $(this).data("email");
        if (confirm("Are you sure you want to delete this user?")) {
            $.post("/AdminDashboard/DeleteUser", { email }, function (response) {
                alert(response.message);
                location.reload();
            });
        }
    });
});
