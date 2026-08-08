function initSmartForm(opts) {
    var $form = $(opts.formSelector || '#smartForm');
    var $btn = $form.find('[type="submit"]');
    var btnText = $btn.html();

    $form.on('submit', function (e) {
        e.preventDefault();
        $form.find('.field-error').text('');
        $btn.prop('disabled', true).html('Saving...');

        $.ajax({
            url: $form.attr('action'),
            type: 'POST',
            data: new FormData(this),
            processData: false,
            contentType: false,
            headers: { 'X-Requested-With': 'XMLHttpRequest' },
            success: function (res) {
                $btn.prop('disabled', false).html(btnText);
                if (res.success) {
                    showToast(res.message || 'Saved!');
                    if (opts.resetOnSuccess !== false) $form[0].reset();

                    // Caller ka onSuccess callback ab yahan se fire hoga
                    if (typeof opts.onSuccess === 'function') {
                        opts.onSuccess(res);
                    }
                } else {
                    for (var f in res.errors) {
                        $form.find('[data-valmsg-for="' + f + '"]').text(res.errors[f][0]);
                    }
                    showToast('Please check the form.', true);
                }
            },
            error: function () {
                $btn.prop('disabled', false).html(btnText);
                showToast('Save failed.', true);
            }
        });
    });
}
