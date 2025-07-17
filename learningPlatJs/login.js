const loginForm = document.querySelector("#loginForm")

const email = document.querySelector("#exampleInputEmail1")
const password = document.querySelector("#exampleInputPassword1")

loginForm.addEventListener("submit", (e) => { 
    console.log("submitted")
    e.preventDefault();
    let success = false;

    fetch('http://localhost:3000/login', {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        email: email.value,
        password: password.value
      })
    })
    .then(response => response.json())
    .then(json => {
      success = json.success;
      success ? window.location.href = "./net.html" : alert("wrong credentials")
      console.log("server message: " + json.message)
    });
})