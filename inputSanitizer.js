// inputSanitizer.js
// Sanitizes and validates user inputs for web forms

function sanitizeInput(input) {
    // Remove script tags and HTML
    input = input.replace(/<[^>]*>?/gm, "");
    // Remove SQL meta-characters
    input = input.replace(/["'`;--]/g, "");
    // Remove potentially dangerous characters
    input = input.replace(/[\\/]/g, "");
    // Trim whitespace
    input = input.trim();
    return input;
}

function validateUsername(username) {
    // Only allow alphanumeric and underscores, 3-20 chars
    const sanitized = sanitizeInput(username);
    const valid = /^[A-Za-z0-9_]{3,20}$/.test(sanitized);
    return valid ? sanitized : null;
}

function validateEmail(email) {
    // Basic email format check
    const sanitized = sanitizeInput(email);
    const valid = /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(sanitized);
    return valid ? sanitized : null;
}

// Example usage:
// const safeUsername = validateUsername(userInputUsername);
// const safeEmail = validateEmail(userInputEmail);

module.exports = { sanitizeInput, validateUsername, validateEmail };