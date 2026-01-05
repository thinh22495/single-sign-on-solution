var pageIndexUser = 1;
var pageSizeUser = 1;
var listUser = [];
var pageIndexUserRole = 1;
var pageSizeUserRole = 1;
var listUserRole = [];
$(document).ready(function () {
    loadData();
})
loadData = () => {
    loadDataUser();
    loadDataUserRole();
}
loadDataUser = () => {
    $.fn.postData("/AppRole/_GetUser", {
        RoleId: $('#RoleId').val(),
        keywords: $("#txt-keywords-user").val(),
        start: (pageIndexUser - 1) * pageSizeUser,
        length: pageSizeUser
    }, res => {
        $("#divUser").html(res);
        $('.chkUser').each(function () {
            var id = $(this).prop('id');
            if (listUser.findIndex(x => x == id) >= 0) {
                $(this).prop('checked', true)
            }
        })
    });
}
chkUserChange = (elm) => {
    var id = $(elm).prop('id');
    if ($(elm).prop('checked')) {
        if (listUser.findIndex(x => x == id) < 0) {
            listUser.push(id);
        }
    }
    else {
        listUser = listUser.filter(x => x != id);
    }
}
saveUser = () => {
    if (listUser.length == 0) {
        $.fn.toastrMessage('Choose users, please', "", 'error');
        return;
    }
    $.fn.postData("/AppRole/_InsertUser", { RoleId: $('#RoleId').val(), UserIds: listUser.join(',') }, res => {
        $.fn.toastrMessage(res.message, "", res.result);
        if (res.result == 'success') {
            listUser = [];
            loadData();
        }
    });
}
loadDataUserRole = () => {
    $.fn.postData("/AppRole/_GetUserRole", {
        RoleId: $('#RoleId').val(),
        keywords: $("#txt-keywords-userrole").val(),
        start: (pageIndexUserRole - 1) * pageSizeUserRole,
        length: pageSizeUserRole
    }, res => {
        $("#divUserRole").html(res);
        $('.chkUserRole').each(function () {
            var id = $(this).prop('id');
            if (listUserRole.findIndex(x => x == id) >= 0) {
                $(this).prop('checked', true)
            }
        })
    });
}
chkUserRoleChange = (elm) => {
    var id = $(elm).prop('id');
    if ($(elm).prop('checked')) {
        if (listUserRole.findIndex(x => x == id) < 0) {
            listUserRole.push(id);
        }
    }
    else {
        listUserRole = listUserRole.filter(x => x != id);
    }
}
removeUser = () => {
    if (listUserRole.length == 0) {
        $.fn.toastrMessage('Choose users, please', "", 'error');
        return;
    }
    $.fn.swalConfirm('Confirm', 'Do you want delete this data?', res => {
        if (res.value) {
            $.fn.postData("/AppRole/_DeleteUser", { RoleId: $('#RoleId').val(), UserIds: listUserRole.join(',') }, res => {
                $.fn.toastrMessage(res.message, "", res.result);
                if (res.result == 'success') {
                    listUserRole = [];
                    loadData();
                }
            });
        }
    })
}