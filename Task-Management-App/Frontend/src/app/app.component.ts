import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'Task Management System';
  isDarkMode = false;

  ngOnInit(): void {
    // Check if user has a saved theme preference
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme) {
      this.isDarkMode = savedTheme === 'dark';
      this.applyTheme();
    } else {
      // Check system preference
      const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
      this.isDarkMode = prefersDark;
      this.applyTheme();
    }
  }

  toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    this.applyTheme();
    localStorage.setItem('theme', this.isDarkMode ? 'dark' : 'light');
  }

  private applyTheme(): void {
    const root = document.documentElement;
    
    if (this.isDarkMode) {
      root.style.setProperty('--primary-color', '#3b82f6');
      root.style.setProperty('--primary-hover', '#2563eb');
      root.style.setProperty('--secondary-color', '#6b7280');
      root.style.setProperty('--secondary-hover', '#4b5563');
      
      root.style.setProperty('--bg-primary', '#1f2937');
      root.style.setProperty('--bg-secondary', '#111827');
      root.style.setProperty('--card-bg', '#374151');
      root.style.setProperty('--text-primary', '#f3f4f6');
      root.style.setProperty('--text-secondary', '#d1d5db');
      root.style.setProperty('--input-bg', '#4b5563');
      root.style.setProperty('--input-border', '#6b7280');
      root.style.setProperty('--shadow-color', 'rgba(0, 0, 0, 0.3)');
    } else {
      root.style.setProperty('--primary-color', '#3b82f6');
      root.style.setProperty('--primary-hover', '#2563eb');
      root.style.setProperty('--secondary-color', '#e5e7eb');
      root.style.setProperty('--secondary-hover', '#d1d5db');
      
      root.style.setProperty('--bg-primary', '#ffffff');
      root.style.setProperty('--bg-secondary', '#f9fafb');
      root.style.setProperty('--card-bg', '#ffffff');
      root.style.setProperty('--text-primary', '#1f2937');
      root.style.setProperty('--text-secondary', '#6b7280');
      root.style.setProperty('--input-bg', '#f9fafb');
      root.style.setProperty('--input-border', '#e5e7eb');
      root.style.setProperty('--shadow-color', 'rgba(0, 0, 0, 0.1)');
    }
  }
}
