import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import * as signalR from '@microsoft/signalr';
import { AuthService } from './auth.service';
import { TaskDto } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private hubConnection?: signalR.HubConnection;

  taskCreated$ = new Subject<TaskDto>();
  taskUpdated$ = new Subject<TaskDto>();
  taskStatusChanged$ = new Subject<TaskDto>();
  taskDeleted$ = new Subject<number>();

  constructor(private authService: AuthService) {}

  startConnection(projectId: number): void {
    const token = this.authService.getToken();
    if (!token) return;

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7001/hubs/tasks', { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.start().then(() => {
      this.hubConnection!.invoke('JoinProject', projectId);
    });

    this.hubConnection.on('TaskCreated', (task: TaskDto) => this.taskCreated$.next(task));
    this.hubConnection.on('TaskUpdated', (task: TaskDto) => this.taskUpdated$.next(task));
    this.hubConnection.on('TaskStatusChanged', (task: TaskDto) => this.taskStatusChanged$.next(task));
    this.hubConnection.on('TaskDeleted', (taskId: number) => this.taskDeleted$.next(taskId));
  }

  stopConnection(): void {
    this.hubConnection?.stop();
  }
}
