var pageIndex = 1;
var pageSize = 20;

$(document).ready(function () {
    loadData();
})
loadData = () => {
    $.fn.postData("/AppUser/_GetList", {
        keywords: $("#txt-keywords").val(),
        start: (pageIndex - 1) * pageSize,
        length: pageSize
    }, res => {
        $("#divDanhSach").html(res);
    });
}
detail = (id) => {
    $.fn.postData('../AppUser/_Detail', { id }, res => {
        $('#modal').html(res);
        $('#modal').modal('show');
    });
}
remove = (id) => {
    $.fn.swalConfirm('Confirm', 'Do you want delete this data?', res => {
        if (res.value) {
            $.fn.postData('../AppUser/_Delete', { Id: id }, res => {
                $.fn.toastrMessage(res.message, "", res.result);
                if (res.result == "success") {
                    loadData();
                }
            });
        }
    })
}