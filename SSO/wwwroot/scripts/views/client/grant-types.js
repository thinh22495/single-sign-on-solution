saveGrantType = () => {
    let data = $.fn.serializeObject($("#form-grant-type"));
    data.ClientId = $("#client-id").val();

    let formData = new FormData();
    for (var prop in data) {
        formData.append(prop, data[prop] ? data[prop] : "");
    }

    $.fn.postFormData(ACT_CLIENT_CREATE_GRANT_TYPE, formData, res => {
        $.fn.toastrMessage(res.message, "", res.result);
    })
}