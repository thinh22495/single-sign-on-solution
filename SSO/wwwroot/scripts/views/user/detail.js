save = () => {
    var param = $.fn.serializeObject($('#form-user'));
    if ((!param.PasswordHash || param.PasswordHash.trim().length == 0) && (!$('#Id').val() || $('#Id').val().length == 0)) {
        $.fn.toastrMessage('Input password, please', "", "error");
        return;
    }
    if (param.PasswordHash != param.PasswordConfirm) {
        $.fn.toastrMessage('Password is not correct', "", "error");
        return;
    }
    $.fn.postData('../AppUser/_Save', param, res => {
        $.fn.toastrMessage(res.message, "", res.result);
        if (res.result == "success") {
            $('#modal').modal('hide');
            loadData();
        }
    });
}