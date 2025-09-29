$(document).ready(function () {
    const isEdit = window.location.href.includes("email=");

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

    $("#staffForm").submit(function (e) {
        e.preventDefault();

        const payload = {
            name: $("#name").val(),
            email: $("#email").val(),
            contact: $("#contact").val(),
            gender: $("#gender").val(),
            role: $("#role").val(),
            dept: $("#dept").val()
        };

        // Include password only if field exists (i.e., in Add mode)
        const passwordField = $("#password");
        if (passwordField.length > 0) {
            payload.password = passwordField.val();
        }

        const url = isEdit ? "/AdminDashboard/UpdateStaff" : "/AdminDashboard/AddUser";

        $.post(url, payload, function (response) {
            alert(response.message);
            window.location.href = "/AdminDashboard/StaffList";
        });
    });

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
