
$(document).ready(function () {
    $("#departmentSelect").change(function () {
        const dept = $(this).val();
        $.get(`/AdminDashboard/GetDoctorsByDepartment?department=${dept}`, function (data) {
            const $list = $("#doctorList");
            $list.empty();
            if (data.length > 0) {
                data.forEach((doc) => {
                    $list.append(`<tr><td>${doc.name}</td><td>${doc.appointments}</td></tr>`);
                });
                $("#doctorTable").show();
            } else {
                $("#doctorTable").hide();
            }
        });
    });
});

