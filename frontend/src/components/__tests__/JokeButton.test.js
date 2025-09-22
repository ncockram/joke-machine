import { render, screen, fireEvent } from '@testing-library/react';
import JokeButton from '../JokeButton';

describe('JokeButton Component Tests', () => {
  test('should render button with correct text', () => {
    // This test will fail until JokeButton component is implemented
    const mockOnClick = jest.fn();
    
    render(<JokeButton onClick={mockOnClick} />);
    
    expect(screen.getByText(/New Joke\?/i)).toBeInTheDocument();
  });

  test('should call onClick when clicked', () => {
    // This test will fail until JokeButton component is implemented
    const mockOnClick = jest.fn();
    
    render(<JokeButton onClick={mockOnClick} />);
    
    const button = screen.getByText(/New Joke\?/i);
    fireEvent.click(button);
    
    expect(mockOnClick).toHaveBeenCalledTimes(1);
  });

  test('should show loading state when loading', () => {
    // This test will fail until loading state is implemented
    const mockOnClick = jest.fn();
    
    render(<JokeButton onClick={mockOnClick} loading={true} />);
    
    expect(screen.getByText(/loading/i)).toBeInTheDocument();
  });

  test('should be disabled when loading', () => {
    // This test will fail until disabled state is implemented
    const mockOnClick = jest.fn();
    
    render(<JokeButton onClick={mockOnClick} loading={true} />);
    
    const button = screen.getByRole('button');
    expect(button).toBeDisabled();
  });
});
