function initSmartSearch(options) {
    options = options || {};

    var $rows = $(options.rowSelector || '.data-row');
    if ($rows.length === 0) return;

    var $search = $('#' + (options.searchInputId || 'searchInput'));
    var $clear = $('#' + (options.clearBtnId || 'clearSearch'));
    var $noResults = $('#' + (options.noResultsId || 'noResults'));
    var $noResultsTerm = $('#' + (options.noResultsTermId || 'noResultsTerm'));
    var $resultCount = $('#' + (options.resultCountId || 'resultCount'));
    var $filters = $(options.filterSelector || '.js-filter');
    var highlightCols = options.highlightColumns || 6;
    var itemLabel = options.itemLabel || 'record(s)';

    var total = parseInt($resultCount.data('total'), 10) || $rows.length;
    var searchTimeout;

    function escapeRegex(str) {
        return str.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    }

    function highlightRow(row, words) {
        var cells = row.find('td').slice(0, highlightCols);
        cells.each(function () {
            var cell = $(this);
            if (cell.data('original') === undefined) {
                cell.data('original', cell.text());
            }
            var original = cell.data('original');
            if (words.length === 0) {
                cell.text(original);
                return;
            }
            var pattern = words.map(escapeRegex).join('|');
            var regex = new RegExp('(' + pattern + ')', 'gi');
            cell.html(original.replace(regex, '<mark>$1</mark>'));
        });
    }

    function updateResultCount(visible, active) {
        if ($resultCount.length === 0) return;
        if (active) {
            $resultCount.text('Showing ' + visible + ' of ' + total + ' ' + itemLabel);
        } else {
            $resultCount.text(total + ' ' + itemLabel + ' found');
        }
    }

    function applyFilters() {
        var searchRaw = ($search.val() || '').toLowerCase().trim();
        var searchWords = searchRaw.split(/\s+/).filter(Boolean);
        var activeFilters = {};
        var anyFilterActive = false;

        $filters.each(function () {
            var $f = $(this);
            var key = $f.data('filterKey');
            var val = $f.val();
            if (key && val) {
                activeFilters[key] = val.toLowerCase();
                anyFilterActive = true;
            }
        });

        var visibleCount = 0;

        $rows.each(function () {
            var row = $(this);
            var haystack = (row.data('search') || '').toString();

            var matchesSearch = searchWords.every(function (word) {
                return haystack.indexOf(word) !== -1;
            });

            var matchesFilters = true;
            for (var key in activeFilters) {
                var rowVal = (row.attr('data-filter-' + key) || '').toLowerCase();
                if (rowVal !== activeFilters[key]) {
                    matchesFilters = false;
                    break;
                }
            }

            if (matchesSearch && matchesFilters) {
                row.show();
                highlightRow(row, searchWords);
                visibleCount++;
            } else {
                row.hide();
                highlightRow(row, []);
            }
        });

        if ($noResultsTerm.length) {
            $noResultsTerm.text(searchRaw ? '"' + searchRaw + '"' : 'the selected filters');
        }
        $noResults.toggle(visibleCount === 0);
        $clear.toggle(searchRaw.length > 0);
        updateResultCount(visibleCount, searchWords.length > 0 || anyFilterActive);
    }

    $search.off('keyup.smartsearch').on('keyup.smartsearch', function () {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(applyFilters, 150);
    });

    $filters.off('change.smartsearch').on('change.smartsearch', applyFilters);

    $clear.off('click.smartsearch').on('click.smartsearch', function () {
        $search.val('').focus();
        applyFilters();
    });

    $(document).off('keydown.smartsearch').on('keydown.smartsearch', function (e) {
        if (e.key === '/' && !$(e.target).is('input, select, textarea')) {
            e.preventDefault();
            $search.focus();
        }
    });

    updateResultCount($rows.length, false);
}