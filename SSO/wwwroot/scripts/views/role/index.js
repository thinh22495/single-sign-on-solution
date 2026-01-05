var pageIndex = 1;
var pageSize = 20;

$(document).ready(function () {
    loadData();
})
loadData = () => {
    $.fn.postData("/AppRole/_GetList", {
        keywords: $("#txt-keywords").val(),
        start: (pageIndex - 1) * pageSize,
        length: pageSize
    }, res => {
        $("#divDanhSach").html(res);
    });
}
detail = (id) => {
    $.fn.postData('../AppRole/_Detail', { id }, res => {
        $('#modal').html(res);
        $('#modal').modal('show');
    });
}
remove = (id) => {
    $.fn.swalConfirm('Confirm', 'Do you want delete this data?', res => {
        if (res.value) {
            $.fn.postData('../AppRole/_Delete', { Id: id }, res => {
                $.fn.toastrMessage(res.message, "", res.result);
                if (res.result == "success") {
                    loadData();
                }
            });
        }
    })
}
manageUsers = (id) => {
    $.fn.postData('../AppRole/_ListUserDetail', { id }, res => {
        $('#modal').html(res);
        $('#modal').modal('show');
    });
}