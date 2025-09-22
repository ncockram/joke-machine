// Frontend Performance Tests - Refactored to use common utilities
import { render, screen, waitFor, act } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import JokeButton from '../components/JokeButton';
import api from '../services/api';
import { 
  PerformanceHelper, 
  ApiMockHelper, 
  AssertionHelper, 
  TestSetup, 
  MemoryMonitor, 
  mockJokeResponses 
} from './testUtils';

// Mock the API service
jest.mock('../services/api');
const mockedApi = api;

describe('Frontend Performance Tests', () => {
  beforeEach(() => {
    TestSetup.beforeEachCommon();
    TestSetup.setupFakeTimers();
    TestSetup.setupPerformanceTests();
  });

  afterEach(() => {
    TestSetup.afterEachCommon();
  });

  test('JokeButton should render within 100ms', async () => {
    const { result, renderTime } = await PerformanceHelper.measureRenderTime(() => {
      return render(<JokeButton />);
    });
    
    expect(screen.getByText('Get a Joke!')).toBeInTheDocument();
    AssertionHelper.expectPerformanceWithinThreshold(renderTime, 100, 'JokeButton render');
  });

  test('API call should complete within 500ms when mocked', async () => {
    mockedApi.getRandomJoke = ApiMockHelper.createMockApiCall(() => 
      ApiMockHelper.createSuccessResponse(mockJokeResponses.setupPunchline)
    );

    const user = userEvent.setup({ advanceTimers: jest.advanceTimersByTime });
    render(<JokeButton />);
    
    const { duration } = await PerformanceHelper.measureAsyncOperation(async () => {
      const button = screen.getByText('Get a Joke!');
      await act(async () => {
        await user.click(button);
      });
    });
    
    AssertionHelper.expectPerformanceWithinThreshold(duration, 500, 'Mocked API call');
  });

  test('Multiple rapid button clicks should be handled efficiently', async () => {
    mockedApi.getRandomJoke = ApiMockHelper.createMockApiCall(() => 
      ApiMockHelper.createSuccessResponse(mockJokeResponses.singleLine)
    );

    const user = userEvent.setup({ advanceTimers: jest.advanceTimersByTime });
    render(<JokeButton />);
    
    const clickCount = 5;
    const timings = [];
    
    for (let i = 0; i < clickCount; i++) {
      const { duration } = await PerformanceHelper.measureAsyncOperation(async () => {
        const button = screen.getByText('Get a Joke!');
        await act(async () => {
          await user.click(button);
        });
      });
      timings.push(duration);
    }
    
    const averageTime = timings.reduce((a, b) => a + b, 0) / timings.length;
    
    AssertionHelper.expectPerformanceWithinThreshold(averageTime, 100, 'Average click handling');
    expect(mockedApi.getRandomJoke).toHaveBeenCalledTimes(clickCount);
    
    console.log(`Total time for ${clickCount} clicks: ${timings.reduce((a, b) => a + b, 0).toFixed(2)}ms`);
  });

  test('Component should handle API timeout gracefully', async () => {
    mockedApi.getRandomJoke = ApiMockHelper.createMockApiCall(() => 
      ApiMockHelper.createDelayedResponse(mockJokeResponses.dadJoke, 1000)
    );

    const user = userEvent.setup({ advanceTimers: jest.advanceTimersByTime });
    render(<JokeButton />);
    
    const { duration } = await PerformanceHelper.measureAsyncOperation(async () => {
      const button = screen.getByText('Get a Joke!');
      await act(async () => {
        await user.click(button);
      });
      
      // Fast-forward time to simulate delay
      act(() => {
        jest.advanceTimersByTime(1000);
      });
      
      await waitFor(() => {
        expect(screen.getByText('I invented a new word: Plagiarism!')).toBeInTheDocument();
      });
    });
    
    console.log(`Total time with 1s delay: ${duration.toFixed(2)}ms`);
    expect(screen.getByText('I invented a new word: Plagiarism!')).toBeInTheDocument();
  });

  test('Memory usage should remain stable during repeated operations', async () => {
    mockedApi.getRandomJoke = ApiMockHelper.createMockApiCall(() => 
      ApiMockHelper.createSuccessResponse(mockJokeResponses.setupPunchline)
    );

    const user = userEvent.setup({ advanceTimers: jest.advanceTimersByTime });
    
    render(<JokeButton />);
    const button = screen.getByText('Get a Joke!');
    
    const operationCount = 10;
    const memoryDelta = await MemoryMonitor.measureMemoryDelta(async () => {
      for (let i = 0; i < operationCount; i++) {
        await act(async () => {
          await user.click(button);
        });
      }
    });
    
    if (memoryDelta) {
      const maxMemoryIncrease = 1024 * 1024; // 1MB
      expect(memoryDelta.delta).toBeLessThan(maxMemoryIncrease);
      console.log(`Memory increase after ${operationCount} operations: ${(memoryDelta.delta / 1024).toFixed(2)}KB`);
    } else {
      console.log('Performance.memory not available in test environment');
    }
    
    expect(mockedApi.getRandomJoke).toHaveBeenCalledTimes(operationCount);
  });

  test('Component should update UI efficiently when joke data changes', async () => {
    const jokes = [
      mockJokeResponses.setupPunchline,
      mockJokeResponses.singleLine,
      mockJokeResponses.dadJoke
    ];

    let jokeIndex = 0;
    mockedApi.getRandomJoke = ApiMockHelper.createMockApiCall(() => {
      const joke = jokes[jokeIndex % jokes.length];
      jokeIndex++;
      return ApiMockHelper.createSuccessResponse(joke);
    });

    const user = userEvent.setup({ advanceTimers: jest.advanceTimersByTime });
    render(<JokeButton />);
    
    const updateTimes = [];
    
    for (let i = 0; i < jokes.length; i++) {
      const { duration } = await PerformanceHelper.measureAsyncOperation(async () => {
        const button = screen.getByText('Get a Joke!');
        await act(async () => {
          await user.click(button);
        });
        
        await waitFor(() => {
          const joke = jokes[i];
          if (joke.setup) {
            expect(screen.getByText(joke.setup)).toBeInTheDocument();
          } else {
            expect(screen.getByText(joke.content)).toBeInTheDocument();
          }
        });
      });
      updateTimes.push(duration);
    }
    
    const averageUpdateTime = updateTimes.reduce((a, b) => a + b, 0) / updateTimes.length;
    const maxUpdateTime = Math.max(...updateTimes);
    
    AssertionHelper.expectPerformanceWithinThreshold(averageUpdateTime, 100, 'Average UI update');
    AssertionHelper.expectPerformanceWithinThreshold(maxUpdateTime, 200, 'Max UI update');
    
    console.log(`All update times: ${updateTimes.map(t => t.toFixed(2)).join(', ')}ms`);
  });
});
