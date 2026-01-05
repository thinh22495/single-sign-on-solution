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
        $.fn.postData(ACT_IDENTITYRESOURCE_PV_FORM, { id: 0 }, res => {
            $("#modal .modal-title").html("ADD IDENTITY RESOURCE");
            $("#modal .modal-body").html(res);
            $("#modal").modal("show");
        });
    })
}

tableInit = () => {
    $(".btn-edit").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        $.fn.postData(ACT_IDENTITYRESOURCE_PV_FORM, { id }, res => {
            $("#modal .modal-title").html("UPDATE IDENTITY RESOURCE");
            $("#modal .modal-body").html(res);
            $("#modal").modal("show");
        });
    });

    $(".btn-delete").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        if (id) {
            $.fn.swalConfirm("Delete resource", "", res => {
                if(res.value){
                    $.fn.postData(ACT_IDENTITYRESOURCE_DELETE, { id }, res => {
                        if(res.result == "success"){
                            loadTable();
                        }
                        $.fn.toastrMessage(res.message, "", res.result);
                    });
                }
            })
        }
    });

    $("#tbl-resource .custom-control-input").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        let enabled = $(this).is(":checked");
        if (id) {
            $.fn.postData(ACT_IDENTITYRESOURCE_UPDATEACTIVE, { id, enabled }, res => {
                if(res.result == "success"){
                    loadTable();
                }
                $.fn.toastrMessage(res.message, "", res.result);
            });
        }
    });
}

loadTable = () => {
    $.fn.postData(ACT_IDENTITYRESOURCE_PV_LIST, {
        keywords: $("#txt-keywords").val(),
        start: (pageIndex - 1) * pageSize,
        length: pageSize
    }, res => {
        $("#tbl-resource").html(res);
        tableInit();
    });
}

saveResource = () => {
    let data = $.fn.serializeObject($("#form-identity-resource"));

    let formData = new FormData();
    for(var prop in data){
        formData.append(prop, data[prop] ? data[prop] : "");
    }

    $.fn.postFormData(ACT_IDENTITYRESOURCE_SAVE, formData, res => {
        if(res.result == "success"){
            $("#modal").modal("hide");
            $("#modal .modal-body").html("");
            loadTable();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    })
}