export const API_BASE_URL = location.hostname === 'localhost'
  ? 'http://localhost:5080/api'
  : 'https://csharpacademy-api.tryasp.net/api';

export const API_ENDPOINTS = {
  modules: `${API_BASE_URL}/modules`,
  lessons: `${API_BASE_URL}/lessons`,
  codeExecute: `${API_BASE_URL}/code/execute`,
  exercises: `${API_BASE_URL}/exercises`,
  quizSubmit: `${API_BASE_URL}/quiz/submit`,
  progress: `${API_BASE_URL}/progress`,
} as const;

export const DEFAULT_CSHARP_SNIPPET = `using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello World!");
        Console.WriteLine("Welcome to C# Learning Academy!");
    }
}`;
