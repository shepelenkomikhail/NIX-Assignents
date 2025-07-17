import http from "http";
import fs from "fs";

const server = http.createServer((req, res) => {
  res.setHeader("Access-Control-Allow-Origin", "http://127.0.0.1:5500");
  res.setHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
  res.setHeader("Access-Control-Allow-Headers", "Content-Type");

  if (req.method === "OPTIONS") {
    res.writeHead(204, {
      "Access-Control-Allow-Origin": "http://127.0.0.1:5500",
      "Access-Control-Allow-Methods": "GET, POST, OPTIONS",
      "Access-Control-Allow-Headers": "Content-Type",
      "Content-Length": "0"
    });
    return res.end();
  }

  if (req.url === "/login" && req.method === "POST") {
    let body = "";

    req.on("data", chunk => {
      body += chunk.toString();
    });

    req.on("end", () => {
      const { email, password } = JSON.parse(body);
      console.log("Received:", email, password);

      fs.readFile("./data.json", (err, dataBuffer) => {
        if (err) {
          res.writeHead(500);
          res.end("Error reading data");
          return;
        }

        const users = JSON.parse(dataBuffer);
        const foundUser = users.find(user => user.email === email && user.password === password);

        if (foundUser) {
          res.writeHead(200, { "Content-Type": "application/json" });
          res.end(JSON.stringify({ success: true, message: "Login successful" }));
        } else {
          res.writeHead(401, { "Content-Type": "application/json" });
          res.end(JSON.stringify({ success: false, message: "Invalid credentials" }));
        }
      });
    });
  } else if (req.url === "/signup" && req.method === "POST") {
    let body = "";

    req.on("data", chunk => {
      body += chunk.toString();
    });

    req.on("end", () => {
        const newUser = JSON.parse(body);
        console.log("Received:", newUser.email, newUser.password);

        fs.readFile("./data.json", (err, dataBuffer) => {
          if (err) {
            console.error("Error reading data:", err);
            res.writeHead(500, { "Content-Type": "application/json" });
            res.end(JSON.stringify({ success: false, message: "Error reading data" }));
            return;
          }

          let users = [];
          try {
            users = JSON.parse(dataBuffer);
          } catch (parseErr) {
            console.error("Error parsing JSON:", parseErr);
          }

          users.push(newUser);

          fs.writeFile("./data.json", JSON.stringify(users, null, 2), (writeErr) => {
            if (writeErr) {
              console.error("Error writing file:", writeErr);
              res.writeHead(500, { "Content-Type": "application/json" });
              res.end(JSON.stringify({ success: false, message: "Error saving user" }));
              return;
            }

            console.log("User added successfully");
            res.writeHead(200, { "Content-Type": "application/json" });
            res.end(JSON.stringify({ success: true, message: "Signup successful" }));
          });
        });
      });
  } else {
    res.writeHead(404);
    res.end("Not Found");
  }
});

server.listen(3000, () => {
  console.log("Server running at http://localhost:3000/");
});