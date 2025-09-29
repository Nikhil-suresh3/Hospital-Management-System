$(document).ready(function () {
    $(".delete-user").click(function () {
        const email = $(this).data("email");
        if (confirm("Are you sure you want to delete this patient?")) {
            $.post("/AdminDashboard/DeleteUser", { email }, function (response) {
                alert(response.message);
                location.reload();
            });
        }
    });
});
