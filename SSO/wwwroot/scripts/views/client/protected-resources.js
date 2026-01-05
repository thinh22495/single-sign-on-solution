$(function () {
    protectedResourcesInit();

    loadListProtectedResourcesAvailable();
    loadListProtectedResourcesAssigned();
})

protectedResourcesInit = () => {
    $("#form-search-pr-available").on("submit", function (e) {
        e.preventDefault();
        loadListProtectedResourcesAvailable();
    })
    $("#form-search-pr-assigned").on("submit", function (e) {
        e.preventDefault();
        loadListProtectedResourcesAssigned();
    })
}

loadListProtectedResourcesAvailable = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_PROTECTEDRESOURCES_AVAILABLE, {
        keywords: $("#kw-pr-available").val(),
        clientId: $("#client-id").val()
    }, res => {
        $("#pr-available").html(res);
    });
}

loadListProtectedResourcesAssigned = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_PROTECTEDRESOURCES_ASSIGNED, {
        keywords: $("#kw-pr-assigned").val(),
        clientId: $("#client-id").val()
    }, res => {
        $("#pr-assigned").html(res);
    });
}

assignProtectedResource = (scope) => {
    $.fn.postData(ACT_CLIENT_CREATE_SCOPE, {
        strScopes: scope,
        clientId: $("#client-id").val()
    }, res => {
        if (res.result == "success") {
            loadListProtectedResourcesAvailable();
            loadListProtectedResourcesAssigned();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}

unassignProtectedResource = (id) => {
    $.fn.postData(ACT_CLIENT_DELETE_SCOPE, {
        strListIds: id
    }, res => {
        if (res.result == "success") {
            loadListProtectedResourcesAvailable();
            loadListProtectedResourcesAssigned();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}