import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TaskService } from '../../services/task.service';

@Component({
  selector: 'app-task-form',
  templateUrl: './task-form.component.html',
  styleUrls: ['./task-form.component.css']
})
export class TaskFormComponent implements OnInit {
  taskForm: FormGroup;
  submitted = false;
  loading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private formBuilder: FormBuilder,
    private taskService: TaskService
  ) {
    this.taskForm = this.formBuilder.group({
      title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(1000)]]
    });
  }

  ngOnInit(): void {}

  get f() {
    return this.taskForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.errorMessage = '';
    this.successMessage = '';

    // Stop if form is invalid
    if (this.taskForm.invalid) {
      return;
    }

    this.loading = true;

    const taskData = {
      title: this.taskForm.value.title,
      description: this.taskForm.value.description || ''
    };

    this.taskService.createTask(taskData).subscribe({
      next: () => {
        this.loading = false;
        this.successMessage = 'Task created successfully!';
        this.taskForm.reset();
        this.submitted = false;

        // Clear success message after 3 seconds
        setTimeout(() => {
          this.successMessage = '';
        }, 3000);
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage = error.error?.message || 'Failed to create task. Please try again.';
        console.error('Error creating task:', error);
      }
    });
  }

  resetForm(): void {
    this.taskForm.reset();
    this.submitted = false;
    this.errorMessage = '';
    this.successMessage = '';
  }
}
