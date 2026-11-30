const inputFoto = document.getElementById("foto");
const campoFoto = document.getElementById("campo-foto");

let urlImagem;

// Executa quando uma imagem é selecionada.
inputFoto.addEventListener("change", function () {

    // Obtém o arquivo selecionado.
    const arquivo = inputFoto.files[0];

    if (arquivo) {

        // Libera a URL temporária da imagem anterior.
        if (urlImagem) {
            URL.revokeObjectURL(urlImagem);
        }

        // Cria uma URL temporária para a imagem.
        urlImagem = URL.createObjectURL(arquivo);

        // Remove os elementos internos do campo de foto.
        campoFoto.innerHTML = "";

        // Apresenta a imagem selecionada.
        campoFoto.style.backgroundImage = `url("${urlImagem}")`;

    }

});