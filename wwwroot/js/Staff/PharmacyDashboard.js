<script>
          // Navigation toggle


    $("#dashboardLink").click(function () {
        $("#dashboardSection").show();

    $("#cartSection, #profileSection").hide();
          });

    $("#cartLink").click(function () {
        $("#cartSection").show();

    $("#dashboardSection, #profileSection").hide();
          });

    $("#profileLink").click(function () {
        $("#profileSection").show();

    $("#dashboardSection, #cartSection").hide();
          });

    // Search filter

    $("#searchInput").on("keyup", function () {
            const value = $(this).val().toLowerCase();

    $("#medicineTable tbody tr").filter(function () {
        $(this).toggle($(this).text().toLowerCase().includes(value));
            });
          });

    // Bill generation

    $("#generateBill").click(function () {
        let total = 0;

    $("#billItems").empty();

    $(".medicine:checked").each(function () {
              const name = $(this).data("name");

    const price = parseInt($(this).data("price"));

    total += price;

    $(
    "#billItems"
    ).append(`<li class="list-group-item d-flex justify-content-between align-items-center">

        ${name}
        <span class="badge bg-primary rounded-pill">₹${price}</span>
    </li>`);
            });

            if (total > 0) {
        $("#totalAmount").text(total);

    $("#billSection").slideDown();
            } else {
        alert("Please select at least one medicine.");
            }
          });

    // Show payment options

    $("#makePayment").click(function () {
        $("#paymentSection").slideDown();
          });

    // Payment method handlers

    $("#cashBtn, #cardBtn").click(function () {
        alert("Payment Successful via " + $(this).text());
          });

    $("#upiBtn").click(function () {
        $("#scanner").slideDown();
          });

    $("#confirmPayment").click(function () {
        alert("Payment Successful via UPI");
          });
</script>
