import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Task } from '../task';
@Injectable({
  providedIn: 'root'
})
export class TaskService {
  constructor(private http: HttpClient) { }
  getTasks() {
    return this.http.get<Task[]>('https://localhost:7164/api/tasks');
  }

  addTask(task: Task) {
    return this.http.post<Task>('https://localhost:7164/api/tasks', task);
  }

  deleteTask(id: number) {
    return this.http.delete<void>(`https://localhost:7164/api/tasks/${id}`);
  }

  updateTask(id: number, updatedTask: Task) {
    return this.http.put<void>(`https://localhost:7164/api/tasks/${id}`, updatedTask);
  }

}
