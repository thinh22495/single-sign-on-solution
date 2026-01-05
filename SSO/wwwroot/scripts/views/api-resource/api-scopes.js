$(function () {
    apiScopesInit();

    loadListApiScopesAvailable();
    loadListApiScopesAssigned();
})

apiScopesInit = () => {
    $("#form-search-as-available").on("submit", function (e) {
        e.preventDefault();
        loadListApiScopesAvailable();
    })
    $("#form-search-as-assigned").on("submit", function (e) {
        e.preventDefault();
        loadListApiScopesAssigned();
    })
}

loadListApiScopesAvailable = () => {
    $.fn.postData(ACT_APIRESOURCE_PV_LIST_APISCOPES_AVAILABLE, {
        keywords: $("#kw-as-available").val(),
        apiResourceId: $("#Id").val()
    }, res => {
        $("#as-available").html(res);
    });
}

loadListApiScopesAssigned = () => {
    $.fn.postData(ACT_APIRESOURCE_PV_LIST_APISCOPES_ASSIGNED, {
        keywords: $("#kw-as-assigned").val(),
        apiResourceId: $("#Id").val()
    }, res => {
        $("#as-assigned").html(res);
    });
}

assignApiScope = (scope) => {
    debugger
    $.fn.postData(ACT_APIRESOURCE_CREATE_SCOPE, {
        strScopes: scope,
        apiResourceId: $("#Id").val()
    }, res => {
        if (res.result == "success") {
            loadListApiScopesAvailable();
            loadListApiScopesAssigned();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}

unassignApiScope = (id) => {
    $.fn.postData(ACT_APIRESOURCE_DELETE_SCOPE, {
        strListIds: id
    }, res => {
        if (res.result == "success") {
            loadListApiScopesAvailable();
            loadListApiScopesAssigned();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}