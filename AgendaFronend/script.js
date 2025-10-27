const apiUrl = "http://localhost:5094/api/compromissos";
const form = document.getElementById("formCompromisso");
const lista = document.getElementById("listaCompromissos");

async function carregarCompromissos() {
  const res = await fetch(apiUrl);
  const compromissos = await res.json();
  lista.innerHTML = "";

  compromissos.forEach(c => {
    const li = document.createElement("li");
    li.className = c.concluido ? "concluido" : "";
    li.innerHTML = `
      <div>
        <strong>${c.titulo}</strong><br>
        <small>${c.descricao || ""}</small><br>
        <small>${new Date(c.data).toLocaleString("pt-BR")}</small>
      </div>
      <div>
        <button onclick="toggleConcluido(${c.id}, ${!c.concluido})">✔️</button>
        <button onclick="excluirCompromisso(${c.id})">🗑️</button>
      </div>
    `;
    lista.appendChild(li);
  });
}

form.addEventListener("submit", async (e) => {
  e.preventDefault();
  const novo = {
    titulo: document.getElementById("titulo").value,
    descricao: document.getElementById("descricao").value,
    data: document.getElementById("data").value,
    concluido: false
  };

  await fetch(apiUrl, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(novo)
  });

  form.reset();
  carregarCompromissos();
});

async function toggleConcluido(id, status) {
  await fetch(`${apiUrl}/${id}/concluir`, {
    method: "PATCH",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(status)
  });

  carregarCompromissos();
}

async function excluirCompromisso(id) {
  if (!confirm("Tem certeza que deseja excluir este compromisso?")) return;
  await fetch(`${apiUrl}/${id}`, { method: "DELETE" });
  carregarCompromissos();
}

carregarCompromissos();
