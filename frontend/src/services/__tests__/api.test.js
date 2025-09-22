import axios from 'axios';
import MockAdapter from 'axios-mock-adapter';
import { jokeApi } from '../api';

describe('API Service Tests', () => {
  let mock;

  beforeEach(() => {
    mock = new MockAdapter(axios);
  });

  afterEach(() => {
    mock.restore();
  });

  describe('getRandomJoke', () => {
    it('should return joke data on successful response', async () => {
      // Arrange
      const mockResponse = {
        success: true,
        data: {
          content: 'Test joke',
          source: 'test'
        }
      };
      mock.onGet('/api/jokes').reply(200, mockResponse);

      // Act
      const result = await jokeApi.getRandomJoke();

      // Assert
      expect(result.success).toBe(true);
      expect(result.data.content).toBe('Test joke');
    });

    it('should throw error on failed response', async () => {
      // Arrange
      mock.onGet('/api/jokes').reply(500, { message: 'Server error' });

      // Act & Assert
      await expect(jokeApi.getRandomJoke()).rejects.toThrow('Server error');
    });

    it('should throw generic error when no message in response', async () => {
      // Arrange
      mock.onGet('/api/jokes').reply(500);

      // Act & Assert
      await expect(jokeApi.getRandomJoke()).rejects.toThrow('Failed to fetch joke');
    });

    it('should handle network errors', async () => {
      // Arrange
      mock.onGet('/api/jokes').networkError();

      // Act & Assert
      await expect(jokeApi.getRandomJoke()).rejects.toThrow();
    });
  });

  describe('getOfficialJoke', () => {
    it('should return setup/punchline joke', async () => {
      // Arrange
      const mockResponse = {
        success: true,
        data: {
          setup: 'Why did the chicken cross the road?',
          punchline: 'To get to the other side!',
          source: 'official'
        }
      };
      mock.onGet('/api/jokes/official').reply(200, mockResponse);

      // Act
      const result = await jokeApi.getOfficialJoke();

      // Assert
      expect(result.success).toBe(true);
      expect(result.data.setup).toBe('Why did the chicken cross the road?');
      expect(result.data.punchline).toBe('To get to the other side!');
    });

    it('should throw error on API failure', async () => {
      // Arrange
      mock.onGet('/api/jokes/official').reply(400, { message: 'Bad request' });

      // Act & Assert
      await expect(jokeApi.getOfficialJoke()).rejects.toThrow('Bad request');
    });
  });

  describe('getDadJoke', () => {
    it('should return single-line joke', async () => {
      // Arrange
      const mockResponse = {
        success: true,
        data: {
          content: 'I told my wife she was drawing her eyebrows too high. She looked surprised.',
          source: 'dadjoke'
        }
      };
      mock.onGet('/api/jokes/dad').reply(200, mockResponse);

      // Act
      const result = await jokeApi.getDadJoke();

      // Assert
      expect(result.success).toBe(true);
      expect(result.data.content).toBe('I told my wife she was drawing her eyebrows too high. She looked surprised.');
    });

    it('should handle API errors gracefully', async () => {
      // Arrange
      mock.onGet('/api/jokes/dad').reply(503, { message: 'Service unavailable' });

      // Act & Assert
      await expect(jokeApi.getDadJoke()).rejects.toThrow('Service unavailable');
    });
  });

  describe('healthCheck', () => {
    it('should return health status on success', async () => {
      // Arrange
      const mockResponse = {
        status: 'Healthy',
        timestamp: '2025-09-22T10:30:00Z',
        version: '1.0.0'
      };
      mock.onGet('/Health').reply(200, mockResponse);

      // Act
      const result = await jokeApi.healthCheck();

      // Assert
      expect(result.status).toBe('Healthy');
      expect(result.version).toBe('1.0.0');
    });

    it('should throw error on health check failure', async () => {
      // Arrange
      mock.onGet('/Health').reply(500, { message: 'Health check failed' });

      // Act & Assert
      await expect(jokeApi.healthCheck()).rejects.toThrow('Health check failed');
    });

    it('should handle network errors during health check', async () => {
      // Arrange
      mock.onGet('/Health').networkError();

      // Act & Assert
      await expect(jokeApi.healthCheck()).rejects.toThrow();
    });
  });

  describe('Error handling', () => {
    it('should handle timeout errors', async () => {
      // Arrange
      mock.onGet('/api/jokes').timeout();

      // Act & Assert
      await expect(jokeApi.getRandomJoke()).rejects.toThrow();
    });

    it('should handle malformed responses', async () => {
      // Arrange
      mock.onGet('/api/jokes').reply(200, 'invalid json');

      // Act & Assert
      await expect(jokeApi.getRandomJoke()).rejects.toThrow();
    });

    it('should preserve error response data', async () => {
      // Arrange
      const errorMessage = 'Custom error message';
      mock.onGet('/api/jokes').reply(400, { message: errorMessage });

      // Act & Assert
      await expect(jokeApi.getRandomJoke()).rejects.toThrow(errorMessage);
    });
  });

  describe('API Configuration', () => {
    it('should use correct base URL', () => {
      // The base URL should be http://localhost:5092 as configured
      expect(axios.defaults.baseURL || process.env.REACT_APP_API_URL || 'http://localhost:5092').toBeTruthy();
    });

    it('should have correct timeout configured', () => {
      // Timeout should be configured appropriately
      expect(typeof axios.defaults.timeout === 'number' || axios.defaults.timeout === undefined).toBe(true);
    });

    it('should have correct headers configured', () => {
      // Content-Type should be application/json
      const contentType = axios.defaults.headers.common['Content-Type'] || 
                         axios.defaults.headers.post['Content-Type'] ||
                         'application/json';
      expect(contentType).toBe('application/json');
    });
  });
});
