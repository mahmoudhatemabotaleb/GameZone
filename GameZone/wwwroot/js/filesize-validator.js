$.validator.addMethod('filesize', function (value, element, param) {
    var isValid = this.Optional(element) || element.files[0].size <= param;

    return isValid;
});