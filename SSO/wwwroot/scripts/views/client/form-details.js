$(function () {
    _formDetailsInit();
})

_formDetailsInit = () => {
    
}

saveDetails = () => {
    let data = $.fn.serializeObject($("#form-details"));
    data.Id = $("#client-id").val();

    let formData = new FormData();
    for (var prop in data) {
        formData.append(prop, data[prop] ? data[prop] : "");
    }

    $.fn.postFormData(ACT_CLIENT_UPDATE, formData, res => {
        $.fn.toastrMessage(res.message, "", res.result);
    })
}