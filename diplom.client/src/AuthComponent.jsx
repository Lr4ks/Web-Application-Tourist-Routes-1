import React, { useState } from 'react';
import { useAuth } from './auth-context';
import AuthForm from './AuthForm';
import RegisterForm from './RegisterForm';

function AuthComponent() {
    const { login, user } = useAuth();
    const [showRegister, setShowRegister] = useState(false);

    if (user) {
        return null; 
    }

    return (
        <div className="background">
            {showRegister ? (
                <>
                    <RegisterForm />
                    <button onClick={() => setShowRegister(false)}>Back to Login</button>
                </>
            ) : (
                <>
                    <AuthForm onLogin={login} />
                    <button onClick={() => setShowRegister(true)}>Create Account</button>
                </>
            )}
        </div>
    );
}

export default AuthComponent;