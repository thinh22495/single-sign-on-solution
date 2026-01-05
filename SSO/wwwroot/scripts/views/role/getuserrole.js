$(function () {
    $.fn.pagination("#pagination-userrole", $("#recordsTotalUserRole").val(), pageIndexUserRole, pageSizeUserRole, (page) => {
        if (!isNaN(page))
            pageIndexUserRole = parseInt(page);
        loadDataUserRole();
    });
})