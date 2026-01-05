$(function () {
    loadApiScopes();
})

loadApiScopes = () => {
    $.fn.postData(ACT_APIRESOURCE_PV_API_SCOPES, { }, res => {
        $("#api-scopes").html(res);
    });
}