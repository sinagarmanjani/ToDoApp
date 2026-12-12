import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Task } from './task';
import {FormsModule} from '@angular/forms';
import { DatePipe } from '@angular/common';
import { TaskService } from './services/task.service';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    FormsModule, DatePipe,
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App implements OnInit{

  // ************************|| Properties ||************************
  newTaskTitle: string = '';
  newTaskDescription: string = '';
  newTaskPriority: number = 1;
  editingTask: Task | null = null;
  sortBy: string = 'default';
  completionFilter: string = 'all';
  addTaskError: string = '';
  editTaskError: string = '';
  deleteTaskError: string = '';

  tasks: Task[] = [
    {
      id: 1,
      title: 'Learn Angular',
      description: 'Study components and data binding.',
      isCompleted: false,
      priority: 1,
      dueDate: null,
      createdAt: new Date().toISOString()
    },
    {
      id: 2,
      title: 'Practice TypeScript',
      description: 'Learn interfaces and objects.',
      isCompleted: false,
      priority: 2,
      dueDate: null,
      createdAt: new Date().toISOString()
    }
  ];

  // ************************|| Methods ||************************
  addTask(): void {
    this.addTaskError = '';
    if (!this.newTaskTitle.trim()) {
      return;
    }

    const newTask = {
      title: this.newTaskTitle,
      description: this.newTaskDescription,
      priority: this.newTaskPriority
    };

    this.taskService.addTask(newTask as Task).subscribe({
      next: (createdTask) => {
        this.tasks.push(createdTask);

        this.newTaskTitle = '';
        this.newTaskDescription = '';
        this.newTaskPriority = 1;

        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {

        if (error.status === 0) {
          this.addTaskError = 'Cannot Connect To The Server!';
        }
        else if (error.status === 400) {
          this.addTaskError = 'Invalid Task Title (Must be at least 3 characters)';
        }
        else {
          this.addTaskError = 'Something Went Wrong, Please Try Again Later';
        }
        this.cdr.markForCheck();
      }
    });
  }
  deleteTask(id: number): void {
    this.deleteTaskError = '';

    this.taskService.deleteTask(id).subscribe({
      next: ()=> {
      this.tasks = this.tasks.filter(task => task.id !== id);
      this.cdr.markForCheck();
    },
    error: (error: HttpErrorResponse) => {
      if (error.status === 0) {
        this.deleteTaskError = 'Cannot connect to the server.';
      }
      else if (error.status === 404) {
        this.deleteTaskError = 'Task not found.';
      }
      else {
        this.deleteTaskError = 'Failed to delete task. Please try again.';
      }

      this.cdr.markForCheck();
    }
    });
  }

  editTask(task: Task): void {
    this.editingTask = { ...task };
  }

  saveTask(): void {
    this.editTaskError = '';
    if (!this.editingTask || !this.editingTask.title.trim()) {
      return;
    }

    const updatedTask = { ...this.editingTask };
    this.taskService.updateTask(updatedTask.id,  updatedTask).subscribe({
      next: ()=> {
        const index = this.tasks.findIndex(
          task => task.id === updatedTask.id
        );
        if (index !== -1) {
          this.tasks[index] = updatedTask;
        }

        this.editingTask = null;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        if (error.status === 0) {
          this.editTaskError = 'Cannot Connect To The Server!';
        }
        else if (error.status === 400) {
          this.editTaskError = 'Invalid Task Information!';
        }
        else if (error.status === 404) {
          this.editTaskError = 'Task not found!';
        }
        else {
          this.editTaskError = 'Something Went Wrong, Please Try Again Later!';
        }
        this.cdr.markForCheck();
      }
    })
  }

  cancelEdit(): void {
    this.editingTask = null;
  }

  get sortedTasks(): Task[] {
    const sorted = [...this.tasks];

    if (this.sortBy === 'priority-asc') {
      sorted.sort((a, b) => a.priority - b.priority);
    }
    else if (this.sortBy === 'priority-desc') {
      sorted.sort((a, b) => b.priority - a.priority);
    }

    return sorted;
  }

  get filteredTasks(): Task[] {
    if (this.completionFilter === 'completed') {
      return this.sortedTasks.filter(task => task.isCompleted);
    }

    if (this.completionFilter === 'uncompleted') {
      return this.sortedTasks.filter(task => !task.isCompleted);
    }

    return this.sortedTasks;
  }

  constructor(private taskService: TaskService, private cdr: ChangeDetectorRef) {}
  ngOnInit(): void {
    this.taskService.getTasks().subscribe({
      next: (tasks) => {
        this.tasks = tasks;

        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error fetching tasks:', error);
      }
    });
  }

}
