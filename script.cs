<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Giriş və Qeydiyyat | Beauty Blog</title>
  <link rel="stylesheet" href="style.css">
  <style>
    .auth-page {
      min-height: 100vh;
      display: flex;
      justify-content: center;
      align-items: center;
      background: #fffafc;
    }
    .auth-card {
      background: white;
      padding: 3rem;
      border-radius: 30px;
      box-shadow: 0 20px 50px rgba(217, 108, 138, 0.1);
      width: 100%;
      max-width: 450px;
      text-align: center;
    }
    .auth-card h2 { margin-bottom: 1.5rem; color: #2f2328; }
    .auth-card input {
      width: 100%;
      padding: 1rem;
      margin-bottom: 1rem;
      border: 1px solid #f2dbe3;
      border-radius: 15px;
      outline: none;
    }
    .auth-card button {
      width: 100%;
      padding: 1rem;
      background: linear-gradient(135deg, #d96c8a, #c6557d);
      color: white;
      border: none;
      border-radius: 999px;
      font-weight: bold;
      cursor: pointer;
      font-size: 1rem;
    }
    .toggle-text { margin-top: 1.5rem; color: #5c4e55; }
    .toggle-link { color: #d96c8a; cursor: pointer; font-weight: bold; text-decoration: underline; }
    .hidden { display: none; }
    #msg { margin-top: 15px; font-weight: bold; font-size: 0.9rem; }
  </style>
</head>
<body>

<div class="auth-page">
  <div class="auth-card">
    <!-- Giriş Formu -->
    <div id="login-box">
      <h2>Giriş Et</h2>
      <input type="text" id="l-user" placeholder="İstifadəçi adı">
      <input type="password" id="l-pass" placeholder="Şifrə">
      <button onclick="login()">Daxil Ol</button>
      <p class="toggle-text">Hesabın yoxdur? <span class="toggle-link" onclick="toggleAuth()">Qeydiyyatdan keç</span></p>
    </div>

    <!-- Qeydiyyat Formu -->
    <div id="signup-box" class="hidden">
      <h2>Yeni Hesab</h2>
      <input type="text" id="r-user" placeholder="Adınız">
      <input type="email" placeholder="Email ünvanı">
      <input type="password" id="r-pass" placeholder="Şifrə">
      <button onclick="signup()">Qeydiyyatı Tamamla</button>
      <p class="toggle-text">Artıq hesabın var? <span class="toggle-link" onclick="toggleAuth()">Giriş et</span></p>
    </div>
    <p id="msg"></p>
  </div>
</div>

<script>
  function toggleAuth() {
    document.getElementById('login-box').classList.toggle('hidden');
    document.getElementById('signup-box').classList.toggle('hidden');
    document.getElementById('msg').textContent = "";
  }

  function signup() {
    const user = document.getElementById('r-user').value;
    const pass = document.getElementById('r-pass').value;
    const msg = document.getElementById('msg');
    if(user && pass) {
      localStorage.setItem('db_user', user);
      localStorage.setItem('db_pass', pass);
      msg.style.color = "green";
      msg.textContent = "Qeydiyyat uğurludur! İndi giriş edin.";
      setTimeout(toggleAuth, 1200);
    } else {
      msg.style.color = "red";
      msg.textContent = "Bütün xanaları doldurun!";
    }
  }

  function login() {
    const user = document.getElementById('l-user').value;
    const pass = document.getElementById('l-pass').value;
    const msg = document.getElementById('msg');
    
    if(user === localStorage.getItem('db_user') && pass === localStorage.getItem('db_pass') && user !== "") {
      localStorage.setItem('isLoggedIn', 'true');
      localStorage.setItem('currentUser', user);
      window.location.href = 'index.html';
    } else {
      msg.style.color = "red";
      msg.textContent = "İstifadəçi adı və ya şifrə səhvdir!";
    }
  }
</script>
</body>
</html>