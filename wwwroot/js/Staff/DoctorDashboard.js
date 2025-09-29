$(document).ready(function () {
    $('#submitPatientBtn').click(function () {
        const patientName = $('#patientNameInput').val().trim();
        const doctorEmail = '@ViewBag.Doctor?.Email';

        if (!patientName) {
            alert("Please enter a patient name.");
            return;
        }

        $.ajax({
            url: '/Hospital/SubmitReport',
            method: 'POST',
            data: { patientName, doctorEmail },
            success: function (response) {
                if (response.success) {
                    $('#labReportSection').html(`
                        <div class="alert alert-success mt-3">
                            ${response.message}
                        </div>
                    `);
                    $('#patientModal').modal('hide');
                } else {
                    $('#labReportSection').html(`
                        <div class="alert alert-danger mt-3">
                            ${response.message}
                        </div>
                    `);
                }
            },
            error: function () {
                $('#labReportSection').html(`
                    <div class="alert alert-danger mt-3">
                        Something went wrong. Please try again.
                    </div>
                `);
            }
        });
    });

    $('#viewLabReports').click(function () {
        $('html, body').animate({
            scrollTop: $('#labReportSection').offset().top
        }, 600);
    });
});
