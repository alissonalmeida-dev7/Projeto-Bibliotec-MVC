// Busca os elementos do HTML.
const usuarios = document.querySelectorAll(".usuario");

const busca = document.getElementById("busca");

const mensagemVazia = document.getElementById("mensagem-vazia");

const botaoAnterior = document.getElementById("pagina-anterior");

const botaoProximo = document.getElementById("proxima-pagina");

const numeroPagina = document.getElementById("pagina-atual");

const informacaoPaginacao = document.getElementById("informacao-paginacao");

// Define a quantidade de usuários por página.
const usuariosPorPagina = 5;

// Define a página inicial.
let paginaAtual = 1;

// Converte a lista de usuários em um array.
let usuariosFiltrados = Array.from(usuarios);

// Armazena a quantidade total de páginas.
let totalPaginas = 1;


// PAGINAÇÃO

// Atualiza os usuários apresentados na página.
function atualizarPaginacao() {

    // Calcula a quantidade total de páginas com base nos usuários filtrados.
    totalPaginas = Math.max(
        1,
        Math.ceil(usuariosFiltrados.length / usuariosPorPagina)
    );

    // Calcula os limites da página atual.
    const inicio = (paginaAtual - 1) * usuariosPorPagina;

    const fim = inicio + usuariosPorPagina;

    // Oculta todos os usuários da listagem.
    usuarios.forEach(function (usuario) {

        usuario.style.display = "none";

    });

    // Percorre os usuários filtrados.
    usuariosFiltrados.forEach(function (usuario, indice) {

        // Exibe somente os usuários pertencentes à página atual.
        if (indice >= inicio && indice < fim) {

            usuario.style.display = "grid";

        }

    });

    // Calcula a quantidade de usuários apresentados.
    const quantidadeExibida = Math.min(
        usuariosPorPagina,
        usuariosFiltrados.length - inicio
    );

    // Atualiza o número da página.
    numeroPagina.textContent = paginaAtual;

    // Atualiza a informação da paginação.
    informacaoPaginacao.textContent =
        `Mostrando ${quantidadeExibida} de ${usuariosFiltrados.length} usuários`;

    // Exibe a mensagem quando nenhum usuário for encontrado.
    if (usuariosFiltrados.length === 0) {

        mensagemVazia.style.display = "block";

    } else {

        mensagemVazia.style.display = "none";

    }

    // Desabilita o botão anterior quando estiver na primeira página.
    botaoAnterior.disabled = paginaAtual === 1;

    // Desabilita o botão próximo quando estiver na última página.
    botaoProximo.disabled = paginaAtual === totalPaginas;

}


// PESQUISA

// Pesquisa os usuários de acordo com o texto digitado.
function pesquisarUsuarios() {

    // Obtém o texto digitado, convertendo para letras minúsculas
    // e removendo os espaços do início e do final.
    const textoBusca = busca.value.toLowerCase().trim();

    // Filtra os usuários de acordo com o texto pesquisado.
    usuariosFiltrados = Array.from(usuarios).filter(function (usuario) {

        // Obtém o conteúdo do atributo data-busca.
        const textoUsuario = usuario.dataset.busca.toLowerCase();

        // Retorna true quando o usuário corresponde à pesquisa.
        return textoUsuario.includes(textoBusca);

    });

    // Retorna para a primeira página após realizar uma pesquisa.
    paginaAtual = 1;

    // Atualiza a paginação com os usuários encontrados.
    atualizarPaginacao();

}

// Realiza a pesquisa enquanto o usuário digita.
busca.addEventListener("input", pesquisarUsuarios);


// NAVEGAÇÃO ENTRE PÁGINAS

// Avança para a próxima página.
botaoProximo.addEventListener("click", function () {

    if (paginaAtual < totalPaginas) {

        paginaAtual++;

        atualizarPaginacao();

    }

});

// Retorna para a página anterior.
botaoAnterior.addEventListener("click", function () {

    if (paginaAtual > 1) {

        paginaAtual--;

        atualizarPaginacao();

    }

});

// Apresenta a primeira página.
atualizarPaginacao();