$(function () {
    logoutURLInit();
    loadTableLogoutUrl();
})

logoutURLInit = () => {
    $("#btn-add-logout").off().on("click", function () {
        let url = $("#LogoutUrl").val();
        if (url) {
            $.fn.postData(ACT_CLIENT_SAVE_LOGOUTURL, {
                postLogoutRedirectUri: url,
                clientId: $("#client-id").val()
            }, res => {
                if (res.result == "success") {
                    loadTableLogoutUrl();
                    $("#LogoutUrl").val('');
                }
                $.fn.toastrMessage(res.message, "", res.result);
            });
        }
        else {
            $.fn.toastrMessage("Input url, please!", "", "warning");
        }
    })
}

tableLogoutURLInit = () => {
    $(".btn-edit-logout").off().on("click", function () {
        let cell = $(this).closest("tr").find("td.url-cell");
        let value = $(cell).text();
        $(cell).html(`<div class="input-group mb-3">
            <input type="text" class="form-control" placeholder="https://[ip|domain]:[port]/signin-oidc" value="${value}">
            <div class="input-group-append">
                <button class="btn btn-sm btn-outline-info" type="button" onclick="saveLogoutUrl(this)">Save</button>
            </div>
        </div>`);
        $(this).hide();
    });

    $(".btn-delete-logout").off().on("click", function () {
        let id = $(this).closest("tr").data("id");
        if (id) {
            $.fn.swalConfirm("Delete url", "", res => {
                if (res.value) {
                    $.fn.postData(ACT_CLIENT_DELETE_LOGOUTURL, { id }, res => {
                        if (res.result == "success") {
                            loadTableLogoutUrl();
                        }
                        $.fn.toastrMessage(res.message, "", res.result);
                    });
                }
            })
        }
    });
}

loadTableLogoutUrl = () => {
    $.fn.postData(ACT_CLIENT_PV_LIST_LOGOUTURL, {
        id: $("#client-id").val()
    }, res => {
        $("#tbl-logout-uris").html(res);
        tableLogoutURLInit();
    });
}

saveLogoutUrl = (e) => {
    debugger
    let tr = $(e).closest('tr');
    let id = $(tr).data('id');
    let value = $(e).closest('.input-group').find('input').val();
    $.fn.postData(ACT_CLIENT_SAVE_LOGOUTURL, {
        id,
        postLogoutRedirectUri: value
    }, res => {
        if (res.result == "success") {
            loadTableLogoutUrl();
        }
        $.fn.toastrMessage(res.message, "", res.result);
    });
}