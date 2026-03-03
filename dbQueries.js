// dbQueries.js
// Secure parameterized queries for user data

const sqlite3 = require('sqlite3').verbose();
const db = new sqlite3.Database('database.sql');

// Securely retrieve user info by username
function getUserByUsername(username, callback) {
    const query = 'SELECT * FROM users WHERE username = ?';
    db.get(query, [username], (err, row) => {
        callback(err, row);
    });
}

// Securely search users by email
function getUserByEmail(email, callback) {
    const query = 'SELECT * FROM users WHERE email = ?';
    db.get(query, [email], (err, row) => {
        callback(err, row);
    });
}

// Secure login check
function checkLogin(username, password, callback) {
    const query = 'SELECT * FROM users WHERE username = ? AND password = ?';
    db.get(query, [username, password], (err, row) => {
        callback(err, row);
    });
}

module.exports = { getUserByUsername, getUserByEmail, checkLogin };