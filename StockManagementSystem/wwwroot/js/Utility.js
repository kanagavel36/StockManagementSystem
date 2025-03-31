const utility = () => {
    const makeAjaxRequest = (url, type, data, successCallback, errorCallback) => {
        $('#loadingIndicator').show();
        try {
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
        } catch (e) {
            $('#loadingIndicator').hide();
            console.error("Unexpected error in makeAjaxRequest:", e);
        } finally {
            $('#loadingIndicator').hide();
        }
    };

    return {
        makeAjaxRequest
    };
};
