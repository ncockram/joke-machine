import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import App from '../../App';

describe('Joke Machine Frontend Contract Tests', () => {
  test('should render Welcome To Joke-Machine title', () => {
    render(<App />);
    const title = screen.getByText(/Welcome To Joke-Machine/i);
    expect(title).toBeInTheDocument();
  });

  test('should render New Joke button', () => {
    render(<App />);
    const button = screen.getByText(/New Joke\?/i);
    expect(button).toBeInTheDocument();
  });

  test('should render joke display area', () => {
    render(<App />);
    const jokeDisplay = screen.getByText(/Click the button to get a joke!/i);
    expect(jokeDisplay).toBeInTheDocument();
  });

  test('should render timestamped footer', () => {
    render(<App />);
    const footer = screen.getByText(/Loading time:/i);
    expect(footer).toBeInTheDocument();
  });

  test('should call API when New Joke button is clicked', async () => {
    // This test will fail until API integration is implemented
    render(<App />);
    const button = screen.getByText(/New Joke\?/i);
    
    fireEvent.click(button);
    
    // Should call backend API and display joke
    await waitFor(() => {
      // This assertion will fail until implementation
      expect(screen.queryByText(/Click the button to get a joke!/i)).not.toBeInTheDocument();
    });
  });

  test('should display joke content after API call', async () => {
    // This test will fail until joke display is implemented
    render(<App />);
    const button = screen.getByText(/New Joke\?/i);
    
    fireEvent.click(button);
    
    await waitFor(() => {
      // Should display actual joke content
      // This will fail until joke fetching is implemented
      const jokeContent = screen.getByTestId('joke-content');
      expect(jokeContent).toBeInTheDocument();
    });
  });

  test('should handle API errors gracefully', async () => {
    // This test will fail until error handling is implemented
    // Mock API failure scenario
    global.fetch = jest.fn(() =>
      Promise.reject(new Error('API Error'))
    );

    render(<App />);
    const button = screen.getByText(/New Joke\?/i);
    
    fireEvent.click(button);
    
    await waitFor(() => {
      // Should show error message instead of crashing
      // This will fail until error handling is implemented
      const errorMessage = screen.getByText(/error/i);
      expect(errorMessage).toBeInTheDocument();
    });

    global.fetch.mockRestore();
  });
});