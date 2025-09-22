import React from 'react';
import PropTypes from 'prop-types';

const Joke = ({ joke, loading, error }) => {
  if (loading) {
    return (
      <div className="joke-display loading">
        <div className="loading-spinner"></div>
        <p>Loading joke...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="joke-display error">
        <p>❌ {error}</p>
        <p>Please try again!</p>
      </div>
    );
  }

  if (!joke) {
    return (
      <div className="joke-display placeholder">
        <p>Click the button to get a joke!</p>
      </div>
    );
  }

  return (
    <div className="joke-display" data-testid="joke-content">
      {joke.setup && joke.punchline ? (
        <div className="setup-punchline-joke">
          <p className="setup">{joke.setup}</p>
          <p className="punchline">{joke.punchline}</p>
        </div>
      ) : (
        <div className="single-line-joke">
          <p>{joke.joke || joke.content}</p>
        </div>
      )}
      <div className="joke-metadata">
        <small>Source: {joke.source}</small>
      </div>
    </div>
  );
};

Joke.propTypes = {
  joke: PropTypes.shape({
    setup: PropTypes.string,
    punchline: PropTypes.string,
    joke: PropTypes.string,
    content: PropTypes.string,
    source: PropTypes.string
  }),
  loading: PropTypes.bool,
  error: PropTypes.string
};

Joke.defaultProps = {
  joke: null,
  loading: false,
  error: null
};

export default Joke;
