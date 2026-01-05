$(function () {
    identityResourcesInit();

    loadListIdentityResourcesAvailable();
    loadListIdentityResourcesAssigned();
})

identityResourcesInit = () => {
    $("#form-search-ir-available").on("submit", function (e) {
        e.preventDefault();
        loadListIdentityResourcesAvailable();
    })
    $("#form-search-ir-assigned").on("submit", function (e) {
        e.preventDefault();
        loadListIdentityResourcesAssigned();
    })
}

loadListIdentityResourcesAvailable = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_IDENTITYRESOURCES_AVAILABLE, {
        keywords: $("#kw-ir-available").val(),
        clientId: $("#client-id").val()
    }, res => {
        $("#ir-available").html(res);
    });
}

loadListIdentityResourcesAssigned = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_IDENTITYRESOURCES_ASSIGNED, {
        keywords: $("#kw-ir-assigned").val(),
        clientId: $("#client-id").val()
    }, res => {
        $("#ir-assigned").html(res);
    });
}

assignIdentityResource = (scope) => {
    debugger
    $.fn.postData(ACT_CLIENT_CREATE_SCOPE, {
        strScopes: scope,
        clientId: $("#client-id").val()
    }, res => {
        if (res.result == "success") {
            loadListIdentityResourcesAvailable();
            loadListIdentityResourcesAssigned();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}

unassignIdentityResource = (id) => {
    debugger
    $.fn.postData(ACT_CLIENT_DELETE_SCOPE, {
        strListIds: id
    }, res => {
        if (res.result == "success") {
            loadListIdentityResourcesAvailable();
            loadListIdentityResourcesAssigned();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}