/**
 * Statistics Data Loader
 * Directly fetches API data and updates DOM, without depending on any framework
 */

// Get statistics data
async function fetchStats() {
    try {
        console.log('Fetching statistics data...');
        const response = await fetch('/api/api/stats');
        if (!response.ok) throw new Error('Failed to get statistics data');
        const data = await response.json();
        
        // Update UI
        updateStatsUI(data);
        console.log('Statistics data updated:', data);
    } catch (error) {
        console.error('Error fetching statistics data:', error);
        showError('Failed to get statistics data: ' + error.message);
    }
}

// Update statistics UI
function updateStatsUI(data) {
    try {
        // Find corresponding DOM elements and update content
        document.getElementById('models-count').textContent = data.models;
        document.getElementById('comparisons-count').textContent = data.comparisons;
        document.getElementById('users-count').textContent = data.users;
        document.getElementById('ratings-count').textContent = data.ratings;
        document.getElementById('last-updated').textContent = 'Last updated: ' + new Date(data.timestamp).toLocaleTimeString();
    } catch (error) {
        console.error('Error updating UI:', error);
    }
}

// Display error message
function showError(message) {
    const elements = ['models-count', 'comparisons-count', 'users-count', 'ratings-count'];
    elements.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.innerHTML = '<i class="bi bi-exclamation-triangle-fill text-danger"></i>';
    });
    
    const lastUpdated = document.getElementById('last-updated');
    if (lastUpdated) lastUpdated.innerHTML = `<span class="text-danger">${message}</span>`;
}

// Initialize SignalR connection
function initSignalR() {
    // Ensure signalR object exists
    if (typeof signalR === 'undefined') {
        console.error('SignalR library not loaded, please check references');
        showError('SignalR library not loaded, cannot receive real-time updates');
        return;
    }
    
    try {
        console.log('Building SignalR connection...');
        const connection = new signalR.HubConnectionBuilder()
            .withUrl('/statshub')
            .withAutomaticReconnect()
            .build();
        
        // Handle received statistics data updates
        connection.on('ReceiveStatsUpdate', (data) => {
            console.log('Received real-time statistics data:', data);
            updateStatsUI(data);
        });
        
        // Start connection
        console.log('Attempting to connect to SignalR Hub...');
        connection.start()
            .then(() => console.log('SignalR connected'))
            .catch(err => {
                console.error('SignalR connection failed:', err);
                showError('Real-time update connection failed');
            });
        
        // Save connection to window object for later use
        window.statsHubConnection = connection;
        
    } catch (err) {
        console.error('Failed to initialize SignalR:', err);
        showError('Failed to initialize SignalR: ' + err.message);
    }
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    console.log('Page loaded, initializing statistics data');
    
    // Fetch data immediately
    fetchStats();
    
    // Initialize SignalR connection
    initSignalR();
    
    // Fetch data every 60 seconds
    setInterval(fetchStats, 60000);
});
