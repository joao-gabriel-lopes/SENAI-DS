async function Post() {
    //Ler as informações do formulário
    const nome = document.getElementById("nome").value;
    const precoVolume = Number(document.getElementById("precoVolume").value);
    const descricao = document.getElementById("descricao").value;

    //Criar o json da requisição
    const json = {
        nome: nome,
        precoVolume: precoVolume,
        descricao: descricao
    }

    //Realizar a requisição
    const resposta =
        await fetch('http://localhost:5195/api/tipomadeira', {
            headers: { "Content-Type": "application/json" },
            method: 'POST',
            body: JSON.stringify(json),
        });

    console.log(resposta.status);
}