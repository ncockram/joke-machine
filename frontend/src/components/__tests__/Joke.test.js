import { render, screen, fireEvent } from '@testing-library/react';
import Joke from '../Joke';

describe('Joke Component Tests', () => {
  test('should render joke content when provided', () => {
    // This test will fail until Joke component is implemented
    const jokeData = {
      setup: 'Why did the chicken cross the road?',
      punchline: 'To get to the other side!'
    };
    
    render(<Joke joke={jokeData} />);
    
    expect(screen.getByText(jokeData.setup)).toBeInTheDocument();
    expect(screen.getByText(jokeData.punchline)).toBeInTheDocument();
  });

  test('should render single-line joke when provided', () => {
    // This test will fail until Joke component handles single-line jokes
    const jokeData = {
      joke: 'I told my wife she was drawing her eyebrows too high. She looked surprised.'
    };
    
    render(<Joke joke={jokeData} />);
    
    expect(screen.getByText(jokeData.joke)).toBeInTheDocument();
  });

  test('should render loading state', () => {
    // This test will fail until loading state is implemented
    render(<Joke joke={null} loading={true} />);
    
    expect(screen.getByText(/loading/i)).toBeInTheDocument();
  });

  test('should render error state', () => {
    // This test will fail until error state is implemented
    render(<Joke joke={null} error="Failed to load joke" />);
    
    expect(screen.getByText(/failed to load joke/i)).toBeInTheDocument();
  });
});
