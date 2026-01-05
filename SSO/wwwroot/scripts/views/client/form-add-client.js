$(function () {
    selectData();
    _formInit();
})

_formInit = () => {
    $("#form-client #btn-gen-secret").on("click", function () {
        let secret = $.fn.generateGuid();
        $("#ClientSecret").val(secret);  
    })
    $("#form-client #btn-gen-id").on("click", function () {
        let secret = $.fn.generateGuid();
        $("#ClientId").val(secret);  
    })
}

selectData = () => {
    $.fn.initSelect2("#form-client .select2");

    $.fn.singleSelect("#form-client #ProtectedResources", ACT_APISCOPE_SELECT, {})

    $.fn.singleSelect("#form-client #IdentityResources", ACT_IDENTITYRESOURCE_SELECT, {})
}