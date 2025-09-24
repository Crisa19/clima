body {
    margin: 0;
    padding: 0;
    font-family: Arial, sans-serif;
    height: 100vh;
    display: flex;
    justify-content: center;
    align-items: center;
    transition: background 1s ease;
}

/* --- Diferentes fondos según el clima --- */
body.sunny {
    background: linear-gradient(135deg, #fddb92, #d1fdff);
}

body.cloudy {
    background: linear-gradient(135deg, #757f9a, #d7dde8);
}

body.rain {
    background: linear-gradient(135deg, #3a6073, #16222a);
}

body.storm {
    background: linear-gradient(135deg, #232526, #414345);
}

body.snow {
    background: linear-gradient(135deg, #e0eafc, #cfdef3);
}

.app {
    background: #ffffffdd;
    padding: 30px;
    border-radius: 20px;
    box-shadow: 0px 8px 25px rgba(0, 0, 0, 0.2);
    text-align: center;
    width: 300px;
}

h1 {
    margin-bottom: 20px;
    color: #333;
}

input {
    width: 80%;
    padding: 10px;
    border: 2px solid #4facfe;
    border-radius: 8px;
    outline: none;
    margin-bottom: 15px;
    font-size: 14px;
    text-align: center;
}

button {
    background: #4facfe;
    color: white;
    border: none;
    padding: 10px 20px;
    border-radius: 8px;
    cursor: pointer;
    font-size: 14px;
    transition: 0.3s;
}

button:hover {
    background: #0099ff;
}

#container {
    margin-top: 20px;
    padding: 15px;
    background: #f3faff;
    border-radius: 10px;
    box-shadow: inset 0 0 8px rgba(0, 0, 0, 0.1);
    font-size: 16px;
}

#container p {
    margin: 5px 0;
}
