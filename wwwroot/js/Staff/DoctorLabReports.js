$(document).ready(function () {
    $('#searchReportsBtn').click(function () {
        const query = $('#patientSearchInput').val().trim();
        const doctorEmail = $('#doctorEmail').val();

        if (!query) {
            alert("Please enter a patient name or ID.");
            return;
        }

        $.ajax({
            url: '/Hospital/FetchLabReports',
            method: 'POST',
            data: { query: query, doctorEmail: doctorEmail },
            success: function (response) {
                if (response.success && response.reports.length > 0) {
                    let html = '';
                    response.reports.forEach(report => {
                        html += `
                            <div class="report-card">
                                <h5>Report ID: ${report.reportId}</h5>
                                <div class="meta">Patient: ${report.patientName}</div>
                                <div class="meta">Test Type: ${report.testType}</div>
                                <div class="meta">Doctor: Dr. ${report.doctorName}</div>
                                <div class="meta">File: ${report.reportFile}</div>
                            </div>
                        `;
                    });
                    $('#reportResults').html(html);
                } else {
                    $('#reportResults').html(`<div class="alert alert-warning">No reports found for "${query}".</div>`);
                }
            },
            error: function () {
                $('#reportResults').html(`<div class="alert alert-danger">Something went wrong. Please try again.</div>`);
            }
        });
    });
});
