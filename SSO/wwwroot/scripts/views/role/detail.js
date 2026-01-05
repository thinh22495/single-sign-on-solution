save = () => {
    var param = $.fn.serializeObject($('#form-role'));
    $.fn.postData('../AppRole/_Save', param, res => {
        $.fn.toastrMessage(res.message, "", res.result);
        if (res.result == "success") {
            $('#modal').modal('hide');
            loadData();
        }
    });
}