$(function () {
    clientSecretInit();
    loadTableClientSecret();
})

clientSecretInit = () => {
    $("#btn-gen-secret").on("click", function () {
        let secret = $.fn.generateGuid();
        $("#ClientSecret").val(secret);  
    })
    $("#btn-add-secret").off().on("click", function () {
        let secret = $("#ClientSecret").val();
        if (secret) {
            $.fn.postData(ACT_CLIENT_SAVE_CLIENTSECRET, {
                value: secret,
                clientId: $("#client-id").val()
            }, res => {
                if (res.result == "success") {
                    loadTableClientSecret();
                    $("#ClientSecret").val('');
                }
                $.fn.toastrMessage(res.message, "", res.result);
            });
        }
        else {
            $.fn.toastrMessage("Input client secret, please!", "", "warning");
        }
    })
}

tableClientSecretInit = () => {
    $(".btn-edit-secret").off().on("click", function () {
        let cell = $(this).closest("tr").find("td.secret-cell");
        let value = $(cell).text();
        $(cell).html(`<div class="input-group mb-3">
            <input type="text" class="form-control" placeholder="" value="${value}">
            <div class="input-group-append">
                <button class="btn btn-sm btn-outline-info" type="button" onclick="generateClientSecret(this)">Generate</button>
                <button class="btn btn-sm btn-outline-info" type="button" onclick="saveClientSecret(this)">Save</button>
            </div>
        </div>`);
        $(this).hide();
    });

    $(".btn-delete-secret").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        if (id) {
            $.fn.swalConfirm("Delete client secret", "", res => {
                if (res.value) {
                    $.fn.postData(ACT_CLIENT_DELETE_CLIENTSECRET, { strListIds: id }, res => {
                        if (res.result == "success") {
                            loadTableClientSecret();
                        }
                        $.fn.toastrMessage(res.message, "", res.result);
                    });
                }
            })
        }
    });
}

loadTableClientSecret = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_CLIENTSECRET, {
        id: $("#client-id").val()
    }, res => {
        $("#tbl-secret").html(res);
        tableClientSecretInit();
    });
}

generateClientSecret = (e) => {
    let secret = $.fn.generateGuid();
    $(e).closest('.input-group').find('input').val(secret);
}

saveClientSecret = (e) => {
    debugger
    let tr = $(e).closest('tr');
    let id = $(tr).data('id');
    let value = $(e).closest('.input-group').find('input').val();
    $.fn.postData(ACT_CLIENT_SAVE_CLIENTSECRET, {
        id,
        value
    }, res => {
        if (res.result == "success") {
            loadTableClientSecret();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}