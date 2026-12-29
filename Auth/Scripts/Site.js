function btnToggleLoading({ selector, busyText = null, disabled = true, disabledTo = null  }) {
    var btn = (typeof selector === 'object')
        ? selector
        : document.querySelector(selector);

    if (!btn) {
        console.warn('Elemento no encontrado', selector);
        return;
    }

    var esInput = btn.tagName === 'INPUT';

    if (disabled) {
        btn.classList.add('aspNetDisabled');
        btn.setAttribute('aria-disabled', 'true');
        btn.setAttribute('aria-busy', 'true');

        if (busyText) {
            if (esInput) {
                btn.setAttribute('data-original-text', btn.value);
                btn.value = busyText;
            } else {
                btn.setAttribute('data-original-text', btn.innerHTML);
                btn.textContent = busyText;
            }
        }
    } else {
        btn.classList.remove('aspNetDisabled');
        btn.removeAttribute('aria-disabled');
        btn.removeAttribute('aria-busy');

        if (busyText && btn.getAttribute('data-original-text')) {
            if (esInput) {
                btn.value = btn.getAttribute('data-original-text') || btn.value;
            } else {
                btn.innerHTML = btn.getAttribute('data-original-text') || btn.innerHTML;
            }
            btn.removeAttribute('data-original-text');
        }
    }

    // habilita/deshabilita todos los elementos del selector indicado en disabledTo
    if (disabledTo) {
        var targets = (typeof disabledTo === 'object' && disabledTo.length !== undefined)
            ? disabledTo
            : document.querySelectorAll(disabledTo);

        Array.prototype.forEach.call(targets, function (el) {
            if (!el) return;

            // Si el elemento ya fue procesado como "btn" principal, evitamos duplicar
            if (el === btn) return;

            if (disabled) {
                el.classList.add('aspNetDisabled');
                el.setAttribute('aria-disabled', 'true');
                el.setAttribute('aria-busy', 'true');
            } else {
                el.classList.remove('aspNetDisabled');
                el.removeAttribute('aria-disabled');
                el.removeAttribute('aria-busy');
            }
        });
    }
}

function onGlobalEnter(callback) {
    document.addEventListener('keydown', function (event) {
        if (event.key === 'Enter') {
            event.preventDefault();
            event.stopPropagation();
            callback(event);
        }
    });
}

function click(selector) {
    var element = (typeof selector === 'object')
        ? selector
        : document.querySelector(selector);

    if (!element) {
        console.warn('Elemento no encontrado', selector);
        return;
    }

    element.click();
}