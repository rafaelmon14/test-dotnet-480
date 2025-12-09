$(document).ready(function () {
    // Set current year in footer
    $('#currentYear').text(new Date().getFullYear());

    // Initialize page after data is loaded
    initializePage();

    // Window resize handler
    $(window).resize(handleResize);

    // Error modal handlers
    $('#retryButton').click(function () {
        location.reload();
    });

    $('#closeErrorButton').click(function () {
        $('#errorModal').hide();
    });
});

function initializePage() {
    // Hide loading modal and show main content after a short delay
    setTimeout(function () {
        $('#loadingModal').fadeOut(300, function () {
            $('#mainContent').fadeIn(300);

            // Add animation to table rows
            $('.data-table tbody tr').each(function (index) {
                $(this).delay(index * 50).css('opacity', 0).animate({
                    opacity: 1
                }, 300);
            });

            // Add animation to summary items
            $('.summary-item').each(function (index) {
                $(this).delay(index * 100).css({
                    'opacity': 0,
                    'transform': 'translateY(20px)'
                }).animate({
                    'opacity': 1,
                    'transform': 'translateY(0)'
                }, 300);
            });
        });
    }, 1000); // Simulate loading time
}

function handleResize() {
    // Adjust table width on window resize
    var table = $('#userAgentTable');
    var containerWidth = $('.table-responsive').width();
    table.width(containerWidth);

    // Update any responsive elements
    if ($(window).width() < 768) {
        $('body').addClass('mobile-view');
    } else {
        $('body').removeClass('mobile-view');
    }
}

function showError(message) {
    $('#errorMessage').text(message);
    $('#loadingModal').hide();
    $('#errorModal').show();
}

// Global error handler
window.onerror = function (msg, url, lineNo, columnNo, error) {
    console.error('Error: ' + msg + '\nURL: ' + url + '\nLine: ' + lineNo);

    // Show user-friendly error message
    showError('An unexpected error occurred. Please try refreshing the page.');
    return false;
};

// Handle AJAX errors
$(document).ajaxError(function (event, jqxhr, settings, thrownError) {
    console.error('AJAX Error: ' + thrownError);
    showError('Connection error. Please check your internet connection.');
});