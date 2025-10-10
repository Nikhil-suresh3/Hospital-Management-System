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

    function isFutureTime(dateStr, timeStr) {
        const [hour, minute, period] = timeStr.match(/(\d+):(\d+)\s(AM|PM)/).slice(1);
        let hour24 = parseInt(hour);
        if (period === "PM" && hour24 !== 12) hour24 += 12;
        if (period === "AM" && hour24 === 12) hour24 = 0;

        const selectedDate = new Date(dateStr);
        const now = new Date();

        selectedDate.setHours(hour24, parseInt(minute), 0, 0);
        return selectedDate > now;
    }

    function populateTimeSlots(session) {
        timeSelect.innerHTML = '<option disabled selected>Select a time</option>';
        const dateValue = scheduleDateInput.value;

        if (timeSlots[session]) {
            let hasValidSlot = false;
            timeSlots[session].forEach(t => {
                if (dateValue && isFutureTime(dateValue, t)) {
                    const opt = document.createElement("option");
                    opt.value = t;
                    opt.textContent = t;
                    timeSelect.appendChild(opt);
                    hasValidSlot = true;
                }
            });

            if (!hasValidSlot) {
                timeSelect.innerHTML = '<option disabled selected>No available future slots</option>';
            }
        }
    }

    function handleSessionChange() {
        const dateValue = scheduleDateInput?.value;
        if (!dateValue) {
            timeSelect.innerHTML = '<option disabled selected>Select a date first</option>';
            return;
        }

        // Disable sessions with no future slots
        sessionRadios.forEach(radio => {
            const hasFutureSlot = timeSlots[radio.value].some(t => isFutureTime(dateValue, t));
            radio.disabled = !hasFutureSlot;

            const label = document.querySelector(`label[for="${radio.id}"]`);
            if (label) label.style.opacity = hasFutureSlot ? "1" : "0.5";
        });

        const selectedSession = document.querySelector('input[name="session"]:checked');
        if (selectedSession && !selectedSession.disabled) {
            populateTimeSlots(selectedSession.value);
        } else {
            timeSelect.innerHTML = '<option disabled selected>Select a valid session</option>';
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
