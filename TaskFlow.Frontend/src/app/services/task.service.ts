import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TaskDto, TaskDetailDto, CommentDto, TaskStatus, TaskPriority } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private apiUrl = 'https://localhost:7001/api';

  constructor(private http: HttpClient) {}

  getProjectTasks(projectId: number): Observable<TaskDto[]> {
    return this.http.get<TaskDto[]>(`${this.apiUrl}/projects/${projectId}/tasks`);
  }

  getTaskDetail(projectId: number, taskId: number): Observable<TaskDetailDto> {
    return this.http.get<TaskDetailDto>(`${this.apiUrl}/projects/${projectId}/tasks/${taskId}`);
  }

  create(projectId: number, title: string, description?: string, priority: TaskPriority = 'Medium', assignedToUserId?: number, dueDate?: string): Observable<TaskDto> {
    return this.http.post<TaskDto>(`${this.apiUrl}/projects/${projectId}/tasks`, { title, description, priority, assignedToUserId, dueDate });
  }

  update(projectId: number, taskId: number, data: Partial<TaskDto>): Observable<TaskDto> {
    return this.http.put<TaskDto>(`${this.apiUrl}/projects/${projectId}/tasks/${taskId}`, data);
  }

  updateStatus(projectId: number, taskId: number, status: TaskStatus): Observable<TaskDto> {
    return this.http.patch<TaskDto>(`${this.apiUrl}/projects/${projectId}/tasks/${taskId}/status`, { status });
  }

  delete(projectId: number, taskId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/projects/${projectId}/tasks/${taskId}`);
  }

  addComment(projectId: number, taskId: number, content: string): Observable<CommentDto> {
    return this.http.post<CommentDto>(`${this.apiUrl}/projects/${projectId}/tasks/${taskId}/comments`, { content });
  }

  getMyTasks(): Observable<TaskDto[]> {
    return this.http.get<TaskDto[]>(`${this.apiUrl}/my-tasks`);
  }
}
