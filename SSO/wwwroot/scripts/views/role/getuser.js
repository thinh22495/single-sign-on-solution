$(function () {
    $.fn.pagination("#pagination-user", $("#recordsTotalUser").val(), pageIndexUser, pageSizeUser, (page) => {
        if (!isNaN(page))
            pageIndexUser = parseInt(page);
        loadDataUser();
    });
})