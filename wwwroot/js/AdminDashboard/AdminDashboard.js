//$(document).ready(function () {
//    $("#departmentField").hide();

//    $("#addUserType").change(function () {
//        const type = $(this).val();
//        if (type === "Doctor") {
//            $("#departmentField").show();
//        } else {
//            $("#departmentField").hide();
//        }
//    });

//    $("#addUserForm").submit(function (e) {
//        e.preventDefault();
//        const payload = {
//            type: $("#addUserType").val(),
//            name: $("#addUserName").val(),
//            dept: $("#addUserDept").val(),
//            email: $("#addUserEmail").val(),
//            contact: $("#addUserContact").val(),
//            gender: $("#addUserGender").val(),
//            password: $("#addUserPassword").val()
//        };

//        $.post("/AdminDashboard/AddUser", payload, function (response) {
//            $("#addStatus").text(response.message);
//            $("#addUserForm")[0].reset();
//            $("#departmentField").hide();
//        });
//    });

//    $("#removeUserForm").submit(function (e) {
//        e.preventDefault();
//        const payload = {
//            type: $("#removeUserType").val(),
//            email: $("#removeUserEmail").val()
//        };

//        $.post("/AdminDashboard/RemoveUser", payload, function (response) {
//            $("#removeStatus").text(response.message);
//            $("#removeUserForm")[0].reset();
//        });
//    });

//    $("#departmentSelect").change(function () {
//        const dept = $(this).val();
//        $.get(`/AdminDashboard/GetDoctorsByDepartment?department=${dept}`, function (data) {
//            const $list = $("#doctorList");
//            $list.empty();
//            if (data.length > 0) {
//                data.forEach((doc) => {
//                    $list.append(`<tr><td>${doc.name}</td><td>${doc.appointments}</td></tr>`);
//                });
//                $("#doctorTable").show();
//            } else {
//                $("#doctorTable").hide();
//            }
//        });
//    });
//});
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

