/**
 * Site Wide + Dashboard JavaScript
 */

// ===== SIDEBAR SUBMENU TOGGLE (Har Page Pe Chalega) =====
document.addEventListener("DOMContentLoaded", function () {
    const submenuToggles = document.querySelectorAll(".submenu-toggle");
    submenuToggles.forEach(function (toggle) {
        toggle.addEventListener("click", function () {
            const parentLi = this.closest(".has-submenu");
            parentLi.classList.toggle("open");
        });
    });
});


/**
 * Dashboard Module - All Dashboard Related Functionality
 * Professional JavaScript with Module Pattern
 */

(function () {
    'use strict';

    // ===== Dashboard Class =====
    class Dashboard {
        constructor() {
            this.statsUrl = '/Dashboard/GetStats';
            this.refreshInterval = 30000; // 30 seconds
            this.init();
        }

        // ===== Initialize =====
        init() {
            this.bindEvents();
            this.startAutoRefresh();
            this.loadCharts();
        }

        // ===== Bind Events =====
        bindEvents() {
            $('#refreshStats').on('click', () => {
                this.updateStats();
            });

            $('#exportReport').on('click', () => {
                this.exportReport();
            });
        }

        // ===== Update Stats via AJAX =====
        updateStats() {
            $.ajax({
                url: this.statsUrl,
                type: 'GET',
                dataType: 'json',
                success: (data) => {
                    this.renderStats(data);
                    this.showNotification('Stats updated successfully!', 'success');
                },
                error: (xhr, status, error) => {
                    console.error('Error fetching stats:', error);
                    this.showNotification('Failed to update stats', 'error');
                }
            });
        }

        // ===== Render Stats =====
        renderStats(data) {
            this.animateNumber($('#totalUsers'), data.users);
            this.animateNumber($('#totalProducts'), data.products);
            this.animateNumber($('#totalOrders'), data.orders);
            $('#totalRevenue').text('$' + data.revenue.toFixed(2));
        }

        // ===== Animate Number =====
        animateNumber(element, target) {
            if (!element.length) return;

            const current = parseInt(element.text()) || 0;
            const duration = 500;
            const startTime = performance.now();

            const updateNumber = (currentTime) => {
                const elapsed = currentTime - startTime;
                const progress = Math.min(elapsed / duration, 1);
                const eased = 1 - Math.pow(1 - progress, 3);
                const value = Math.round(current + (target - current) * eased);

                element.text(value);

                if (progress < 1) {
                    requestAnimationFrame(updateNumber);
                }
            };

            requestAnimationFrame(updateNumber);
        }

        // ===== Load Charts =====
        loadCharts() {
            if (typeof Chart !== 'undefined') {
                this.createRevenueChart();
                this.createUserChart();
            }
        }

        // ===== Create Revenue Chart =====
        createRevenueChart() {
            const ctx = document.getElementById('revenueChart');
            if (!ctx) return;

            new Chart(ctx, {
                type: 'line',
                data: {
                    labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
                    datasets: [{
                        label: 'Revenue',
                        data: [12000, 19000, 15000, 25000, 22000, 30000],
                        borderColor: '#3498db',
                        backgroundColor: 'rgba(52, 152, 219, 0.1)',
                        tension: 0.4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: false
                        }
                    }
                }
            });
        }

        // ===== Create User Chart =====
        createUserChart() {
            const ctx = document.getElementById('userChart');
            if (!ctx) return;

            new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: ['Active', 'Inactive', 'New'],
                    datasets: [{
                        data: [65, 20, 15],
                        backgroundColor: ['#2ecc71', '#e74c3c', '#3498db']
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false
                }
            });
        }

        // ===== Auto Refresh =====
        startAutoRefresh() {
            setInterval(() => {
                this.updateStats();
            }, this.refreshInterval);
        }

        // ===== Export Report =====
        exportReport() {
            window.location.href = '/Dashboard/ExportReport';
        }

        // ===== Show Notification =====
        showNotification(message, type = 'info') {
            const notification = $('#notification');
            if (!notification.length) return;

            notification
                .removeClass('info success error')
                .addClass(type)
                .text(message)
                .fadeIn(300);

            setTimeout(() => {
                notification.fadeOut(300);
            }, 3000);
        }
    }

    // ===== Initialize Dashboard when DOM is ready =====
    $(document).ready(() => {
        window.dashboard = new Dashboard();
        console.log('Dashboard initialized successfully!');
    });

    $(function () {

        // =============================================
        // AJAX PAGE CACHE + HOVER PREFETCH
        // Sidebar navigation ko "instant" feel dene ke liye
        // =============================================
        const pageCache = {};   // { url: htmlString }
        let hoverTimer = null;

        function fetchAndCache(url, onDone) {
            $.ajax({
                url: url,
                type: 'GET',
                success: function (result) {
                    pageCache[url] = result;
                    if (onDone) onDone(result);
                },
                error: function () {
                    if (onDone) onDone(null);
                }
            });
        }

        function loadAjaxPage(url, pushState) {
            if (pageCache[url]) {
                // Cache mein maujood hai -> turant dikhao, koi spinner/wait nahi
                $('.main-content').html(pageCache[url]);
                if (pushState) history.pushState(null, '', url);

                // Background mein silently refresh kar do taake data stale na rahe
                fetchAndCache(url);
                return;
            }

            // Cache mein nahi -> spinner dikhao, fetch karo, cache mein save karo
            $('.main-content').html('<div class="text-center mt-5"><i class="fas fa-spinner fa-spin fa-2x"></i></div>');
            fetchAndCache(url, function (result) {
                if (result !== null) {
                    $('.main-content').html(result);
                    if (pushState) history.pushState(null, '', url);
                } else {
                    $('.main-content').html('<p class="text-danger text-center mt-5">Page load nahi ho saka.</p>');
                }
            });
        }

        // AJAX navigation for sidebar links
        $(document).on('click', '.ajax-link', function (e) {
            e.preventDefault();
            var url = $(this).attr('href');
            loadAjaxPage(url, true);
        });

        // Hover karte hi background mein prefetch shuru (65ms hover-intent delay,
        // taake sirf mouse guzarne se fazool requests na chalein)
        $(document)
            .on('mouseenter', '.ajax-link', function () {
                var url = $(this).attr('href');
                if (pageCache[url]) return; // already cached, kuch karne ki zarurat nahi

                hoverTimer = setTimeout(function () {
                    fetchAndCache(url);
                }, 65);
            })
            .on('mouseleave', '.ajax-link', function () {
                clearTimeout(hoverTimer);
            });

        // Browser back/forward button ke liye
        window.onpopstate = function () {
            loadAjaxPage(location.href, false);
        };

    });
})();