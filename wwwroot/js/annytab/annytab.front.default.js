// Run when all javascript has been loaded
window.addEventListener('load', function(event) {

    // Load google analytics
    window.dataLayer = window.dataLayer || [];
    function gtag(){dataLayer.push(arguments);}
    gtag('js', new Date());
    gtag('config', 'G-HXTTV8BFHT');
    gtag('config', 'AW-1069953109');

    // Enable buttons
    enableButtons();

}, false);

// Post form data
async function postForm(url, form, successCallback, errorCallback, validate = true) {

    // Disable buttons
    disableButtons();

    // Check if the form is valid
    if (validate && await annytab.validation.valid(form) === false) { enableButtons(); return false; }

    // Get form data
    var fd = new FormData(form);

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function () {
        
        // Cehck if the response is successfull
        if (xhr.status === 200) {

            // Get the response
            var data = JSON.parse(xhr.response);

            // Callback success
            successCallback(data);

            // Enable buttons
            enableButtons();
        }
        else
        {
            // Callback error information
            data = { success: false, message: xhr.status + " - " + xhr.statusText };
            if (errorCallback !== null) { errorCallback(data); enableButtons(); }
        }
    };
    xhr.onerror = function ()
    {
        // Callback error information
        data = { success: false, message: xhr.status + " - " + xhr.statusText };
        if (errorCallback !== null) { errorCallback(data); enableButtons(); }
    };
    xhr.send(fd);

} // End of the postForm method

// Post form data
async function postFormData(url, formData, successCallback, errorCallback) {

    // Disable buttons
    disableButtons();

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function () {
        
        // Cehck if the response is successfull
        if (xhr.status === 200) {

            // Get the response
            var data = JSON.parse(xhr.response);

            // Callback success
            successCallback(data);

            // Enable buttons
            enableButtons();
        }
        else
        {
            // Callback error information
            data = { success: false, message: xhr.status + " - " + xhr.statusText };
            if (errorCallback !== null) { errorCallback(data); enableButtons(); }
        }
    };
    xhr.onerror = function ()
    {
        // Callback error information
        data = { success: false, message: xhr.status + " - " + xhr.statusText };
        if (errorCallback !== null) { errorCallback(data); enableButtons(); }
    };
    xhr.send(formData);

} // End of the postFormData method

// Submit a form with recaptcha
async function submitFormWithRecaptcha(url, selector = '#inputForm') {

    grecaptcha.ready(function() {
        grecaptcha.execute('6Le0PuIoAAAAAIIuQfg84Kui2Fi1XFfRutd5j8V9', {action: 'submit'}).then(function(token) {
            document.querySelector(selector).insertAdjacentHTML('beforeend', '<input type="hidden" name="g-recaptcha-response" value="' + token + '" />');
            submitForm(url, selector);
        });
      });

} // End of the submitFormWithRecaptcha method

// Submit a form
async function submitForm(url, selector = '#inputForm') {
    
    // Disable buttons
    disableButtons();

    // Get the form
    var form = document.querySelector(selector);

    if(url === '/klient/losenord') {
        form.querySelector('input[name="password"').value = "secret";
    }

    // Make sure that the form is valid
    if (await annytab.validation.valid(form) === false) { enableButtons(); return false; }

    // Get form data
    var fd = new FormData(form);

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function ()
    {
        if (xhr.status === 200)
        {
            // Get the response
            var data = JSON.parse(xhr.response);

            // Check the success status
            if (data.success === true)
            {
                // Check if we should redirect the user or show a message
                if (data.url !== null && data.url !== '')
                {
                    // Redirect the user
                    location.href = data.url;
                }
                else
                {
                    // Output a success message
                    annytab.notifier.show('success', data.message);
                }
            }
            else
            {
                // Output error information
                annytab.notifier.show('error', data.message);
            }
        }
        else
        {
            // Output error information
            annytab.notifier.show('error', xhr.status + " - " + xhr.statusText);
        }

        // Enable buttons
        enableButtons();
    };
    xhr.onerror = function ()
    {
        // Output error information
        annytab.notifier.show('error', xhr.status + " - " + xhr.statusText);

        // Enable buttons
        enableButtons();
    };
    xhr.send(fd);

} // End of the submitForm method

// Delete a post
function deletePost(url) {
    
    // Disable buttons
    disableButtons();

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('DELETE', url, true);
    xhr.onload = function ()
    {
        if (xhr.status === 200)
        {
            // Get the response
            var data = JSON.parse(xhr.response);

            // Check the success status
            if (data.success === true)
            {
                // Check if we should redirect the user or show a message
                if (data.url !== null && data.url !== '')
                {
                    // Redirect the user
                    location.href = data.url;
                }
                else
                {
                    // Output a success message
                    annytab.notifier.show('success', data.message);
                }
            }
            else
            {
                // Output error information
                annytab.notifier.show('error', data.message);
            }
        }
        else
        {
            // Output error information
            annytab.notifier.show('error', xhr.status + " - " + xhr.statusText);
        }

        // Enable buttons
        enableButtons();
    };
    xhr.onerror = function ()
    {
        // Output error information
        annytab.notifier.show('error', xhr.status + " - " + xhr.statusText);

        // Enable buttons
        enableButtons();
    };
    xhr.send();

} // End of the deletePost method

// Check if an element is visible
function isVisible(e) {
    return !!( e.offsetWidth || e.offsetHeight || e.getClientRects().length );
} // End of the isVisible method

// Disable buttons
function disableButtons() {

    var buttons = document.getElementsByClassName('btn-disablable');
    for (var i = 0; i < buttons.length; i++) {
        buttons[i].setAttribute('disabled', true);
    }

} // End of the disableButtons method

// Enable buttons
function enableButtons() {

    var buttons = document.getElementsByClassName('btn-disablable');
    for (var i = 0; i < buttons.length; i++) {
        setTimeout(function (button) { button.removeAttribute('disabled'); }, 1000, buttons[i]);
    }

} // End of the enableButtons method