function goToPage(page, pageSize, search, url) {
    if (typeof url === "undefined" || !url) return;
    var params = new URLSearchParams();
    params.append("page", page);
    params.append("pageSize", pageSize);
    if (search) params.append("search", search);
    window.location.href = url + "?" + params.toString();
}
