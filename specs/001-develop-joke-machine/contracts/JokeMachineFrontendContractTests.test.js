import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { rest } from 'msw';
import { setupServer } from 'msw/node';
import App from '../App';

// Mock server for API contract testing
const server = setupServer(
  rest.get('/api/jokes/random', (req, res, ctx) => {
    return res(ctx.json({
      id: '123',
      content: 'Why did the scarecrow win an award? Because he was outstanding in his field!',
      setup: null,
      punchline: null,
      source: 'icanhazdadjoke',
      category: null,
      timestamp: '2025-09-21T10:30:00Z'
    }));
  }),

  rest.get('/api/health', (req, res, ctx) => {
    return res(ctx.json({
      status: 'healthy',
      timestamp: '2025-09-21T10:30:00Z'
    }));
  })
);

beforeAll(() => server.listen());
afterEach(() => server.resetHandlers());
afterAll(() => server.close());

describe('Joke Machine Frontend Contract Tests', () => {
  beforeEach(() => {
    // Reset any mocks before each test
    jest.clearAllMocks();
  });

  test('should display required UI elements on initial load', () => {
    // Act
    render(<App />);

    // Assert - Verify FR-001: Welcome message
    expect(screen.getByText('Welcome To Joke-Machine')).toBeInTheDocument();
    expect(screen.getByText('Welcome To Joke-Machine')).toHaveStyle('text-align: center');

    // Assert - Verify FR-002: New Joke button
    const newJokeButton = screen.getByRole('button', { name: /new joke\?/i });
    expect(newJokeButton).toBeInTheDocument();
    expect(newJokeButton).toHaveStyle('text-align: center');

    // Assert - Verify FR-003: Empty joke display area
    const jokeArea = screen.getByTestId('joke-display-area');
    expect(jokeArea).toBeInTheDocument();
    expect(jokeArea).toBeEmptyDOMElement();
    expect(jokeArea).toHaveStyle('text-align: center');

    // Assert - Verify FR-007: Footer with timestamp
    const footer = screen.getByTestId('footer');
    expect(footer).toBeInTheDocument();
    expect(footer).toHaveStyle('text-align: center');
    expect(footer.textContent).toMatch(/last updated:/i);
  });

  test('should display joke after button click', async () => {
    // Arrange
    const user = userEvent.setup();
    render(<App />);

    // Act - Verify FR-004 & FR-005: Click button and display joke
    const newJokeButton = screen.getByRole('button', { name: /new joke\?/i });
    await user.click(newJokeButton);

    // Assert
    await waitFor(() => {
      const jokeArea = screen.getByTestId('joke-display-area');
      expect(jokeArea).toHaveTextContent('Why did the scarecrow win an award? Because he was outstanding in his field!');
      expect(jokeArea).toHaveStyle('text-align: center');
    });

    // Assert - Verify FR-008: Footer timestamp updates
    await waitFor(() => {
      const footer = screen.getByTestId('footer');
      expect(footer.textContent).toMatch(/last updated:/i);
    });
  });

  test('should clear previous joke and display new one on subsequent clicks', async () => {
    // Arrange
    const user = userEvent.setup();
    
    // Mock different responses for sequential calls
    server.use(
      rest.get('/api/jokes/random', (req, res, ctx) => {
        const callCount = req.url.searchParams.get('call') || '1';
        if (callCount === '1') {
          return res(ctx.json({
            id: '123',
            content: 'First joke content',
            setup: null,
            punchline: null,
            source: 'icanhazdadjoke',
            category: null,
            timestamp: '2025-09-21T10:30:00Z'
          }));
        } else {
          return res(ctx.json({
            id: '456',
            content: 'Second joke content',
            setup: null,
            punchline: null,
            source: 'icanhazdadjoke',
            category: null,
            timestamp: '2025-09-21T10:31:00Z'
          }));
        }
      })
    );

    render(<App />);
    const newJokeButton = screen.getByRole('button', { name: /new joke\?/i });

    // Act - First click
    await user.click(newJokeButton);
    await waitFor(() => {
      expect(screen.getByTestId('joke-display-area')).toHaveTextContent('First joke content');
    });

    // Act - Second click (verify FR-006: Clear previous joke)
    await user.click(newJokeButton);
    await waitFor(() => {
      const jokeArea = screen.getByTestId('joke-display-area');
      expect(jokeArea).toHaveTextContent('Second joke content');
      expect(jokeArea).not.toHaveTextContent('First joke content');
    });
  });

  test('should handle API errors gracefully', async () => {
    // Arrange
    server.use(
      rest.get('/api/jokes/random', (req, res, ctx) => {
        return res(
          ctx.status(503),
          ctx.json({
            error: 'Service Busted - Try Again Later',
            message: 'All external joke APIs are currently unavailable',
            timestamp: '2025-09-21T10:30:00Z'
          })
        );
      })
    );

    const user = userEvent.setup();
    render(<App />);

    // Act
    const newJokeButton = screen.getByRole('button', { name: /new joke\?/i });
    await user.click(newJokeButton);

    // Assert - Verify FR-009: Error handling
    await waitFor(() => {
      const jokeArea = screen.getByTestId('joke-display-area');
      expect(jokeArea).toHaveTextContent('Service Busted - Try Again Later');
    });
  });

  test('should disable button during API request', async () => {
    // Arrange
    let resolvePromise;
    const delayedPromise = new Promise((resolve) => {
      resolvePromise = resolve;
    });

    server.use(
      rest.get('/api/jokes/random', async (req, res, ctx) => {
        await delayedPromise;
        return res(ctx.json({
          id: '123',
          content: 'Test joke',
          setup: null,
          punchline: null,
          source: 'icanhazdadjoke',
          category: null,
          timestamp: '2025-09-21T10:30:00Z'
        }));
      })
    );

    const user = userEvent.setup();
    render(<App />);
    const newJokeButton = screen.getByRole('button', { name: /new joke\?/i });

    // Act - Click button
    await user.click(newJokeButton);

    // Assert - Verify FR-011: Button disabled during request
    expect(newJokeButton).toBeDisabled();

    // Complete the request
    resolvePromise(null);

    // Assert - Button should be re-enabled
    await waitFor(() => {
      expect(newJokeButton).not.toBeDisabled();
    });
  });

  test('should handle setup/punchline joke format', async () => {
    // Arrange
    server.use(
      rest.get('/api/jokes/random', (req, res, ctx) => {
        return res(ctx.json({
          id: '789',
          content: null,
          setup: 'Why don\'t scientists trust atoms?',
          punchline: 'Because they make up everything!',
          source: 'official-joke-api',
          category: 'science',
          timestamp: '2025-09-21T10:30:00Z'
        }));
      })
    );

    const user = userEvent.setup();
    render(<App />);

    // Act
    const newJokeButton = screen.getByRole('button', { name: /new joke\?/i });
    await user.click(newJokeButton);

    // Assert
    await waitFor(() => {
      const jokeArea = screen.getByTestId('joke-display-area');
      expect(jokeArea).toHaveTextContent('Why don\'t scientists trust atoms?');
      expect(jokeArea).toHaveTextContent('Because they make up everything!');
    });
  });

  test('should center all elements as specified', () => {
    // Act
    render(<App />);

    // Assert - All main elements should be centered
    expect(screen.getByText('Welcome To Joke-Machine')).toHaveStyle('text-align: center');
    expect(screen.getByRole('button', { name: /new joke\?/i })).toHaveStyle('text-align: center');
    expect(screen.getByTestId('joke-display-area')).toHaveStyle('text-align: center');
    expect(screen.getByTestId('footer')).toHaveStyle('text-align: center');
  });

  test('should format footer timestamp correctly', () => {
    // Act
    render(<App />);

    // Assert
    const footer = screen.getByTestId('footer');
    expect(footer.textContent).toMatch(/Last updated: \d{2}\/\d{2}\/\d{4} \d{2}:\d{2}:\d{2}/);
  });
});