import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { Subscription } from 'rxjs';
import { ProjectService } from '../../services/project.service';
import { TaskService } from '../../services/task.service';
import { SignalRService } from '../../services/signalr.service';
import { ProjectDetailDto, TaskDto, TaskStatus, TaskPriority } from '../../models/api.models';

@Component({
  selector: 'app-project-detail',
  imports: [FormsModule, DatePipe],
  templateUrl: './project-detail.component.html',
  styleUrl: './project-detail.component.scss'
})
export class ProjectDetailComponent implements OnInit, OnDestroy {
  project?: ProjectDetailDto;
  tasks: TaskDto[] = [];
  selectedTask: TaskDto | null = null;
  showTaskForm = false;
  taskTitle = ''; taskDesc = ''; taskPriority: TaskPriority = 'Medium';
  taskAssignee?: number; taskDueDate = '';
  draggedTask: TaskDto | null = null;
  private projectId!: number;
  private subs: Subscription[] = [];

  columns: { status: TaskStatus; label: string }[] = [
    { status: 'Todo', label: 'To Do' },
    { status: 'InProgress', label: 'In Progress' },
    { status: 'Review', label: 'Review' },
    { status: 'Done', label: 'Done' }
  ];

  constructor(
    private route: ActivatedRoute,
    private projectService: ProjectService,
    private taskService: TaskService,
    private signalR: SignalRService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.projectId = +this.route.snapshot.params['id'];
    this.loadProject();
    this.signalR.startConnection(this.projectId);
    this.subs.push(
      this.signalR.taskCreated$.subscribe(t => { this.tasks.push(t); }),
      this.signalR.taskUpdated$.subscribe(t => { this.replaceTask(t); }),
      this.signalR.taskStatusChanged$.subscribe(t => { this.replaceTask(t); }),
      this.signalR.taskDeleted$.subscribe(id => { this.tasks = this.tasks.filter(t => t.id !== id); })
    );
  }

  ngOnDestroy() {
    this.signalR.stopConnection();
    this.subs.forEach(s => s.unsubscribe());
  }

  loadProject() {
    this.projectService.getDetail(this.projectId).subscribe(p => {
      this.project = p;
      this.tasks = p.tasks;
      this.cdr.markForCheck();
    });
  }

  getTasksByStatus(status: TaskStatus): TaskDto[] {
    return this.tasks.filter(t => t.status === status);
  }

  onCreateTask() {
    this.taskService.create(this.projectId, this.taskTitle, this.taskDesc || undefined, this.taskPriority, this.taskAssignee, this.taskDueDate || undefined).subscribe(t => {
      this.tasks = [...this.tasks, t];
      this.showTaskForm = false;
      this.taskTitle = ''; this.taskDesc = ''; this.taskPriority = 'Medium'; this.taskAssignee = undefined; this.taskDueDate = '';
      this.cdr.markForCheck();
    });
  }

  selectTask(task: TaskDto) {
    this.selectedTask = this.selectedTask?.id === task.id ? null : task;
  }

  onDeleteTask(task: TaskDto) {
    this.taskService.delete(this.projectId, task.id).subscribe(() => {
      this.tasks = this.tasks.filter(t => t.id !== task.id);
      this.selectedTask = null;
    });
  }

  onDragStart(event: DragEvent, task: TaskDto) {
    this.draggedTask = task;
    event.dataTransfer?.setData('text/plain', task.id.toString());
  }

  onDragOver(event: DragEvent) { event.preventDefault(); }

  onDrop(event: DragEvent, newStatus: TaskStatus) {
    event.preventDefault();
    if (this.draggedTask && this.draggedTask.status !== newStatus) {
      this.taskService.updateStatus(this.projectId, this.draggedTask.id, newStatus).subscribe(updated => {
        this.replaceTask(updated);
      });
    }
    this.draggedTask = null;
  }

  isOverdue(task: TaskDto): boolean {
    return !!task.dueDate && new Date(task.dueDate) < new Date() && task.status !== 'Done';
  }

  private replaceTask(updated: TaskDto) {
    const idx = this.tasks.findIndex(t => t.id === updated.id);
    if (idx >= 0) this.tasks[idx] = updated;
  }
}
