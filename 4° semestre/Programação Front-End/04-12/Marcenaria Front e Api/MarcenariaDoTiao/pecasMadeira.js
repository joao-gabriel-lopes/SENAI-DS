InicializarCadastro();

async function InicializarCadastro() {
    await CarregarTiposMadeira();

    const id = new URLSearchParams(document.location.search).get("id");
    if (id) {
        const peca = await BuscarPorId(id);
        CarregarInformacoes(peca);
    }
}

async function CarregarTiposMadeira() {
    const tiposMadeira = document.getElementById('tiposMadeira');
    if (!tiposMadeira) return;

    const resposta = await fetch('http://localhost:5195/api/tipomadeira');
    const jsonResposta = await resposta.json();

    jsonResposta.forEach(element => {
        let option = '';

        option += '<option value="' + element.id + '">';
        option += element.nome;
        option += '</option>';

        tiposMadeira.innerHTML += option;
    });
}

async function Pesquisar() {
    const termo = document.getElementById("termo").value;
    const url = "http://localhost:5195/api/pecaMadeira?termo=" + encodeURIComponent(termo);
    const resposta = await fetch(url);
    if (!resposta.ok) {
        throw new Error(`Falha ao pesquisar peças: ${resposta.status}`);
    }
    const jsonResposta = await resposta.json();
    let linhas = "";

    jsonResposta.forEach(e => {
        linhas += `<tr>`;
        linhas += "<td>" + e.tipo + "</td>";
        linhas += "<td>" + e.nome + "</td>";
        linhas += "<td>" + e.altura + "</td>";
        linhas += "<td>" + e.comprimento + "</td>";
        linhas += "<td>" + e.espessura + "</td>";
        linhas += "<td>" + `<button onclick="Redirecionar('${e.id}')">📝</button> <button onclick="Delete('${e.id}')">🗑️</button>` + "</td>";
        linhas += "</tr>";
    });

    document.getElementById("resultado").innerHTML = linhas;
}

async function Salvar() {
    const id = new URLSearchParams(window.location.search).get("id");

    if (id) {
        await Patch(id);
    } else {
        await Post();
    }
}

async function Post() {
    //Criar o json da requisição
    const json = {
        nome: document.getElementById("nome").value,
        altura: Number(document.getElementById("altura").value),
        comprimento: Number(document.getElementById("comprimento").value),
        espessura: Number(document.getElementById("espessura").value),
        tipoMadeiraId: document.getElementById('tiposMadeira').value
    }

    //Realizar a requisição
    await fetch('http://localhost:5195/api/pecaMadeira', {
        headers: { "Content-Type": "application/json" },
        method: 'POST',
        body: JSON.stringify(json),
    });
}

async function Patch(id) {
    const json = {
        nome: document.getElementById("nome").value,
        altura: Number(document.getElementById("altura").value),
        comprimento: Number(document.getElementById("comprimento").value),
        espessura: Number(document.getElementById("espessura").value),
        tipoId: document.getElementById("tiposMadeira").value
    };

    const resposta = await fetch(`http://localhost:5195/api/pecaMadeira/${encodeURIComponent(id)}`, {
        headers: { "Content-Type": "application/json" },
        method: "PATCH",
        body: JSON.stringify(json)
    });

    if (!resposta.ok) {
        throw new Error(`Falha ao atualizar a peça: ${resposta.status}`);
    }
}

async function Delete(id) {
    //Realizar a requisição
    await fetch(`http://localhost:5195/api/pecaMadeira/${id}`, {
        headers: { "Content-Type": "application/json" },
        method: 'DELETE',
    });
}

async function BuscarPorId(id) {
    const resposta = await fetch(`http://localhost:5195/api/pecaMadeira/${id}`);
    if (!resposta.ok) {
        throw new Error(`Falha ao carregar peça: ${resposta.status}`);
    }
    return await resposta.json();
}

function Redirecionar(id) {
    window.location.href = `pecasMadeiraCadastro.html?id=${id}`
}

function CarregarInformacoes(peca) {
    document.getElementById("nome").value = peca.nome
    document.getElementById("altura").value = peca.altura
    document.getElementById("comprimento").value = peca.comprimento
    document.getElementById("espessura").value = peca.espessura
    document.getElementById('tiposMadeira').value = peca.tipoId
}