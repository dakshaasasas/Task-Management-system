import { Component, OnInit } from '@angular/core';
import { TaskService } from '../../services/task.service';
import { Task, TaskStatus } from '../../models/task.model';

@Component({
  selector: 'app-task-list',
  templateUrl: './task-list.component.html',
  styleUrls: ['./task-list.component.css']
})
export class TaskListComponent implements OnInit {
  tasks: Task[] = [];
  loading = true;
  errorMessage = '';
  filterStatus: string = 'All';
  TaskStatus = TaskStatus;

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loadTasks();
    this.subscribeToTasks();
  }

  loadTasks(): void {
    this.loading = true;
    this.errorMessage = '';

    this.taskService.getAllTasks().subscribe({
      next: (_tasks) => {
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage = 'Failed to load tasks. Please refresh the page.';
        console.error('Error loading tasks:', error);
      }
    });
  }

  subscribeToTasks(): void {
    this.taskService.tasks$.subscribe(tasks => {
      this.tasks = tasks;
    });
  }

  getFilteredTasks(): Task[] {
    if (this.filterStatus === 'All') {
      return this.tasks;
    }
    return this.tasks.filter(task => task.status === this.filterStatus);
  }

  toggleTaskStatus(taskId: number): void {
    this.taskService.toggleTaskStatus(taskId).subscribe({
      next: () => {
        // Task updated successfully
      },
      error: (error) => {
        this.errorMessage = 'Failed to update task status.';
        console.error('Error toggling task status:', error);
      }
    });
  }

  deleteTask(taskId: number): void {
    if (confirm('Are you sure you want to delete this task?')) {
      this.taskService.deleteTask(taskId).subscribe({
        next: () => {
          // Task deleted successfully
        },
        error: (error) => {
          this.errorMessage = 'Failed to delete task.';
          console.error('Error deleting task:', error);
        }
      });
    }
  }

  getCompletedCount(): number {
    return this.tasks.filter(t => t.status === TaskStatus.Completed).length;
  }

  getPendingCount(): number {
    return this.tasks.filter(t => t.status === TaskStatus.Pending).length;
  }

  getProgressPercentage(): number {
    if (this.tasks.length === 0) return 0;
    return Math.round((this.getCompletedCount() / this.tasks.length) * 100);
  }

  formatDate(date: Date | string): string {
    const dateObj = typeof date === 'string' ? new Date(date) : date;
    return new Intl.DateTimeFormat('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    }).format(dateObj);
  }

  refreshTasks(): void {
    this.loadTasks();
  }
}
