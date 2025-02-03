const utility = () => {
    const makeAjaxRequest = (url, type, data, successCallback, errorCallback) => {
        $('#loadingIndicator').show();
        $.ajax({
            url: url,
            type: type,
            data: data,
            success: function (response) {
                $('#loadingIndicator').hide();
                successCallback(response);
            },
            error: (xhr, status, error) => {
                $('#loadingIndicator').hide();
                console.error("Ajax Error:", error);
                if (errorCallback) {
                    errorCallback(xhr, status, error);
                }
            }
        });
    };

    return {
        makeAjaxRequest
    };
};
