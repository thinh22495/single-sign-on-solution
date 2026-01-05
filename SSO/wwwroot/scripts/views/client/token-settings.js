saveToken = () => {
    let data = $.fn.serializeObject($("#form-token"));
    data.Id = $("#client-id").val();

    let formData = new FormData();
    for (var prop in data) {
        formData.append(prop, data[prop] ? data[prop] : "");
    }

    $.fn.postFormData(ACT_CLIENT_UPDATE_TOKEN_SETTINGS, formData, res => {
        $.fn.toastrMessage(res.message, "", res.result);
    })
}