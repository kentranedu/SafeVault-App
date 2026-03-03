// roles.js
// Role-based access control for users

// Example user object: { username: 'alice', role: 'admin' }

function assignRole(user, role) {
    user.role = role;
    return user;
}

function isAdmin(user) {
    return user.role === 'admin';
}

function restrictToRole(requiredRole) {
    return function (req, res, next) {
        const user = req.user;
        if (!user || user.role !== requiredRole) {
            return res.status(403).send('Access denied.');
        }
        next();
    };
}

// Example usage in Express:
// app.get('/admin', restrictToRole('admin'), (req, res) => {
//     res.send('Welcome to Admin Dashboard');
// });

module.exports = { assignRole, isAdmin, restrictToRole };
