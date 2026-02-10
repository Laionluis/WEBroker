// Serviço de logging estruturado para o frontend
class Logger {
  static readonly LOG_LEVELS = {
    DEBUG: 'DEBUG',
    INFO: 'INFO',
    WARN: 'WARN',
    ERROR: 'ERROR'
  };

  static log(level, message, data = null) {
    const timestamp = new Date().toISOString();
    const logEntry = {
      timestamp,
      level,
      message,
      ...(data && { data }),
      userAgent: navigator.userAgent,
      url: window.location.href
    };

    // Log to console
    console[level === 'ERROR' ? 'error' : level === 'WARN' ? 'warn' : 'log'](
      `[${timestamp}] [${level}] ${message}`,
      data || ''
    );

    // Send to backend if available
    if (window.logToServer) {
      try {
        fetch('/api/logs', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(logEntry)
        }).catch(() => {}); // Silently fail if endpoint doesn't exist
      } catch (e) {
        // Ignore
      }
    }

    // Store in localStorage (last 50 logs)
    const logs = JSON.parse(localStorage.getItem('appLogs') || '[]');
    logs.push(logEntry);
    localStorage.setItem('appLogs', JSON.stringify(logs.slice(-50)));
  }

  static debug(message, data) {
    this.log(this.LOG_LEVELS.DEBUG, message, data);
  }

  static info(message, data) {
    this.log(this.LOG_LEVELS.INFO, message, data);
  }

  static warn(message, data) {
    this.log(this.LOG_LEVELS.WARN, message, data);
  }

  static error(message, error) {
    this.log(this.LOG_LEVELS.ERROR, message, {
      message: error?.message,
      stack: error?.stack,
      toString: error?.toString()
    });
  }

  static clearLogs() {
    localStorage.removeItem('appLogs');
  }

  static getLogs() {
    return JSON.parse(localStorage.getItem('appLogs') || '[]');
  }

  static downloadLogs() {
    const logs = this.getLogs();
    const dataStr = JSON.stringify(logs, null, 2);
    const element = document.createElement('a');
    element.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(dataStr));
    element.setAttribute('download', `logs-${new Date().toISOString().slice(0, 10)}.json`);
    element.style.display = 'none';
    document.body.appendChild(element);
    element.click();
    document.body.removeChild(element);
  }
}

// Global error handler
window.addEventListener('error', (event) => {
  Logger.error('Uncaught error', event.error);
});

window.addEventListener('unhandledrejection', (event) => {
  Logger.error('Unhandled promise rejection', event.reason);
});

// Log page visibility changes
document.addEventListener('visibilitychange', () => {
  Logger.info(`Page ${document.hidden ? 'hidden' : 'visible'}`);
});

export default Logger;
