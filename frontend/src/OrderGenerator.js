import React, { useState } from 'react';
import axios from 'axios';
import Logger from './Logger';

function OrderGenerator({ token, username, onLogout }) {
  const [formData, setFormData] = useState({
    symbol: 'PETR4',
    side: 'Compra',
    quantity: 100,
    price: 10.50
  });

  const [responses, setResponses] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: name === 'quantity' ? parseInt(value) || 0 : name === 'price' ? parseFloat(value) || 0 : value
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    Logger.info('Order submission started', formData);

    try {
      const res = await axios.post('http://localhost:5000/api/orders/send', formData, {
        headers: {
          'Authorization': `Bearer ${token}`
        }
      });
      const responseData = {
        ...res.data,
        timestamp: new Date().toLocaleTimeString(),
        symbol: formData.symbol,
        side: formData.side,
        quantity: formData.quantity,
        price: formData.price
      };
      setResponses(prev => [responseData, ...prev]);
      Logger.info('Order submitted successfully', responseData);
      setFormData(prev => ({ ...prev, quantity: 100, price: 10.50 }));
    } catch (err) {
      if (err.response?.status === 401) {
        const errorMsg = 'Sessão expirada. Faça login novamente.';
        Logger.warn('Session expired', { status: 401 });
        setError(errorMsg);
        setTimeout(() => onLogout(), 2000);
      } else {
        const errorMsg = err.response?.data?.message || err.message;
        Logger.error('Order submission failed', err);
        setError(errorMsg);
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container">
      <div className="header">
        <h1>Order Generator</h1>
        <div className="user-info">
          <span>Bem-vindo, <strong>{username}</strong></span>
          <button onClick={onLogout} className="logout-button">Sair</button>
        </div>
      </div>
      <div className="main-content">
        <form onSubmit={handleSubmit} className="form">
          <div className="form-group">
            <label>Símbolo:</label>
            <select name="symbol" value={formData.symbol} onChange={handleChange}>
              <option>PETR4</option>
              <option>VALE3</option>
              <option>VIIA4</option>
            </select>
          </div>

          <div className="form-group">
            <label>Lado:</label>
            <select name="side" value={formData.side} onChange={handleChange}>
              <option>Compra</option>
              <option>Venda</option>
            </select>
          </div>

          <div className="form-group">
            <label>Quantidade:</label>
            <input 
              type="number" 
              name="quantity" 
              value={formData.quantity} 
              onChange={handleChange}
              min="1"
              max="99999"
            />
          </div>

          <div className="form-group">
            <label>Preço:</label>
            <input 
              type="number" 
              name="price" 
              value={formData.price} 
              onChange={handleChange}
              step="0.01"
              min="0.01"
              max="999.99"
            />
          </div>

          <button type="submit" disabled={loading}>
            {loading ? 'Enviando...' : 'Enviar Ordem'}
          </button>
        </form>

        <div className="responses-section">
          <h2>Histórico de Ordens</h2>
          {error && <div className="error">Erro: {error}</div>}
          
          {responses.length === 0 ? (
            <p className="no-responses">Nenhuma ordem enviada ainda</p>
          ) : (
            <div className="responses-list">
              {responses.map((response, index) => (
                <div key={index} className={`response ${response.success ? 'success' : 'rejected'}`}>
                  <div className="response-header">
                    <span className="timestamp">{response.timestamp}</span>
                    <span className="status">{response.success ? '✓ Aceita' : '✗ Rejeitada'}</span>
                  </div>
                  <p><strong>Símbolo:</strong> {response.symbol}</p>
                  <p><strong>Lado:</strong> {response.side}</p>
                  <p><strong>Quantidade:</strong> {response.quantity}</p>
                  <p><strong>Preço:</strong> R$ {response.price.toFixed(2)}</p>
                  <p><strong>Mensagem:</strong> {response.message}</p>
                  {response.orderId && <p><strong>ID da Ordem:</strong> {response.orderId}</p>}
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export default OrderGenerator;
