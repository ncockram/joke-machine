import React from 'react';
import './App.css';

function App() {
  return (
    <div className="App">
      <header className="App-header">
        <h1>Welcome To Joke-Machine</h1>
        <button className="joke-button">
          New Joke?
        </button>
        <div className="joke-display">
          Click the button to get a joke!
        </div>
      </header>
      <footer className="App-footer">
        Loading time: {new Date().toLocaleString()}
      </footer>
    </div>
  );
}

export default App;
