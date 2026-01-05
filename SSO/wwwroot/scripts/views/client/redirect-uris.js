$(function () {
    redirectURLInit();
    loadTableRedirectUrl();
})

redirectURLInit = () => {
    $("#btn-add-redirect").off().on("click", function () {
        let url = $("#RedirectUrl").val();
        if (url) {
            $.fn.postData(ACT_CLIENT_SAVE_REDIRECTURL, {
                redirectUri: url,
                clientId: $("#client-id").val()
            }, res => {
                if (res.result == "success") {
                    loadTableRedirectUrl();
                    $("#RedirectUrl").val('');
                }
                $.fn.toastrMessage(res.message, "", res.result);
            });
        }
        else {
            $.fn.toastrMessage("Input url, please!", "", "warning");
        }
    })
}

tableRedirectURLInit = () => {
    $(".btn-edit-redirect").off().on("click", function () {
        let cell = $(this).closest("tr").find("td.url-cell");
        let value = $(cell).text();
        $(cell).html(`<div class="input-group mb-3">
            <input type="text" class="form-control" placeholder="https://[ip|domain]:[port]/signin-oidc" value="${value}">
            <div class="input-group-append">
                <button class="btn btn-sm btn-outline-info" type="button" onclick="saveRedirectUrl(this)">Save</button>
            </div>
        </div>`);
        $(this).hide();
    });

    $(".btn-delete-redirect").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        if (id) {
            $.fn.swalConfirm("Delete url", "", res => {
                if (res.value) {
                    $.fn.postData(ACT_CLIENT_DELETE_REDIRECTURL, { id }, res => {
                        if (res.result == "success") {
                            loadTableRedirectUrl();
                        }
                        $.fn.toastrMessage(res.message, "", res.result);
                    });
                }
            })
        }
    });
}

loadTableRedirectUrl = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_REDIRECTURL, {
        id: $("#client-id").val()
    }, res => {
        $("#tbl-redirect-uris").html(res);
        tableRedirectURLInit();
    });
}

saveRedirectUrl = (e) => {
    debugger
    let tr = $(e).closest('tr');
    let id = $(tr).data('id');
    let value = $(e).closest('.input-group').find('input').val();
    $.fn.postData(ACT_CLIENT_SAVE_REDIRECTURL, {
        id,
        redirectUri: value
    }, res => {
        if (res.result == "success") {
            loadTableRedirectUrl();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}