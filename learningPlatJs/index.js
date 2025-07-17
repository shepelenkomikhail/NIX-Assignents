const email = document.querySelector("#formInputEmail")
const password = document.querySelector("#formInputPassword")

const form = document.querySelector("#form")

form.addEventListener("submit", (e) => { 
    console.log("submitted")
    e.preventDefault();
    let success = false;

    fetch('http://localhost:3000/signup', {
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
      success ? alert("success!!!!!") : alert("something went wrong")
      console.log("server message: " + json.message)
    });
})
