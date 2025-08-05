grecaptcha.enterprise.ready(function () {
    grecaptcha.enterprise.execute('site_key', { action: 'homepage' }).then(function (token) {
             ...
          });
      });

function onSubmit(token) {
    document.getElementById("demo-form").submit();
}