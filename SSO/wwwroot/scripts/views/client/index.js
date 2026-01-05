var pageIndex = 1;
var pageSize = 20;

$(function () {
    indexInit();
    loadTable();
})

indexInit = () => {
    $("#btn-search").off().on("click", function (e) {
        e.preventDefault();
        loadTable();
    })
    $(".form-search").on("submit", function (e) {
        e.preventDefault();
        loadTable();
    })
    $("#btn-add").off().on("click", function () {
        $.fn.postData(ACT_CLIENT_PV_FORM_ADD, { id: 0 }, res => {
            $("#modal .modal-title").html("ADD CLIENT");
            $("#modal .modal-body").html(res);
            $("#modal").modal("show");
        });
    })
}

tableInit = () => {
    $(".btn-edit").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        $.fn.postData(ACT_CLIENT_PV_FORM_EDIT, { id }, res => {
            $("#modal-edit .modal-title").html("UPDATE CLIENT");
            $("#modal-edit .modal-body").html(res);
            $("#modal-edit").modal("show");
        });
    });

    $(".btn-delete").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        if (id) {
            $.fn.swalConfirm("Delete client", "", res => {
                if (res.value) {
                    $.fn.postData(ACT_CLIENT_DELETE, { id }, res => {
                        if (res.result == "success") {
                            loadTable();
                        }
                        $.fn.toastrMessage(res.message, "", res.result);
                    });
                }
            })
        }
    });

    $("#tbl-client .custom-control-input").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        let enabled = $(this).is(":checked");
        if (id) {
            $.fn.postData(ACT_CLIENT_UPDATEACTIVE, { id, enabled }, res => {
                if (res.result == "success") {
                    loadTable();
                }
                $.fn.toastrMessage(res.message, "", res.result);
            });
        }
    });
}

loadTable = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST, {
        keywords: $("#txt-keywords").val(),
        start: (pageIndex - 1) * pageSize,
        length: pageSize
    }, res => {
        $("#tbl-client").html(res);
        tableInit();
    });
}

createClient = () => {
    let data = $.fn.serializeObject($("#form-client"));
    let idrsrc = $("#IdentityResources").val();
    let prsrc = $("#ProtectedResources").val();
    data.Scopes = [...idrsrc, ...prsrc].join(',');

    let formData = new FormData();
    for (var prop in data) {
        formData.append(prop, data[prop] ? data[prop] : "");
    }

    $.fn.postFormData(ACT_CLIENT_CREATE, formData, res => {
        if (res.result == "success") {
            $("#modal").modal("hide");
            $("#modal .modal-body").html("");
            loadTable();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    })
}