import React, { useState, useEffect } from 'react';
import Logger from './Logger';
import './DebugPanel.css';

function DebugPanel() {
  const [isOpen, setIsOpen] = useState(false);
  const [logs, setLogs] = useState([]);
  const [filter, setFilter] = useState('');

  useEffect(() => {
    // Atualizar logs a cada segundo
    const interval = setInterval(() => {
      setLogs(Logger.getLogs());
    }, 1000);

    return () => clearInterval(interval);
  }, []);

  const filteredLogs = logs.filter(log => 
    log.message.toLowerCase().includes(filter.toLowerCase()) ||
    log.level.toLowerCase().includes(filter.toLowerCase())
  );

  const handleClearLogs = () => {
    Logger.clearLogs();
    setLogs([]);
  };

  const handleDownloadLogs = () => {
    Logger.downloadLogs();
  };

  if (!isOpen) {
    return (
      <button className="debug-toggle" onClick={() => setIsOpen(true)}>
        🔧 Debug
      </button>
    );
  }

  return (
    <div className="debug-panel">
      <div className="debug-header">
        <h3>🔧 Debug Panel</h3>
        <button className="debug-close" onClick={() => setIsOpen(false)}>✕</button>
      </div>

      <div className="debug-controls">
        <input
          type="text"
          placeholder="Filtrar logs..."
          value={filter}
          onChange={(e) => setFilter(e.target.value)}
          className="debug-filter"
        />
        <button onClick={handleDownloadLogs} title="Download logs">⬇️</button>
        <button onClick={handleClearLogs} title="Limpar logs">🗑️</button>
      </div>

      <div className="debug-stats">
        <span>Total: {filteredLogs.length}</span>
        <span>Erros: {filteredLogs.filter(l => l.level === 'ERROR').length}</span>
        <span>Avisos: {filteredLogs.filter(l => l.level === 'WARN').length}</span>
      </div>

      <div className="debug-logs">
        {filteredLogs.length === 0 ? (
          <div className="debug-empty">Nenhum log para exibir</div>
        ) : (
          filteredLogs.map((log, idx) => (
            <div key={idx} className={`debug-log debug-log-${log.level.toLowerCase()}`}>
              <span className="debug-time">
                {new Date(log.timestamp).toLocaleTimeString()}
              </span>
              <span className="debug-level">{log.level}</span>
              <span className="debug-message">{log.message}</span>
              {log.data && (
                <details className="debug-data">
                  <summary>Dados</summary>
                  <pre>{JSON.stringify(log.data, null, 2)}</pre>
                </details>
              )}
            </div>
          ))
        )}
      </div>
    </div>
  );
}

export default DebugPanel;
