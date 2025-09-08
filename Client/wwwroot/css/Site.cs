/* Layout container */
.layout - container {
display: flex;
    flex - direction: column;
    min - height: 100vh;
    font - family: 'Segoe UI', Tahoma, Geneva, Verdana, sans - serif;
color: #333;
}

/* Header with gradient background */
.header {
    background: linear - gradient(135deg, #6a11cb, #2575fc);
    color: #fff;
    padding: 1rem 2rem;
display: flex;
justify - content: space - between;
align - items: center;
}

.header h1
{
    margin: 0;
    font-size: 1.8rem;
}

.header nav a {
    margin-right: 1rem;
color: #fff;
    text - decoration: none;
font - weight: 500;
}

.header nav a:hover {
    text-decoration: underline;
}

.logout - btn {
    background - color: #ff4d4f;
    border: none;
color: #fff;
    padding: 0.4rem 0.8rem;
    border - radius: 5px;
cursor: pointer;
}

.logout - btn:hover {
    background-color: #d9363e;
}

/* Main content with animated gradient background */
.main - content {
flex: 1;
padding: 2rem;
background: linear - gradient(270deg, #ff9a9e, #fad0c4, #a18cd1, #fbc2eb);
    background - size: 800 % 800 %;
animation: gradientAnimation 15s ease infinite;
color: #222;
    min - height: 80vh;
}

/* Footer */
.footer {
    background-color: #222;
    color: #fff;
    text - align: center;
padding: 1rem;
}

/* Gradient animation */
@keyframes gradientAnimation
{
    0% { background - position:0 % 50 %; }
    50% { background - position:100 % 50 %; }
    100% { background - position:0 % 50 %; }
}

/* Links inside main content */
.main - content a {
    color: #2575fc;
    font - weight: 600;
}

.main - content a: hover {
    text - decoration: underline;
}

