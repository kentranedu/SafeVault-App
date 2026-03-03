// auth.js
// User login functionality with secure password hashing

const bcrypt = require('bcrypt');
const { getUserByUsername } = require('./dbQueries');

const SALT_ROUNDS = 12;

// Hash a password securely
async function hashPassword(password) {
    return await bcrypt.hash(password, SALT_ROUNDS);
}

// Authenticate user by username and password
async function authenticateUser(username, password, callback) {
    getUserByUsername(username, async (err, user) => {
        if (err || !user) {
            return callback(false);
        }
        // Compare hashed password
        const match = await bcrypt.compare(password, user.password);
        callback(match);
    });
}

module.exports = { hashPassword, authenticateUser };
