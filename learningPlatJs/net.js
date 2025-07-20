let data;

fetch("./content.json")
  .then(response => response.json())
  .then(json => {
    data = json;
    console.log(data);
  })
  .catch(e => console.error(e));

const content = document.querySelector("#course-content");
const title = document.querySelector("#course-title");

const accordion = document.getElementById("accordionExample");

accordion.addEventListener("shown.bs.collapse", (event) => {
  const openedId = event.target.id; 
  const button = accordion.querySelector(`[data-bs-target="#${openedId}"]`);
  const sectionTitle = button?.textContent.trim();

  const ul = document.createElement('ul');

data[sectionTitle].forEach(el => {
    const li = document.createElement('li');
    li.innerHTML = `<h1 style="font-size: 1.5rem; color: #0d6efd; margin-bottom: 0.5rem;">${el.title}</h1><p style="font-size: 1rem; color: #333; line-height: 1.5;">${el.description}</p>`;
    ul.appendChild(li);
  });

  title.textContent = sectionTitle;
  content.innerHTML = "";
  content.appendChild(ul);
});

accordion.addEventListener("hidden.bs.collapse", (event) => {
  const closedId = event.target.id;
  console.log("Closed section:", closedId);
});