import React, { useState } from 'react';
import axios from 'axios';
import Logger from './Logger';
import './Login.css';

function Login({ onLoginSuccess }) {
  const [formData, setFormData] = useState({
    username: '',
    password: ''
  });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    Logger.info('Login attempt', { username: formData.username });

    try {
      const response = await axios.post('http://localhost:5000/api/auth/login', formData);
      
      if (response.data.success) {
        localStorage.setItem('token', response.data.token);
        localStorage.setItem('username', response.data.username);
        Logger.info('Login successful', { username: response.data.username });
        onLoginSuccess(response.data.token, response.data.username);
      } else {
        Logger.warn('Login failed', { message: response.data.message });
        setError(response.data.message);
      }
    } catch (err) {
      const errorMsg = err.response?.data?.message || 'Erro ao fazer login';
      Logger.error('Login error', err);
      setError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-container">
      <div className="login-box">
        <h1>WEBroker</h1>
        <h2>Login</h2>
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Usuário:</label>
            <input
              type="text"
              name="username"
              value={formData.username}
              onChange={handleChange}
              required
              autoComplete="username"
              placeholder="Digite seu usuário"
            />
          </div>
          <div className="form-group">
            <label>Senha:</label>
            <input
              type="password"
              name="password"
              value={formData.password}
              onChange={handleChange}
              required
              autoComplete="current-password"
              placeholder="Digite sua senha"
            />
          </div>
          {error && <div className="error-message">{error}</div>}
          <button type="submit" disabled={loading} className="login-button">
            {loading ? 'Entrando...' : 'Entrar'}
          </button>
        </form>
        <div className="demo-info">
          <p><strong>Usuários de demonstração:</strong></p>
          <p>admin / admin123</p>
          <p>trader / trader123</p>
        </div>
      </div>
    </div>
  );
}

export default Login;
