CarregarTiposMadeira();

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
        linhas += "<tr>";
        linhas += "<td>" + e.tipo + "</td>";
        linhas += "<td>" + e.nome + "</td>";
        linhas += "<td>" + e.altura + "</td>";
        linhas += "<td>" + e.comprimento + "</td>";
        linhas += "<td>" + e.espessura + "</td>";
        linhas += "<td>" + "<button onclick=''>📝</button> <button onclick='Delete()'>🗑️</button>" + "</td>";
        linhas += "</tr>";
    });

    document.getElementById("resultado").innerHTML = linhas;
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

async function Delete() {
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