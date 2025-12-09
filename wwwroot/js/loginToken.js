function loginComToken() {
    $("#loginForm").submit(function (e) {
        e.preventDefault();
        $.ajax({
            url: '/api/usuario/login',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                email: $('#Email').val(),
                senha: $('#Senha').val()
            }),
            success: function (response) {
                localStorage.setItem('token', response.token);
                $("#msg").html('<span class="text-success">Login realizado! Redirecionando...</span>');
                setTimeout(function () {
                    window.location.href = '/Home/Dashboard';
                }, 1000);
            },
            error: function (xhr) {
                let msg = 'Usuário ou senha inválidos!';
                if(xhr.responseText) {
                    try {
                        const resp = JSON.parse(xhr.responseText);
                        msg = resp || msg;
                    } catch {}
                }
                $("#msg").html('<span class="text-danger">' + msg + '</span>');
            }
        });
    });
}
