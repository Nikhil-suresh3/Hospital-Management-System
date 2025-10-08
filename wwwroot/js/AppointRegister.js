
//document.addEventListener("DOMContentLoaded", function () {
//    const newUserRadio = document.getElementById("newUser");
//    const oldUserRadio = document.getElementById("oldUser");
//    const appointmentSection = document.getElementById("appointmentSection");
//    const oldUserFields = document.querySelector(".old-user-field");
//    const newUserFields = document.querySelector(".new-user-fields");
//    const timeSelect = document.getElementById("ScheduleTime");
//    const scheduleDateInput = document.getElementById("ScheduleDate");
//    const sessionRadios = document.querySelectorAll('input[name="session"]');
//    const consultationFeeInput = document.getElementById("consultationFee");
//    const appointmentForm = document.getElementById("appointmentForm");
//    const doctorSelect = document.getElementById("doctor");
//    const oldUserEmailInput = document.getElementById("patientEmail");
//    const departmentSelect = document.getElementById("department");

//    const timeSlots = {
//        Morning: ["08:00 AM", "08:30 AM", "09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM"],
//        Afternoon: ["12:00 PM", "12:30 PM", "01:00 PM", "01:30 PM", "02:00 PM", "02:30 PM"],
//        Evening: ["04:00 PM", "04:30 PM", "05:00 PM", "05:30 PM", "06:00 PM", "06:30 PM"]
//    };

//    const today = new Date().toISOString().split("T")[0];
//    scheduleDateInput.setAttribute("min", today);

//    function populateTimeSlots(session) {
//        timeSelect.innerHTML = '<option disabled selected>Select a time</option>';
//        if (timeSlots[session]) {
//            timeSlots[session].forEach(t => {
//                const opt = document.createElement("option");
//                opt.value = t;
//                opt.textContent = t;
//                timeSelect.appendChild(opt);
//            });
//        }
//    }

//    function handleSessionChange() {
//        const selectedSession = document.querySelector('input[name="session"]:checked');
//        const dateValue = scheduleDateInput?.value;
//        if (!dateValue) {
//            timeSelect.innerHTML = '<option disabled selected>Select a date first</option>';
//            return;
//        }
//        if (selectedSession && timeSlots[selectedSession.value]) {
//            populateTimeSlots(selectedSession.value);
//        } else {
//            timeSelect.innerHTML = '<option disabled selected>Select a session</option>';
//        }
//    }

//    sessionRadios.forEach(radio => radio.addEventListener("change", handleSessionChange));
//    scheduleDateInput.addEventListener("change", handleSessionChange);

//    newUserRadio.addEventListener("change", () => {
//        appointmentSection.style.display = "block";
//        newUserFields.style.display = "block";
//        oldUserFields.style.display = "none";
//        oldUserEmailInput.removeAttribute("required");
//        oldUserEmailInput.value = "";
//        consultationFeeInput.removeAttribute("readonly");
//        handleSessionChange();
//    });

//    oldUserRadio.addEventListener("change", () => {
//        appointmentSection.style.display = "block";
//        newUserFields.style.display = "none";
//        oldUserFields.style.display = "block";
//        oldUserEmailInput.setAttribute("required", "true");
//        consultationFeeInput.removeAttribute("readonly");
//        handleSessionChange();
//    });

//    appointmentForm.addEventListener("submit", function (e) {
//        console.log("Submit triggered");

//        const doctorId = doctorSelect.value;
//        const date = scheduleDateInput.value;
//        const session = document.querySelector("input[name='session']:checked")?.value;
//        const time = timeSelect.value;

//        if (!doctorId || !date || !session || !time) {
//            alert("Please complete all required fields.");
//            return;
//        }

//        e.preventDefault();

//        fetch(`/Appointment/CheckSlotAvailability?doctorId=${doctorId}&date=${date}&session=${session}&time=${encodeURIComponent(time)}`)
//            .then(res => res.json())
//            .then(data => {
//                if (data.exists) {
//                    alert("⚠️ This time slot is already booked for the selected doctor.");
//                } else {
//                    showConfirmationAndSubmit();
//                }
//            })
//            .catch(err => {
//                console.error("Error checking slot:", err);
//                alert("Something went wrong while checking availability.");
//            });
//    });

//    function formatDate(dateString) {
//        const date = new Date(dateString);
//        const day = String(date.getDate()).padStart(2, '0');
//        const month = String(date.getMonth() + 1).padStart(2, '0');
//        const year = date.getFullYear();
//        return `${day}:${month}:${year}`;
//    }

//    function formatTime(timeString) {
//        const [hourStr, minuteStr, period] = timeString.split(/[: ]/);
//        const hour = parseInt(hourStr, 10);
//        const minute = minuteStr;
//        return `${hour.toString().padStart(2, '0')}:${minute} ${period}`;
//    }

//    function showConfirmationAndSubmit() {
//        const age = document.getElementById("age")?.value || "N/A";
//        const gender = document.getElementById("gender")?.value || "N/A";
//        const department = departmentSelect?.value || "N/A";
//        const doctor = doctorSelect.selectedOptions[0]?.textContent || "N/A";
//        const session = document.querySelector("input[name='session']:checked")?.value || "N/A";
//        const rawDate = scheduleDateInput?.value || "N/A";
//        const rawTime = timeSelect?.value || "N/A";
//        const fee = consultationFeeInput?.value || "N/A";

//        const formattedDate = formatDate(rawDate);
//        const formattedTime = formatTime(rawTime);

//        const summary = `
//✅ Appointment Details
//🎂 Age: ${age}
//⚧ Gender: ${gender}
//🏥 Department: ${department}
//🩺 Doctor: ${doctor}
//📅 Date: ${formattedDate}
//🕒 Session: ${session}
//⏰ Time: ${formattedTime}
//💰 Fee: ₹${fee}
//`;

//        if (confirm(summary + "\n\nDo you want to confirm this appointment?")) {
//            appointmentForm.submit();
//        }
//    }

//    departmentSelect.addEventListener("change", function () {
//        const selectedDept = this.value;
//        doctorSelect.innerHTML = '<option disabled selected>Loading doctors...</option>';

//        fetch(`/Appointment/GetDoctorsByDepartment?department=${encodeURIComponent(selectedDept)}`)
//            .then(res => res.json())
//            .then(data => {
//                doctorSelect.innerHTML = '<option disabled selected>Select a doctor</option>';
//                data.forEach(doc => {
//                    const opt = document.createElement("option");
//                    opt.value = doc.doctorId;
//                    opt.textContent = doc.name;
//                    doctorSelect.appendChild(opt);
//                });
//            })
//            .catch(err => {
//                console.error("Error loading doctors:", err);
//                doctorSelect.innerHTML = '<option disabled selected>Error loading doctors</option>';
//            });
//    });

//    const selectedSession = document.querySelector('input[name="session"]:checked');
//    if (selectedSession && scheduleDateInput.value) {
//        handleSessionChange();
//    }
//});
document.addEventListener("DOMContentLoaded", function () {
    const newUserRadio = document.getElementById("newUser");
    const oldUserRadio = document.getElementById("oldUser");
    const appointmentSection = document.getElementById("appointmentSection");
    const oldUserFields = document.querySelector(".old-user-field");
    const newUserFields = document.querySelector(".new-user-fields");
    const timeSelect = document.getElementById("ScheduleTime");
    const scheduleDateInput = document.getElementById("ScheduleDate");
    const sessionRadios = document.querySelectorAll('input[name="session"]');
    const consultationFeeInput = document.getElementById("consultationFee");
    const appointmentForm = document.getElementById("appointmentForm");
    const doctorSelect = document.getElementById("doctor");
    const oldUserEmailInput = document.getElementById("patientEmail");
    const departmentSelect = document.getElementById("department");
    const contactInput = document.getElementById("contactNumber");

    const timeSlots = {
        Morning: ["08:00 AM", "08:30 AM", "09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM"],
        Afternoon: ["12:00 PM", "12:30 PM", "01:00 PM", "01:30 PM", "02:00 PM", "02:30 PM"],
        Evening: ["04:00 PM", "04:30 PM", "05:00 PM", "05:30 PM", "06:00 PM", "06:30 PM"]
    };

    const today = new Date().toISOString().split("T")[0];
    scheduleDateInput.setAttribute("min", today);

    function populateTimeSlots(session) {
        timeSelect.innerHTML = '<option disabled selected>Select a time</option>';
        if (timeSlots[session]) {
            timeSlots[session].forEach(t => {
                const opt = document.createElement("option");
                opt.value = t;
                opt.textContent = t;
                timeSelect.appendChild(opt);
            });
        }
    }

    function handleSessionChange() {
        const selectedSession = document.querySelector('input[name="session"]:checked');
        const dateValue = scheduleDateInput?.value;
        if (!dateValue) {
            timeSelect.innerHTML = '<option disabled selected>Select a date first</option>';
            return;
        }
        if (selectedSession && timeSlots[selectedSession.value]) {
            populateTimeSlots(selectedSession.value);
        } else {
            timeSelect.innerHTML = '<option disabled selected>Select a session</option>';
        }
    }

    sessionRadios.forEach(radio => radio.addEventListener("change", handleSessionChange));
    scheduleDateInput.addEventListener("change", handleSessionChange);

    newUserRadio.addEventListener("change", () => {
        appointmentSection.style.display = "block";
        newUserFields.style.display = "block";
        oldUserFields.style.display = "none";

        oldUserEmailInput.removeAttribute("required");
        oldUserEmailInput.value = "";

        newUserFields.querySelectorAll("input, select").forEach(el => {
            el.removeAttribute("disabled");
            el.setAttribute("required", "true");
        });

        consultationFeeInput.removeAttribute("readonly");
        handleSessionChange();
    });

    oldUserRadio.addEventListener("change", () => {
        appointmentSection.style.display = "block";
        newUserFields.style.display = "none";
        oldUserFields.style.display = "block";

        oldUserEmailInput.setAttribute("required", "true");

        newUserFields.querySelectorAll("input, select").forEach(el => {
            el.removeAttribute("required");
            el.setAttribute("disabled", "true");
            el.value = "";
        });

        consultationFeeInput.removeAttribute("readonly");
        handleSessionChange();
    });

    appointmentForm.addEventListener("submit", function (e) {
        const doctorId = doctorSelect.value;
        const date = scheduleDateInput.value;
        const session = document.querySelector("input[name='session']:checked")?.value;
        const time = timeSelect.value;

        const contactValue = contactInput?.value.trim();
        if (contactValue && !/^\d{10}$/.test(contactValue)) {
            alert("Please enter a valid 10-digit contact number.");
            e.preventDefault();
            return;
        }

        if (!doctorId || !date || !session || !time) {
            alert("Please complete all required fields.");
            e.preventDefault();
            return;
        }

        e.preventDefault();

        fetch(`/Appointment/CheckSlotAvailability?doctorId=${doctorId}&date=${date}&session=${session}&time=${encodeURIComponent(time)}`)
            .then(res => res.json())
            .then(data => {
                if (data.exists) {
                    alert("⚠️ This time slot is already booked for the selected doctor.");
                } else {
                    appointmentForm.submit();
                }
            })
            .catch(err => {
                console.error("Error checking slot:", err);
                alert("Something went wrong while checking availability.");
            });
    });

    departmentSelect.addEventListener("change", function () {
        const selectedDept = this.value;
        doctorSelect.innerHTML = '<option disabled selected>Loading doctors...</option>';
        consultationFeeInput.value = "300";

        fetch(`/Appointment/GetDoctorsByDepartment?department=${encodeURIComponent(selectedDept)}`)
            .then(res => res.json())
            .then(data => {
                doctorSelect.innerHTML = '<option disabled selected>Select a doctor</option>';
                data.forEach(doc => {
                    const opt = document.createElement("option");
                    opt.value = doc.doctorId;
                    opt.textContent = doc.name;
                    doctorSelect.appendChild(opt);
                });
            })
            .catch(err => {
                console.error("Error loading doctors:", err);
                doctorSelect.innerHTML = '<option disabled selected>Error loading doctors</option>';
            });
    });

    const selectedSession = document.querySelector('input[name="session"]:checked');
    if (selectedSession && scheduleDateInput.value) {
        handleSessionChange();
    }
});