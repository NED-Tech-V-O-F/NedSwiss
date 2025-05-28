// Client autocomplete for revenue
document.addEventListener("DOMContentLoaded", function () {
    var clientInput = document.getElementById("ClientName");
    var clientSuggestions = document.getElementById("clientSuggestions");
    if (clientInput && clientSuggestions) {
        clientInput.addEventListener("input", function () {
            var term = clientInput.value;
            if (term.length < 2) {
                clientSuggestions.innerHTML = "";
                return;
            }
            fetch('/Finance/ClientSuggestions?term=' + encodeURIComponent(term))
                .then(res => res.json())
                .then(data => {
                    clientSuggestions.innerHTML = "";
                    data.forEach(function (item) {
                        var li = document.createElement("li");
                        li.className = "list-group-item autocomplete-item";
                        li.textContent = item;
                        li.onclick = function () {
                            clientInput.value = item;
                            clientSuggestions.innerHTML = "";
                        };
                        clientSuggestions.appendChild(li);
                    });
                });
        });
    }

    // Supplier autocomplete for expense
    var supplierInput = document.getElementById("SupplierName");
    var supplierSuggestions = document.getElementById("supplierSuggestions");
    if (supplierInput && supplierSuggestions) {
        supplierInput.addEventListener("input", function () {
            var term = supplierInput.value;
            if (term.length < 2) {
                supplierSuggestions.innerHTML = "";
                return;
            }
            fetch('/Finance/SupplierSuggestions?term=' + encodeURIComponent(term))
                .then(res => res.json())
                .then(data => {
                    supplierSuggestions.innerHTML = "";
                    data.forEach(function (item) {
                        var li = document.createElement("li");
                        li.className = "list-group-item autocomplete-item";
                        li.textContent = item;
                        li.onclick = function () {
                            supplierInput.value = item;
                            supplierSuggestions.innerHTML = "";
                        };
                        supplierSuggestions.appendChild(li);
                    });
                });
        });
    }
});
