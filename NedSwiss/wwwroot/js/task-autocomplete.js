document.addEventListener("DOMContentLoaded", function () {
    // Client autocomplete
    var clientInput = document.getElementById("clientNameInput");
    var clientSuggestions = document.getElementById("clientSuggestions");
    var clientIdInput = document.getElementById("ClientId");
    var contactInfoInput = document.getElementById("ContactInfo");

    if (clientInput) {
        clientInput.addEventListener("input", function () {
            var term = clientInput.value;
            if (term.length < 2) {
                clientSuggestions.innerHTML = "";
                return;
            }
            fetch('/Tasks/ClientSuggestions?term=' + encodeURIComponent(term))
                .then(res => res.text())
                .then(html => {
                    clientSuggestions.innerHTML = html;
                    document.querySelectorAll("#clientSuggestions .autocomplete-item").forEach(function (item) {
                        item.onclick = function () {
                            clientInput.value = item.textContent;
                            clientIdInput.value = item.getAttribute("data-clientid");
                            contactInfoInput.value = item.getAttribute("data-contact");
                            clientSuggestions.innerHTML = "";
                        };
                    });
                });
        });
    }

    // Employee autocomplete
    var empInput = document.getElementById("employeeInput");
    var empSuggestions = document.getElementById("employeeSuggestions");
    var empIdInput = document.getElementById("EmployeeId");

    if (empInput) {
        empInput.addEventListener("input", function () {
            var term = empInput.value;
            if (term.length < 2) {
                empSuggestions.innerHTML = "";
                return;
            }
            fetch('/Tasks/EmployeeSuggestions?term=' + encodeURIComponent(term))
                .then(res => res.text())
                .then(html => {
                    empSuggestions.innerHTML = html;
                    document.querySelectorAll("#employeeSuggestions .autocomplete-item").forEach(function (item) {
                        item.onclick = function () {
                            empInput.value = item.getAttribute("data-empname");
                            empIdInput.value = item.getAttribute("data-empid");
                            empSuggestions.innerHTML = "";
                        };
                    });
                });
        });
    }
});
