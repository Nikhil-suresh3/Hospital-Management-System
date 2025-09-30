$(document).ready(function () {
    $('#searchReportsBtn').click(function () {
        const query = $('#patientSearchInput').val().trim();
        const doctorEmail = $('#doctorEmail').val();

        if (!query) {
            alert("Please enter a patient name or ID.");
            return;
        }

        // Show spinner and clear previous results
        $('#loadingSpinner').show();
        $('#reportResults').empty();

        $.ajax({
            url: '/Hospital/FetchLabReports',
            method: 'POST',
            data: { query: query, doctorEmail: doctorEmail },
            success: function (response) {
                $('#loadingSpinner').hide();

                if (response.success && response.reports.length > 0) {
                    let html = `<div class="mb-2 text-muted">Showing ${response.reports.length} report(s)</div>`;
                    response.reports.forEach(report => {
                        html += `
                            <div class="report-card mb-3 p-3 border rounded shadow-sm">
                                
                                <div class="meta">Patient: ${report.patientName}</div>
                                <div class="meta">Test Type: ${report.testType}</div>
                                <div class="meta">Doctor: Dr. ${report.doctorName}</div>
                                <div class="meta">
                                    File: <a href="${report.fileLink}" target="_blank" class="btn btn-sm btn-outline-primary">View PDF</a>
                                </div>
                            </div>
                        `;
                    });
                    $('#reportResults').html(html);
                } else {
                    $('#reportResults').html(`<div class="alert alert-warning">No reports found for "<strong>${query}</strong>".</div>`);
                }
            },
            error: function () {
                $('#loadingSpinner').hide();
                $('#reportResults').html(`<div class="alert alert-danger">Something went wrong. Please try again.</div>`);
            }
        });
    });
});
