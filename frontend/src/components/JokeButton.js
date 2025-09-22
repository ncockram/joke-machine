import React from 'react';
import PropTypes from 'prop-types';

const JokeButton = ({ onClick, loading }) => {
  return (
    <button 
      className={`joke-button ${loading ? 'loading' : ''}`}
      onClick={onClick}
      disabled={loading}
    >
      {loading ? 'Loading...' : 'New Joke?'}
    </button>
  );
};

JokeButton.propTypes = {
  onClick: PropTypes.func.isRequired,
  loading: PropTypes.bool
};

JokeButton.defaultProps = {
  loading: false
};

export default JokeButton;
