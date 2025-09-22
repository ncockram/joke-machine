// Test utilities to eliminate code duplication across test files
import { screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

/**
 * Common joke response data for testing
 */
export const mockJokeResponses = {
  setupPunchline: {
    id: '123',
    content: null,
    setup: 'Why did the chicken cross the road?',
    punchline: 'To get to the other side!',
    source: 'official-joke-api',
    category: 'general',
    timestamp: '2025-09-21T10:30:00Z'
  },
  
  singleLine: {
    id: '456',
    content: 'Why did the scarecrow win an award? Because he was outstanding in his field!',
    setup: null,
    punchline: null,
    source: 'icanhazdadjoke',
    category: null,
    timestamp: '2025-09-21T10:30:00Z'
  },
  
  dadJoke: {
    id: '789',
    content: 'I invented a new word: Plagiarism!',
    setup: null,
    punchline: null,
    source: 'icanhazdadjoke',
    category: 'dad-joke',
    timestamp: '2025-09-21T10:30:00Z'
  }
};

/**
 * Common error responses for testing
 */
export const mockErrorResponses = {
  networkError: new Error('Network Error: Unable to connect'),
  timeoutError: new Error('Request timeout after 5000ms'),
  apiError: new Error('API Error: Service unavailable'),
  parseError: new Error('JSON Parse Error: Unexpected token')
};

/**
 * Performance measurement utilities
 */
export class PerformanceHelper {
  static async measureRenderTime(renderFunction) {
    const startTime = performance.now();
    const result = renderFunction();
    const endTime = performance.now();
    return {
      result,
      renderTime: endTime - startTime
    };
  }

  static async measureAsyncOperation(asyncFunction) {
    const startTime = performance.now();
    const result = await asyncFunction();
    const endTime = performance.now();
    return {
      result,
      duration: endTime - startTime
    };
  }

  static logPerformance(operation, duration, threshold = 100) {
    const status = duration < threshold ? 'PASS' : 'WARN';
    console.log(`[${status}] ${operation}: ${duration.toFixed(2)}ms (threshold: ${threshold}ms)`);
    return duration < threshold;
  }
}

/**
 * Common DOM element selectors
 */
export const selectors = {
  jokeButton: () => screen.getByRole('button', { name: /new joke\?|get a joke!/i }),
  jokeButtonLoading: () => screen.getByRole('button', { name: /loading/i }),
  jokeDisplay: () => screen.getByTestId('joke-display-area') || screen.getByText(/click the button/i),
  jokeContent: () => screen.getByTestId('joke-content'),
  footer: () => screen.getByTestId('footer'),
  title: () => screen.getByText(/welcome to joke-machine/i),
  errorMessage: () => screen.getByText(/service busted|error|failed/i)
};

/**
 * Common user actions
 */
export class UserActions {
  static async clickJokeButton(user = null) {
    const userInstance = user || userEvent.setup();
    const button = selectors.jokeButton();
    await userInstance.click(button);
    return userInstance;
  }

  static async waitForJokeToLoad(timeout = 5000) {
    return await waitFor(() => {
      const jokeContent = selectors.jokeContent();
      expect(jokeContent).toBeInTheDocument();
    }, { timeout });
  }

  static async waitForError(timeout = 5000) {
    return await waitFor(() => {
      const errorMessage = selectors.errorMessage();
      expect(errorMessage).toBeInTheDocument();
    }, { timeout });
  }

  static async performMultipleClicks(count = 5, delay = 100) {
    const user = userEvent.setup();
    const timings = [];
    
    for (let i = 0; i < count; i++) {
      const startTime = performance.now();
      await this.clickJokeButton(user);
      const endTime = performance.now();
      timings.push(endTime - startTime);
      
      if (delay > 0 && i < count - 1) {
        await new Promise(resolve => setTimeout(resolve, delay));
      }
    }
    
    return {
      timings,
      averageTime: timings.reduce((a, b) => a + b, 0) / timings.length,
      maxTime: Math.max(...timings),
      minTime: Math.min(...timings)
    };
  }
}

/**
 * API mock helpers
 */
export class ApiMockHelper {
  static createSuccessResponse(jokeData = mockJokeResponses.setupPunchline) {
    return Promise.resolve({ data: jokeData });
  }

  static createErrorResponse(error = mockErrorResponses.apiError) {
    return Promise.reject(error);
  }

  static createDelayedResponse(jokeData = mockJokeResponses.singleLine, delay = 1000) {
    return new Promise((resolve) => {
      setTimeout(() => {
        resolve({ data: jokeData });
      }, delay);
    });
  }

  static createMockApiCall(mockImplementation) {
    return jest.fn().mockImplementation(mockImplementation);
  }
}

/**
 * Test assertion helpers
 */
export class AssertionHelper {
  static expectJokeDisplayed(jokeData) {
    if (jokeData.setup && jokeData.punchline) {
      expect(screen.getByText(jokeData.setup)).toBeInTheDocument();
      expect(screen.getByText(jokeData.punchline)).toBeInTheDocument();
    } else {
      expect(screen.getByText(jokeData.content)).toBeInTheDocument();
    }
  }

  static expectButtonState(state) {
    const button = selectors.jokeButton();
    
    switch (state) {
    case 'enabled':
      expect(button).not.toBeDisabled();
      break;
    case 'disabled':
      expect(button).toBeDisabled();
      break;
    case 'loading':
      expect(button).toBeDisabled();
      expect(screen.getByText(/loading/i)).toBeInTheDocument();
      break;
    default:
      throw new Error(`Unknown button state: ${state}`);
    }
  }

  static expectPerformanceWithinThreshold(duration, threshold, operation = 'Operation') {
    expect(duration).toBeLessThan(threshold);
    console.log(`✓ ${operation}: ${duration.toFixed(2)}ms (under ${threshold}ms threshold)`);
  }

  static expectElementVisible(...elements) {
    elements.forEach(element => {
      expect(element).toBeInTheDocument();
    });
  }
}

/**
 * Common test setup functions
 */
export class TestSetup {
  static beforeEachCommon() {
    jest.clearAllMocks();
    jest.clearAllTimers();
    // Reset any global state if needed
  }

  static afterEachCommon() {
    jest.runOnlyPendingTimers();
    jest.useRealTimers();
    // Cleanup any global state if needed
  }

  static setupFakeTimers() {
    jest.useFakeTimers();
  }

  static setupPerformanceTests() {
    // Mock performance.memory if not available
    if (!window.performance.memory) {
      Object.defineProperty(window.performance, 'memory', {
        value: {
          usedJSHeapSize: 1000000,
          totalJSHeapSize: 2000000,
          jsHeapSizeLimit: 4000000
        },
        writable: true
      });
    }
  }
}

/**
 * Memory monitoring utilities
 */
export class MemoryMonitor {
  static getMemoryUsage() {
    if (performance.memory) {
      return {
        used: performance.memory.usedJSHeapSize,
        total: performance.memory.totalJSHeapSize,
        limit: performance.memory.jsHeapSizeLimit
      };
    }
    return null;
  }

  static async measureMemoryDelta(operation) {
    const initialMemory = this.getMemoryUsage();
    await operation();
    const finalMemory = this.getMemoryUsage();
    
    if (initialMemory && finalMemory) {
      return {
        delta: finalMemory.used - initialMemory.used,
        initial: initialMemory.used,
        final: finalMemory.used
      };
    }
    return null;
  }

  static logMemoryUsage(label = 'Memory Usage') {
    const memory = this.getMemoryUsage();
    if (memory) {
      console.log(`${label}: ${(memory.used / 1024 / 1024).toFixed(2)}MB / ${(memory.total / 1024 / 1024).toFixed(2)}MB`);
    }
  }
}
