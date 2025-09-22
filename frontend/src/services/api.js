import axios from 'axios';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5092';

// Create axios instance with default config
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Add response interceptor for error handling
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    // API Error logging removed for production
    return Promise.reject(error);
  }
);

// Generic API call wrapper to eliminate duplicate error handling
const makeApiCall = async (endpoint, defaultErrorMessage) => {
  try {
    const response = await apiClient.get(endpoint);
    return response.data;
  } catch (error) {
    throw new Error(error.response?.data?.message || defaultErrorMessage);
  }
};

export const jokeApi = {
  // Get a random joke from any available API
  getRandomJoke: async () => {
    return makeApiCall('/api/jokes', 'Failed to fetch joke');
  },

  // Get joke specifically from Official Joke API
  getOfficialJoke: async () => {
    return makeApiCall('/api/jokes/official', 'Failed to fetch official joke');
  },

  // Get joke specifically from Dad Joke API
  getDadJoke: async () => {
    return makeApiCall('/api/jokes/dad', 'Failed to fetch dad joke');
  },

  // Health check endpoint
  checkHealth: async () => {
    return makeApiCall('/health', 'Health check failed');
  }
};

export default jokeApi;
