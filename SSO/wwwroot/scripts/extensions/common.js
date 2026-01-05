$.fn.loading = () => {
    $("#loading").addClass("active");
}

$.fn.offLoading = () => {
    $("#loading").removeClass("active");
}

function topFunction() {
    document.body.scrollTop = 0, document.documentElement.scrollTop = 0
}

//get request
$.fn.getData = (url, data, onSuccess, onError) => {
    $.ajax({
        url: url,
        type: 'GET',
        data: data,
        success: function (response, status, xhr) {
            if (onSuccess) onSuccess(response);
        },
        error: function (xhr, status, error) {
            if (onError) onError(error);
            $.fn.offLoading();
        },
    });
};

//post request
$.fn.postData = (url, data, onSuccess, onError) => {
    $.ajax({
        url: url,
        type: 'POST',
        data: data,
        success: function (response, status, xhr) {
            if (onSuccess) onSuccess(response);
        },
        error: function (xhr, status, error) {
            if (onError) onError(error);
            $.fn.offLoading();
        },
    });
};

//post request with FormData
$.fn.postFormData = (url, formData, onSuccess, onError) => {
    $.ajax({
        url: url,
        type: 'POST',
        processData: false,
        contentType: false,
        data: formData,
        success: function (response, status, xhr) {
            if (onSuccess) onSuccess(response);
        },
        error: function (xhr, status, error) {
            if (onError) onError(error);
            $.fn.offLoading();
        },
    });
};

//post request with JSON data
$.fn.postJsonData = (url, data, onSuccess, onError) => {
    $.ajax({
        url: url,
        type: 'POST',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(data),
        success: function (response, status, xhr) {
            if (onSuccess) onSuccess(response);
        },
        error: function (xhr, status, error) {
            if (onError) onError(error);
            $.fn.offLoading();
        },
    });
};

$.fn.serializeObject = function (obj) {
    var o = {};
    // Find disabled, and remove the "disabled" attribute
    var disabled = obj.find('select:disabled').removeAttr('disabled');
    // serialize the form
    var a = obj.serializeArray();
    // re-disabled the set of inputs that you previously enabled
    disabled.attr('disabled', 'disabled');
    $.each(a, function () {
        if (o[this.name] !== undefined) {
            if (!o[this.name].push) {
                o[this.name] = [o[this.name]];
            }
            o[this.name].push(this.value || '');
        } else {
            o[this.name] = this.value || '';
        }
    });
    return o;
};

//start upload files | arr: danh sách file upload, type: tên thư mục lưu, callback 
$.fn.startUploadFiles = (arr, type, callback) => {
    let formData = new FormData();
    formData.append("type", type);
    if (arr.length > 0) {
        arr.map(item => {
            if (item.value.length > 0) {
                item.value.map(e => {
                    formData.append(item.key, e);
                })
            }
        })
    }
    $.fn.postFormData("/FileManage/UploadFiles", formData, res => {
        if (callback) callback(res);
    })
}

$.fn.generateID = () => {
    // Math.random should be unique because of its seeding algorithm.
    // Convert it to base 36 (numbers + letters), and grab the first 16 characters
    // after the decimal.
    return Math.random().toString(36).substr(2, 16);
}

$.fn.generateNumberID = () => {
    // Math.random should be unique because of its seeding algorithm.
    // Convert it to base 36 (numbers + letters), and grab the first 16 characters
    // after the decimal.
    return Math.random().toString(36).substr(2, 16);
}

//check null, undefined, string empty
$.fn.isEmpty = (val) => {
    let check = null;
    if (val) check = !1;
    else check = !0;
    return check;
}

//convert date
$.fn.convertDate = (dateString, type) => {
    let str = "";
    if (dateString != null && dateString != "") {
        switch (type) {
            //date format: all format => dd/mm/yyyy
            case 1:
                let d = moment(dateString);
                if (d.isValid())
                    str = d.format("DD/MM/YYYY");
                break;
            //date format: /Date(...)/ => dd/mm/yyyy
            case 2:
                let regex = /^\/Date\(\d+\)\/$/i;
                if (regex.test(dateString)) {
                    let d = moment(dateString);
                    if (d.isValid())
                        str = d.format("DD/MM/YYYY");
                }
                break;
            default:
                break;
        }
    }
    return str;
}

//format all properties /Date(...)/ => dd/mm/yyyy in object
$.fn.formatDateFromObject = (obj) => {
    let _obj = { ...obj };
    if (_obj) {
        for (var prop in _obj) {
            let d = $.fn.convertDate(_obj[prop], 2);
            if (d != null && d != '') {
                _obj[prop] = d;
            }
        }
    }
    return _obj;
}

//format currency
$.fn.formatCurrency = (n, currency) => {
    let str = "";
    currency = currency != null ? currency : "";
    if (n != null) {
        str += currency + n.toString().replace(/\D/g, "").replace(/\B(?=(\d{3})+(?!\d))/g, ",");
    }
    return str;
}

// //download file
// $.fn.downloadFileWithPath = (filePath) => {
//     if (filePath != null && filePath != "")
//         window.open(`${ACT_FILEMANAGE_DOWNLOAD}${filePath}`);
//     else {
//         $.fn.toastrMessage("Không tìm thấy file", "Thông báo", "error");
//     }
// }

//download file
$.fn.downloadFile = (params) => {
    $.fn.loading();
    $.ajax({
        type: "POST",
        url: "/AttachedFile/DownloadFile",
        data: params ? params : {},
        xhrFields: {
            responseType: 'blob' // to avoid binary data being mangled on charset conversion
        },
        success: function (blob, status, xhr) {
            $.fn.offLoading();
            let filename = '';
            var disposition = xhr.getResponseHeader('Content-Disposition');
            if (disposition && disposition.indexOf('attachment') !== -1) {
                var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                var matches = filenameRegex.exec(disposition);
                if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
            }
            var a = document.createElement('a');
            a.href = window.URL.createObjectURL(blob);
            a.download = decodeURIComponent(filename);
            a.dispatchEvent(new MouseEvent('click'));
        },
        error: function (res) {
            $.fn.offLoading();
            $.fn.toastrMessage("Không thể xuất file", "Thông báo", "error");
        }
    });
}

//export file
$.fn.exportFile = (url, params) => {
    $.fn.loading();
    $.ajax({
        type: "POST",
        url: url,
        data: params,
        xhrFields: {
            responseType: 'blob' // to avoid binary data being mangled on charset conversion
        },
        success: function (blob, status, xhr) {
            $.fn.offLoading();
            let filename = '';
            var disposition = xhr.getResponseHeader('Content-Disposition');
            if (disposition && disposition.indexOf('attachment') !== -1) {
                var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                var matches = filenameRegex.exec(disposition);
                if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
            }

            let message = '';
            var disposition = xhr.getResponseHeader('Content-Disposition');
            if (disposition && disposition.indexOf('attachment') !== -1) {
                var messageRegex = /message[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                var matches = messageRegex.exec(disposition);
                if (matches != null && matches[1]) message = matches[1].replace(/['"]/g, '');
            }

            if (message != '' && message != null) {
                $.fn.toastrMessage(message, "Thông báo", "error");
                return;
            }

            var a = document.createElement('a');
            a.href = window.URL.createObjectURL(blob);
            a.download = decodeURIComponent(filename);
            a.dispatchEvent(new MouseEvent('click'));
        },
        error: function (res) {
            $.fn.offLoading();
            $.fn.toastrMessage("Không thể xuất file", "Thông báo", "error");
        }
    });
}

//preview file
$.fn.previewFile = (elm, url, params, callback) => {
    $.fn.loading();
    $.ajax({
        type: "POST",
        url: url,
        data: params,
        xhrFields: {
            responseType: 'blob' // to avoid binary data being mangled on charset conversion
        },
        success: function (blob, status, xhr) {
            $.fn.offLoading();
            let filename = '';
            var disposition = xhr.getResponseHeader('Content-Disposition');
            if (disposition && disposition.indexOf('attachment') !== -1) {
                var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                var matches = filenameRegex.exec(disposition);
                if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
            }
            if (window.navigator && window.navigator.msSaveOrOpenBlob) {
                window.navigator.msSaveOrOpenBlob(blob, filename);
            }
            if (typeof blob === 'object') {
                let url = window.URL.createObjectURL(blob);
                $(elm).attr("src", url);
                URL.revokeObjectURL(url);
            }
            else {
                $(elm).attr("src", "/file-not-found");
            }
        },
        error: function (res) {
            $.fn.offLoading();
            $.fn.toastrMessage("Không thể xuất file", "Thông báo", "error");
        }
    });
}

//fullscreen DOM
$.fn.openFullscreenDOM = (elm) => {
    let element = $(elm).get(0);
    if (element.requestFullscreen) {
        element.requestFullscreen();
    } else if (element.webkitRequestFullscreen) {
        /* Safari */
        element.webkitRequestFullscreen();
    } else if (element.msRequestFullscreen) {
        /* IE11 */
        element.msRequestFullscreen();
    }
}

//convert object to FormData
$.fn.convertObjectToFormData = (obj) => {
    let formData = new FormData();
    if (obj) {
        for (var prop in obj) {
            formData.append(prop, obj[prop] ? obj[prop] : "");
        }
    }
    return formData;
}

//sort array object with string property
$.fn.sortObjectByStringProp = (arrObject, prop) => {
    let _arrObject = [...arrObject];
    if (_arrObject) {
        _arrObject.sort((a, b) => {
            if (a[prop] < b[prop]) {
                return -1;
            }
            if (a[prop] > b[prop]) {
                return 1;
            }
            return 0;
        })
    }
    return _arrObject;
}

$.fn.generateGuid = () => {
   return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function(c) {  
      var r = Math.random()*16|0, v = c === 'x' ? r : (r&0x3|0x8);  
      return v.toString(16);  
   });  
} 

$.fn.renderPagination = (recordsTotal, pageIndex, pageSize) => {
    //#region khai báo
    const numberButtons = 7;
    const numberFirstShow = 5;
    const pageNumber = recordsTotal % pageSize == 0 ? recordsTotal / pageSize : Math.floor(recordsTotal / pageSize) + 1;
    let pageButtons = "";
    //#endregion khai báo

    //render page buttons
    if (pageNumber <= numberButtons) {
        for (var i = 1; i <= pageNumber; i++) {
            pageButtons += `<li class="page-item ${(i == pageIndex ? "active" : "")}">
                <button class="page-link">
                    ${i}
                </button>
            </li>`
        }
    }
    else if (pageNumber > numberButtons && pageIndex < numberFirstShow) {
        for (var i = 1; i <= pageNumber; i++) {
            if (i <= numberFirstShow || i == pageNumber) {
                pageButtons += `<li class="page-item ${(i == pageIndex ? "active" : "")}">
                    <button class="page-link">
                        ${i}
                    </button>
                </li>`;
            }
            if (i == numberFirstShow) {
                pageButtons += `<li class="page-item disabled">
                    <button class="page-link">
                        ...
                    </button>
                </li>`;
            }
        }
    }
    else if (pageNumber > numberButtons && pageIndex >= numberFirstShow && pageIndex <= (pageNumber - 4)) {
        let arrShow = [1, pageNumber, pageIndex, pageIndex - 1, pageIndex + 1];
        for (var i = 1; i <= pageNumber; i++) {
            if (arrShow.includes(i)) {
                pageButtons += `<li class="page-item ${(i == pageIndex ? "active" : "")}">
                <button class="page-link">
                    ${i}
                </button>
            </li>`;
            }
            if (i == 1) {
                pageButtons += `<li class="page-item disabled">
                    <button class="page-link">
                        ...
                    </button>
                </li>`;
            }
            if (i == (pageNumber - 1)) {
                pageButtons += `<li class="page-item disabled">
                <button class="page-link">
                    ...
                </button>
            </li>`;
            }
        }
    }
    else if (pageNumber > numberButtons && pageIndex > (pageNumber - 4)) {
        for (var i = 1; i <= pageNumber; i++) {
            if (i == 1 || i > (pageNumber - 5)) {
                pageButtons += `<li class="page-item ${(i == pageIndex ? "active" : "")}">
                <button class="page-link">
                    ${i}
                </button>
            </li>`;
            }
            if (i == 1) {
                pageButtons += `<li class="page-item disabled">
                <button class="page-link">
                    ...
                </button>
            </li>`;
            }
        }
    }

    return `<ul class="pagination">
        <li class="page-item ${(pageIndex == 1 ? "disabled" : "")}">
            <a class="page-link page-prev" href="#" aria-label="Previous">
                <span aria-hidden="true">&laquo;</span>
                <span class="sr-only">Previous</span>
            </a>
        </li>
        ${pageButtons}
        <li class="page-item ${(pageIndex == pageNumber ? "disabled" : "")}">
            <a class="page-link page-next" href="#" aria-label="Next">
                <span aria-hidden="true">&raquo;</span>
                <span class="sr-only">Next</span>
            </a>
        </li>
    </ul>`;
}

$.fn.pagination = (elm, recordsTotal, pageIndex, pageSize, callback) => {
    let strPaging = $.fn.renderPagination(recordsTotal, pageIndex, pageSize);
    $(elm).html(strPaging);
    
    $(elm + " .page-item .page-link").off().on("click", function () {
        let page = $(this).text().trim();
        if(callback) callback(page);
    })

    $(elm + " .page-item .page-prev").off().on("click", function () {
        page = parseInt(pageIndex) - 1;
        if(callback) callback(page);
    })

    $(elm + " .page-item .page-next").off().on("click", function () {
        page = parseInt(pageIndex) + 1;
        if(callback) callback(page);
    })
}