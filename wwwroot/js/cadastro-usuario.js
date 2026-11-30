const tipoUsuario = document.getElementById("tipo-usuario");

const camposAluno = document.querySelectorAll(".campo-aluno");

const camposAdministrador = document.querySelectorAll(".campo-administrador");

// Atualiza os campos de acordo com o tipo de usuário.
function atualizarCampos() {

    // Exibe ou esconde os campos do aluno.
    camposAluno.forEach(function (campo) {

        if (tipoUsuario.value === "Aluno") {
            campo.style.display = "flex";
        } else {
            campo.style.display = "none";
        }

    });

    // Exibe ou esconde os campos do administrador.
    camposAdministrador.forEach(function (campo) {

        if (tipoUsuario.value === "Administrador") {
            campo.style.display = "flex";
        } else {
            campo.style.display = "none";
        }

    });

}

// Executa quando o tipo de usuário é alterado.
tipoUsuario.addEventListener("change", atualizarCampos);

// Atualiza os campos ao carregar a página.
atualizarCampos();