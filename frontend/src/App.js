import React, { useState } from 'react';
import './App.css';
import Joke from './components/Joke';
import JokeButton from './components/JokeButton';
import Footer from './components/Footer';
import { jokeApi } from './services/api';

function App() {
  const [joke, setJoke] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const handleGetJoke = async () => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await jokeApi.getRandomJoke();
      if (response.success && response.data) {
        setJoke(response.data);
      } else {
        setError(response.error || 'Failed to load joke');
      }
    } catch (err) {
      setError(err.message || 'Failed to load joke');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="App">
      <header className="App-header">
        <h1>Welcome To Joke-Machine</h1>
        <JokeButton onClick={handleGetJoke} loading={loading} />
        <Joke joke={joke} loading={loading} error={error} />
      </header>
      <Footer />
    </div>
  );
}

export default App;
