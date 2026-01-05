$(function () {
    loadFormDetails();
    loadRedirectUris();
    loadLogoutUris();
    loadIdentityResources();
    loadProtectedResources();
    loadClientSecret();
    loadClientGrantType();
    loadTokenSettings();
})

_formInit = () => {
   
}

loadFormDetails = () => {
    $.fn.postData(ACT_CLIENT_PV_FORM_DETAILS, { id: $("#client-id").val() }, res => {
        $("#nav-details").html(res);
    });
}

loadRedirectUris = () => {
    $.fn.postData(ACT_CLIENT_PV_REDIRECT_URIS, { }, res => {
        $("#pills-redirect").html(res);
    });
}

loadLogoutUris = () => {
    $.fn.postData(ACT_CLIENT_PV_LOGOUT_URIS, { }, res => {
        $("#pills-logout").html(res);
    });
}

loadIdentityResources = () => {
    $.fn.postData(ACT_CLIENT_PV_IDENTITY_RESOURCES, { }, res => {
        $("#pills-identity-rsrc").html(res);
    });
}

loadProtectedResources = () => {
    $.fn.postData(ACT_CLIENT_PV_PROTECTED_RESOURCES, { }, res => {
        $("#pills-protected-rsrc").html(res);
    });
}

loadClientSecret = () => {
    $.fn.postData(ACT_CLIENT_PV_CLIENTSECRET, { }, res => {
        $("#pills-secret").html(res);
    });
}

loadClientGrantType = () => {
    $.fn.postData(ACT_CLIENT_PV_CLIENT_GRANT_TYPE, { id: $("#client-id").val() }, res => {
        $("#pills-grant-type").html(res);
    });
}

loadTokenSettings = () => {
    $.fn.postData(ACT_CLIENT_PV_TOKEN_SETTINGS, { id: $("#client-id").val() }, res => {
        $("#pills-token").html(res);
    });
}