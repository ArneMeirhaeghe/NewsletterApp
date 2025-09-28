document.addEventListener('DOMContentLoaded', function () {
    const form = document.getElementById('newsletter-form');
    const emailInput = document.getElementById('email');
    const emailError = document.getElementById('email-error');
    const msgEl = document.getElementById('form-message');
    const submitBtn = document.getElementById('submit-btn');

    function validateEmail(email) {
        const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return re.test(email);
    }

    form.addEventListener('submit', async function (e) {
        e.preventDefault();

        emailError.textContent = '';
        msgEl.textContent = '';
        msgEl.className = 'form-message';

        const email = emailInput.value.trim();

        if (!email) {
            emailError.textContent = 'Please enter your email.';
            emailInput.focus();
            return;
        }
        if (email.length > 320) {
            emailError.textContent = 'Email too long (max 320 characters).';
            emailInput.focus();
            return;
        }
        if (!validateEmail(email)) {
            emailError.textContent = 'Invalid email format.';
            emailInput.focus();
            return;
        }

        submitBtn.disabled = true;
        submitBtn.innerHTML = `<span class="spinner"></span> Subscribing...`;

        try {
            const res = await fetch('/newsletter/subscribe', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email })
            });

            const data = await res.json();

            if (res.ok) {
                msgEl.textContent = data.message || 'Subscribed!';
                msgEl.classList.add('success');

                form.reset();

                setTimeout(() => {
                    msgEl.textContent = '';
                    msgEl.className = 'form-message';
                }, 4000);
            } else {
                msgEl.textContent = data?.message || 'Something went wrong.';
                msgEl.classList.add('error');
            }
        } catch (err) {
            msgEl.textContent = 'Network error — try again later.';
            msgEl.classList.add('error');
        } finally {
            submitBtn.disabled = false;
            submitBtn.textContent = 'Subscribe';
        }
    });

});
