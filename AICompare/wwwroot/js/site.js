// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


$(document).ready(function() {
    $("#checkInBtn").click(function() {
        $.ajax({
            url: '/Home/CheckIn',
            type: 'POST',
            success: function(response) {
                if (response.success) {

                    $(".rewards-content h2").text(response.totalPoints + " Points");
                    $(".rewards-content .badge").text("Worth " + response.pointsValue);
                    

                    $("#checkInBtn").prop('disabled', true);
                    

                    alert(response.message);
                } else {
                    alert(response.message);
                }
            },
            error: function() {
                alert("Error Occurs.");
            }
        });
    });
});