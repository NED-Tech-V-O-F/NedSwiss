function renderDashboardCharts(completed, inProgress, unCompletedTasks, revenues, expenses, netProfit) {
    // Tasks Pie Chart
    var ctx1 = document.getElementById('tasksPieChart').getContext('2d');
    new Chart(ctx1, {
        type: 'pie',
        data: {
            labels: ['Completed', 'In Progress', 'UnCompleted'],
            datasets: [{
                data: [completed, inProgress, unCompletedTasks],
                backgroundColor: ['#17a2b8', '#ffc107', '#dc3545']
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { position: 'bottom' }
            }
        }
    });

    // Finance Bar Chart
    var ctx2 = document.getElementById('financeBarChart').getContext('2d');
    new Chart(ctx2, {
        type: 'bar',
        data: {
            labels: ['Revenues', 'Expenses', 'Net Profit'],
            datasets: [{
                label: 'CHF',
                data: [revenues, expenses, netProfit],
                backgroundColor: ['#343a40', '#6c757d', '#28a745']
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: false }
            }
        }
    });
}
