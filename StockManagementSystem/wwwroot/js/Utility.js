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

    const makeAjaxRequestForFileUpload = (url, type, data, successCallback, errorCallback) => {
        $('#loadingIndicator').show();
        try {
            $.ajax({
                url: url,
                type: type,
                data: data,
                processData: false,  // To prevent jQuery from automatically transforming the data into a query string.
                contentType: false,  // To allow FormData to handle content-type.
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
        }
    };

    return {
        makeAjaxRequest,
        makeAjaxRequestForFileUpload
    };
};
