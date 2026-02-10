import React, { useState, useEffect } from 'react';
import Login from './Login';
import OrderGenerator from './OrderGenerator';
import DebugPanel from './DebugPanel';
import Logger from './Logger';
import './App.css';

function App() {
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [token, setToken] = useState(null);
  const [username, setUsername] = useState(null);

  useEffect(() => {
    // Check if user is already logged in
    const storedToken = localStorage.getItem('token');
    const storedUsername = localStorage.getItem('username');
    
    Logger.info('App initialized', { authenticated: !!storedToken });
    
    if (storedToken && storedUsername) {
      setToken(storedToken);
      setUsername(storedUsername);
      setIsAuthenticated(true);
      Logger.info('User auto-login from localStorage', { username: storedUsername });
    }
  }, []);

  const handleLoginSuccess = (token, username) => {
    setToken(token);
    setUsername(username);
    setIsAuthenticated(true);
    Logger.info('User logged in', { username });
  };

  const handleLogout = () => {
    Logger.info('User logged out', { username });
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    setToken(null);
    setUsername(null);
    setIsAuthenticated(false);
  };

  return (
    <>
      {!isAuthenticated ? (
        <Login onLoginSuccess={handleLoginSuccess} />
      ) : (
        <OrderGenerator token={token} username={username} onLogout={handleLogout} />
      )}
      <DebugPanel />
    </>
  );
}

export default App;
